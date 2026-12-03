using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mods;
using UnityEditor;
using UnityEngine;

#if !DISABLESTEAMWORKS
using Steamworks;
#endif

public class WorkshopPublisher : EditorWindow
{
    private enum WorkshopVisibility { Public = 0, FriendsOnly = 1, Private = 2 }

    private const uint AppId = 3114500;
    private string _modFolder = "";
    private string _title = "";
    private string _description = "";
    private string _previewImagePath = "";
    private string _changeNote = "Initial release";
    private string _publishedFileIdStr = "";
    private string _steamUsername = "";
    private string _activeModId = "";
    private WorkshopVisibility _visibility = WorkshopVisibility.Private;

    private string _statusMessage = "";
    private MessageType _statusType = MessageType.None;
    private bool _uploading = false;
    private bool _needsLegalAgreement = false;

#if !DISABLESTEAMWORKS
    private bool _steamInitialized = false;
    private CallResult<CreateItemResult_t> _createResult;
    private CallResult<SubmitItemUpdateResult_t> _submitResult;
    private UGCUpdateHandle_t _updateHandle = UGCUpdateHandle_t.Invalid;
#endif

    [MenuItem("Cumrooms Mod Kit/Workshop Publisher")]
    public static void Open() => GetWindow<WorkshopPublisher>("Workshop Publisher");

    private void OnEnable()
    {
        _modFolder         = EditorPrefs.GetString("CRWorkshop_ModFolder",   "");
        _title             = EditorPrefs.GetString("CRWorkshop_Title",       "");
        _description       = EditorPrefs.GetString("CRWorkshop_Desc",        "");
        _previewImagePath  = EditorPrefs.GetString("CRWorkshop_Preview",     "");
        _changeNote        = EditorPrefs.GetString("CRWorkshop_ChangeNote",  "Initial release");
        _steamUsername     = EditorPrefs.GetString("CRWorkshop_SteamUsername", "");
        _visibility        = (WorkshopVisibility)EditorPrefs.GetInt("CRWorkshop_Visibility", (int)WorkshopVisibility.Private);
        LoadPublishedIdForMod();

#if !DISABLESTEAMWORKS
        if (!_steamInitialized) TryInitializeSteam();
#endif
    }

    private void Save()
    {
        EditorPrefs.SetString("CRWorkshop_ModFolder",  _modFolder);
        EditorPrefs.SetString("CRWorkshop_Title",      _title);
        EditorPrefs.SetString("CRWorkshop_Desc",       _description);
        EditorPrefs.SetString("CRWorkshop_Preview",    _previewImagePath);
        EditorPrefs.SetString("CRWorkshop_ChangeNote", _changeNote);
        EditorPrefs.SetString("CRWorkshop_SteamUsername", _steamUsername);
        EditorPrefs.SetInt("CRWorkshop_Visibility", (int)_visibility);
        if (!string.IsNullOrEmpty(_activeModId))
            EditorPrefs.SetString(ItemIdKey(_activeModId), _publishedFileIdStr);
    }

    private void OnDisable()
    {
#if !DISABLESTEAMWORKS
        if (_steamInitialized)
        {
            SteamAPI.Shutdown();
            _steamInitialized = false;
        }
#endif
    }

    private void OnGUI()
    {
        EditorGUI.BeginChangeCheck();

        EditorGUILayout.LabelField("Steam Workshop Publisher", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Steam must be running and you must be logged in. " +
            "The game's steam_appid.txt must be present in the Mod Kit root folder.",
            MessageType.Info);

        EditorGUILayout.Space(8);

        EditorGUILayout.BeginHorizontal();
        _modFolder = EditorGUILayout.TextField("Built Mod Folder", _modFolder);
        if (GUILayout.Button("...", GUILayout.Width(30)))
        {
            var picked = EditorUtility.OpenFolderPanel("Select built mod folder", _modFolder, "");
            if (!string.IsNullOrEmpty(picked))
            {
                _modFolder = picked;
                LoadPublishedIdForMod();
                Save();
            }
        }
        EditorGUILayout.EndHorizontal();

        _title       = EditorGUILayout.TextField("Title", _title);
        _description = EditorGUILayout.TextField("Description", _description);
        _visibility = (WorkshopVisibility)EditorGUILayout.EnumPopup("Visibility", _visibility);

        EditorGUILayout.BeginHorizontal();
        _previewImagePath = EditorGUILayout.TextField("Preview Image (PNG)", _previewImagePath);
        if (GUILayout.Button("...", GUILayout.Width(30)))
        {
            var picked = EditorUtility.OpenFilePanel("Select preview image", _previewImagePath, "png");
            if (!string.IsNullOrEmpty(picked)) { _previewImagePath = picked; Save(); }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Update Existing Item (leave blank to create new)", EditorStyles.boldLabel);
        _publishedFileIdStr = EditorGUILayout.TextField("Workshop Item ID", _publishedFileIdStr);
        _changeNote = EditorGUILayout.TextField("Change Note", _changeNote);
        _steamUsername = EditorGUILayout.TextField("SteamCMD Username", _steamUsername);

        if (TryReadManifest(out var selectedManifest, out _) && selectedManifest.hasAssembly)
            EditorGUILayout.HelpBox("This mod contains ModContent.dll. Subscribers are running third-party code with the same operating-system permissions as the game.", MessageType.Warning);

        if (EditorGUI.EndChangeCheck())
            Save();

        EditorGUILayout.Space(16);

#if !DISABLESTEAMWORKS
        if (!_steamInitialized)
        {
            EditorGUILayout.HelpBox(
                "Steam is not running or failed to initialize. " +
                "Launch Steam, then reopen this window.",
                MessageType.Warning);

            if (GUILayout.Button("Retry Steam Init"))
            {
                if (!TryInitializeSteam())
                    SetStatus("Steam init failed. Is Steam running?", MessageType.Error);
                else
                    SetStatus("Steam initialized.", MessageType.Info);
            }
        }

        EditorGUI.BeginDisabledGroup(!_steamInitialized || _uploading);

        if (GUILayout.Button(_uploading ? "Uploading..." : "Publish to Workshop", GUILayout.Height(36)))
            StartPublish();

        EditorGUI.EndDisabledGroup();

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("── SteamCMD fallback ──", EditorStyles.centeredGreyMiniLabel);
        EditorGUILayout.HelpBox(
            "If the Publish button fails with 'no workshop depot found', use SteamCMD instead. " +
            "It uses a different upload pipeline that doesn't need the ISteamUGC depot.",
            MessageType.Info);
        if (GUILayout.Button("Upload via SteamCMD", GUILayout.Height(30)))
            UploadViaSteamCmd();
#else
        EditorGUILayout.HelpBox(
            "Steamworks is disabled. Build for Standalone Windows/Linux/Mac to enable.",
            MessageType.Warning);
#endif

        if (_needsLegalAgreement)
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.HelpBox(
                "You must accept the Steam Workshop legal agreement before you can publish content. " +
                "Click the button below, accept the agreement in your browser, then press Publish again.",
                MessageType.Warning);
            if (GUILayout.Button("Open Workshop Legal Agreement"))
                Application.OpenURL($"https://steamcommunity.com/sharedfiles/workshoplegalagreement/?appid={SteamUtils.GetAppID().m_AppId}");
        }

        if (!string.IsNullOrEmpty(_statusMessage))
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.HelpBox(_statusMessage, _statusType);
        }
    }

#if !DISABLESTEAMWORKS
    private bool TryInitializeSteam()
    {
        if (!SteamAPI.IsSteamRunning()) return false;
        _steamInitialized = SteamAPI.Init();
        if (!_steamInitialized) return false;
        if (SteamUtils.GetAppID().m_AppId == AppId) return true;

        SetStatus($"Steam initialized with App ID {SteamUtils.GetAppID().m_AppId}, expected {AppId}. Check steam_appid.txt.", MessageType.Error);
        SteamAPI.Shutdown();
        _steamInitialized = false;
        return false;
    }

    private void StartPublish()
    {
        if (string.IsNullOrWhiteSpace(_modFolder) || !Directory.Exists(_modFolder))
        {
            SetStatus("Mod folder not found. Build the mod first.", MessageType.Error);
            return;
        }

        if (!File.Exists(Path.Combine(_modFolder, "manifest.json")))
        {
            SetStatus("manifest.json not found in mod folder. Build the mod first.", MessageType.Error);
            return;
        }

        if (!TryReadManifest(out var manifest, out var manifestError))
        {
            SetStatus(manifestError, MessageType.Error);
            return;
        }

        _activeModId = manifest.modId;

        if (string.IsNullOrWhiteSpace(_title))
        {
            SetStatus("Title is required by Steam.", MessageType.Error);
            return;
        }

        _uploading = true;

        if (!string.IsNullOrWhiteSpace(_publishedFileIdStr)
            && ulong.TryParse(_publishedFileIdStr, out var existingId))
        {
            SubmitUpdate(new PublishedFileId_t(existingId));
        }
        else
        {
            _createResult = CallResult<CreateItemResult_t>.Create(OnItemCreated);
            var call = SteamUGC.CreateItem(SteamUtils.GetAppID(), EWorkshopFileType.k_EWorkshopFileTypeCommunity);
            _createResult.Set(call);
            SetStatus("Creating Workshop item...", MessageType.Info);
        }
    }

    private void OnItemCreated(CreateItemResult_t result, bool bIOFailure)
    {
        if (bIOFailure || result.m_eResult != EResult.k_EResultOK)
        {
            SetStatus($"Failed to create item: {result.m_eResult}", MessageType.Error);
            _uploading = false;
            return;
        }

        _publishedFileIdStr = result.m_nPublishedFileId.m_PublishedFileId.ToString();
        if (!string.IsNullOrEmpty(_activeModId))
            EditorPrefs.SetString(ItemIdKey(_activeModId), _publishedFileIdStr);

        if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
        {
            _needsLegalAgreement = true;
            _uploading = false;
            SetStatus(
                $"Item created (ID: {_publishedFileIdStr}) but you must accept the Workshop legal agreement first. " +
                "See the button below.", MessageType.Warning);
            return;
        }

        SubmitUpdate(result.m_nPublishedFileId);
    }

    private string _tempUploadFolder = "";

    private void SubmitUpdate(PublishedFileId_t itemId)
    {
        _updateHandle = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), itemId);
        if (_updateHandle == UGCUpdateHandle_t.Invalid)
        {
            SetStatus("StartItemUpdate returned an invalid handle. Check steam_appid.txt.", MessageType.Error);
            _uploading = false;
            return;
        }

        // Copy to a Steam-accessible temp folder — macOS sandboxing blocks Steam from
        // reading ~/Desktop and other user directories directly.
        _tempUploadFolder = Path.Combine(Path.GetTempPath(), "CumroomsModUpload_" + itemId.m_PublishedFileId);
        if (Directory.Exists(_tempUploadFolder)) Directory.Delete(_tempUploadFolder, true);
        CopyDirectory(_modFolder, _tempUploadFolder);

        bool ok = true;
        ok &= SteamUGC.SetItemTitle(_updateHandle, _title);
        if (!string.IsNullOrWhiteSpace(_description))
            ok &= SteamUGC.SetItemDescription(_updateHandle, _description);
        ok &= SteamUGC.SetItemContent(_updateHandle, _tempUploadFolder);
        ok &= SteamUGC.SetItemVisibility(_updateHandle,
            (ERemoteStoragePublishedFileVisibility)_visibility);
        ok &= SteamUGC.SetItemTags(_updateHandle, new List<string> { "mod" });

        if (File.Exists(_previewImagePath))
            ok &= SteamUGC.SetItemPreview(_updateHandle, _previewImagePath);

        if (!ok)
        {
            SetStatus("One or more item fields were rejected by Steam.", MessageType.Error);
            _uploading = false;
            CleanupTemp();
            return;
        }

        _submitResult = CallResult<SubmitItemUpdateResult_t>.Create(OnSubmitResult);
        var call = SteamUGC.SubmitItemUpdate(_updateHandle, _changeNote);
        _submitResult.Set(call);

        SetStatus("Uploading to Workshop...", MessageType.Info);
    }

    private void CleanupTemp()
    {
        try { if (Directory.Exists(_tempUploadFolder)) Directory.Delete(_tempUploadFolder, true); }
        catch { }
        _tempUploadFolder = "";
    }

    private void OnSubmitResult(SubmitItemUpdateResult_t result, bool bIOFailure)
    {
        _uploading = false;

        if (bIOFailure || result.m_eResult != EResult.k_EResultOK)
        {
            CleanupTemp();
            if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
            {
                _needsLegalAgreement = true;
                SetStatus("Accept the Workshop legal agreement (button below), then publish again.", MessageType.Warning);
            }
            else
            {
                SetStatus($"Upload failed: {result.m_eResult} (code {(int)result.m_eResult})", MessageType.Error);
            }
            return;
        }

        _needsLegalAgreement = false;
        CleanupTemp();
        SetStatus($"Published! Workshop Item ID: {_publishedFileIdStr}", MessageType.Info);
        Debug.Log($"[WorkshopPublisher] Published mod. Item ID: {_publishedFileIdStr}");
    }

    private void Update()
    {
        if (_steamInitialized && _uploading)
        {
            SteamAPI.RunCallbacks();
            if (_updateHandle != UGCUpdateHandle_t.Invalid)
            {
                ulong processed;
                ulong total;
                var state = SteamUGC.GetItemUpdateProgress(_updateHandle, out processed, out total);
                if (total > 0)
                    SetStatus($"Uploading to Workshop... {processed * 100.0 / total:0.0}% ({state})", MessageType.Info);
            }
        }
    }
#endif

    private void UploadViaSteamCmd()
    {
        if (string.IsNullOrWhiteSpace(_modFolder) || !Directory.Exists(_modFolder))
        {
            SetStatus("Mod folder not found. Build the mod first.", MessageType.Error);
            return;
        }
        if (string.IsNullOrWhiteSpace(_title))
        {
            SetStatus("Title is required.", MessageType.Error);
            return;
        }
        if (!TryReadManifest(out var manifest, out var manifestError))
        {
            SetStatus(manifestError, MessageType.Error);
            return;
        }
        if (string.IsNullOrWhiteSpace(_steamUsername))
        {
            SetStatus("SteamCMD Username is required for interactive login.", MessageType.Error);
            return;
        }

        _activeModId = manifest.modId;

        // Write the VDF item descriptor
        var vdfPath = Path.Combine(Path.GetTempPath(), "cumrooms_workshop_item.vdf");
        var publishedId = string.IsNullOrWhiteSpace(_publishedFileIdStr) ? "0" : _publishedFileIdStr;
        var visibility  = (int)_visibility;

        var vdf = new System.Text.StringBuilder();
        vdf.AppendLine("\"workshopitem\"");
        vdf.AppendLine("{");
        vdf.AppendLine($"  \"appid\"           \"{AppId}\"");
        vdf.AppendLine($"  \"publishedfileid\" \"{publishedId}\"");
        vdf.AppendLine($"  \"contentfolder\"   \"{EscapeVdf(_modFolder)}\"");
        vdf.AppendLine($"  \"visibility\"      \"{visibility}\"");
        vdf.AppendLine($"  \"title\"           \"{EscapeVdf(_title)}\"");
        vdf.AppendLine($"  \"description\"     \"{EscapeVdf(_description)}\"");
        vdf.AppendLine($"  \"changenote\"      \"{EscapeVdf(_changeNote)}\"");
        if (File.Exists(_previewImagePath))
            vdf.AppendLine($"  \"previewfile\"    \"{EscapeVdf(_previewImagePath)}\"");
        vdf.AppendLine("}");

        File.WriteAllText(vdfPath, vdf.ToString());

        // Find SteamCMD binary
#if UNITY_EDITOR_WIN
        var steamCmdCandidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam", "steamcmd.exe"),
            @"C:\SteamCMD\steamcmd.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "steamcmd", "steamcmd.exe"),
        };
#elif UNITY_EDITOR_OSX
        var steamCmdCandidates = new[]
        {
            "/usr/local/bin/steamcmd",
            "/opt/homebrew/bin/steamcmd",
        };
#else
        var steamCmdCandidates = new[]
        {
            "/usr/bin/steamcmd",
            "/usr/games/steamcmd",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".steam", "steamcmd", "steamcmd.sh"),
        };
#endif

        string steamCmdBin = null;
        string steamCmdDir = null;
        foreach (var p in steamCmdCandidates)
        {
            if (!File.Exists(p)) continue;
            steamCmdBin = p;
            steamCmdDir = Path.GetDirectoryName(p);
            break;
        }

        if (steamCmdBin == null)
        {
            EditorUtility.RevealInFinder(vdfPath);
#if UNITY_EDITOR_WIN
            SetStatus(
                "SteamCMD not found.\n\n" +
                "Download steamcmd.zip from https://developer.valvesoftware.com/wiki/SteamCMD and extract it to C:\\SteamCMD\\\n\n" +
                $"Then run manually in a Command Prompt:\nsteamcmd +login YOUR_USERNAME +workshop_build_item \"{vdfPath}\" +quit",
                MessageType.Warning);
#elif UNITY_EDITOR_OSX
            SetStatus(
                "SteamCMD not found. Install with: brew install steamcmd\n\n" +
                $"Then run manually:\nDYLD_LIBRARY_PATH=<steamcmd_dir> steamcmd " +
                $"+login YOUR_USERNAME YOUR_PASSWORD YOUR_STEAMGUARD_CODE +workshop_build_item \"{vdfPath}\" +quit",
                MessageType.Warning);
#else
            SetStatus(
                "SteamCMD not found. Install the steamcmd package, then retry.\n\n" +
                $"VDF file: {vdfPath}",
                MessageType.Warning);
#endif
            return;
        }

        // Open a terminal window so the user can authenticate interactively
#if UNITY_EDITOR_WIN
        var bat = Path.Combine(Path.GetTempPath(), "cumrooms_workshop_upload.bat");
        File.WriteAllText(bat,
            "@echo off\r\n" +
            $"\"{steamCmdBin}\" +login \"{_steamUsername}\" +workshop_build_item \"{vdfPath}\" +quit\r\n" +
            "pause\r\n");
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "cmd.exe",
            Arguments       = $"/k \"{bat}\"",
            UseShellExecute = true,
        });
#elif UNITY_EDITOR_OSX
        var shellCmd = $"export DYLD_LIBRARY_PATH={ShellQuote(steamCmdDir)}; " +
                       $"{ShellQuote(steamCmdBin)} +login {ShellQuote(_steamUsername)} +workshop_build_item {ShellQuote(vdfPath)} +quit; " +
                       "read -p 'Press Enter to close: '";
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "osascript",
            Arguments       = $"-e \"tell application \\\"Terminal\\\" to do script \\\"{shellCmd.Replace("\\", "\\\\").Replace("\"", "\\\"")}\\\"\"",
            UseShellExecute = false,
        });
#else
        var linuxCommand = $"{ShellQuote(steamCmdBin)} +login {ShellQuote(_steamUsername)} +workshop_build_item {ShellQuote(vdfPath)} +quit; " +
                           "read -p 'Press Enter to close: '";
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "x-terminal-emulator",
            Arguments = $"-e bash -lc {ShellQuote(linuxCommand)}",
            UseShellExecute = false,
        });
#endif

        SetStatus(
            "Terminal opened. Follow the instructions shown there.\n" +
            $"VDF file: {vdfPath}",
            MessageType.Info);
    }

    private static void CopyDirectory(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (var file in Directory.GetFiles(src))
            File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), overwrite: true);
        foreach (var dir in Directory.GetDirectories(src))
            CopyDirectory(dir, Path.Combine(dst, Path.GetFileName(dir)));
    }

    private void LoadPublishedIdForMod()
    {
        _activeModId = "";
        _publishedFileIdStr = "";
        if (!TryReadManifest(out var manifest, out _)) return;
        _activeModId = manifest.modId;
        if (!string.IsNullOrEmpty(_activeModId))
            _publishedFileIdStr = EditorPrefs.GetString(ItemIdKey(_activeModId), "");
    }

    private bool TryReadManifest(out ModManifest manifest, out string error)
    {
        manifest = null;
        var path = Path.Combine(_modFolder ?? "", "manifest.json");
        if (!File.Exists(path))
        {
            error = "manifest.json not found in the selected mod folder.";
            return false;
        }

        try { manifest = JsonUtility.FromJson<ModManifest>(File.ReadAllText(path)); }
        catch (Exception e)
        {
            error = $"manifest.json is invalid: {e.Message}";
            return false;
        }

        if (manifest == null || manifest.schemaVersion != ModManifest.CurrentSchemaVersion ||
            manifest.modApiVersion != ModManifest.CurrentModApiVersion || string.IsNullOrWhiteSpace(manifest.modId))
        {
            error = "Rebuild this mod with the current ModKit before publishing.";
            return false;
        }

        error = null;
        return true;
    }

    private static string ItemIdKey(string modId) => "CRWorkshop_ItemID_" + modId;

    private static string EscapeVdf(string value) =>
        (value ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", "\\n");

    private static string ShellQuote(string value) => "'" + (value ?? "").Replace("'", "'\\''") + "'";

    private void SetStatus(string msg, MessageType type)
    {
        _statusMessage = msg;
        _statusType = type;
        Repaint();
    }
}
