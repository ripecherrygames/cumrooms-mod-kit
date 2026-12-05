using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Mods;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEngine;

public class ModKitBuilder : EditorWindow
{
    [Serializable]
    private class ProjectModSettings
    {
        public string modId;
    }

    private string _modName = "My Mod";
    private string _modId = "";
    private string _author = "";
    private string _version = "1.0.0";
    private string _description = "";
    private string _targetGameVersion = ModManifest.CurrentGameVersion;
    private string _outputPath = "";
    private string _gameProjectPath = "";
    private bool _canCopy;

    private bool _exportItems         = true;
    private bool _exportCharacters    = true;
    private bool _exportLevels        = true;
    private bool _exportSexAnimations = true;
    private bool _exportProceduralProps = true;
    private bool _exportScripts;

    private Vector2 _scroll;
    private string _statusMessage = "";
    private MessageType _statusType = MessageType.None;

    [MenuItem("Cumrooms Mod Kit/Mod Builder")]
    public static void Open() => GetWindow<ModKitBuilder>("Mod Builder");

    // Headless entry point used by CI and local verification:
    // Unity -batchmode -quit -projectPath <path> -executeMethod ModKitBuilder.BuildFromCommandLine
    public static void BuildFromCommandLine()
    {
        var builder = CreateInstance<ModKitBuilder>();
        builder.OnEnable();

        var commandLineContent = Environment.GetEnvironmentVariable("CUMROOMS_MODKIT_CONTENT");
        var contentFilter = new HashSet<string>(
            (commandLineContent ?? "items,characters,levels,animations,props,scripts")
                .Split(',').Select(value => value.Trim().ToLowerInvariant()));
        var overrideSelections = commandLineContent != null;
        var items = (overrideSelections || builder._exportItems) && contentFilter.Contains("items") ? FindAllAssets<ModItemData>() : new List<ModItemData>();
        var characters = (overrideSelections || builder._exportCharacters) && contentFilter.Contains("characters") ? FindAllAssets<ModCharacterData>() : new List<ModCharacterData>();
        var levels = (overrideSelections || builder._exportLevels) && contentFilter.Contains("levels") ? FindAllAssets<ModLevelData>() : new List<ModLevelData>();
        var animations = (overrideSelections || builder._exportSexAnimations) && contentFilter.Contains("animations") ? FindAllAssets<ModSexAnimationData>() : new List<ModSexAnimationData>();
        var props = (overrideSelections || builder._exportProceduralProps) && contentFilter.Contains("props") ? FindAllAssets<ModProceduralPropData>() : new List<ModProceduralPropData>();
        var scripts = (overrideSelections || builder._exportScripts) && contentFilter.Contains("scripts");
        builder.BuildMod(items, characters, levels, animations, props, scripts);

        if (builder._statusType == MessageType.Error)
            throw new InvalidOperationException(builder._statusMessage);
        Debug.Log("[ModKitBuilder] Command-line build result: " + builder._statusMessage);
    }

    [MenuItem("Cumrooms Mod Kit/Fix Missing Scripts in Prefabs")]
    public static void FixMissingScriptsInPrefabs()
    {
        var total = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var go   = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) continue;
            var removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            if (removed > 0) { EditorUtility.SetDirty(go); total += removed; }
        }
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Fix Missing Scripts",
            total > 0 ? $"Removed {total} missing script(s) from prefabs." : "No missing scripts found.",
            "OK");
    }

    private void OnEnable()
    {
        _modName         = EditorPrefs.GetString("CRModKit_ModName",  "My Mod");
        _modId           = LoadProjectModId();
        _author          = EditorPrefs.GetString("CRModKit_Author",   "");
        _version         = EditorPrefs.GetString("CRModKit_Version",  "1.0.0");
        _description     = EditorPrefs.GetString("CRModKit_Desc",     "");
        _targetGameVersion = EditorPrefs.GetString("CRModKit_ExperimentalTargetVersion", ModManifest.CurrentGameVersion);
        _outputPath      = EditorPrefs.GetString("CRModKit_Output",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "MyMod"));
        _gameProjectPath = EditorPrefs.GetString("CRModKit_GamePath", "");
        var commandLineOutput = Environment.GetEnvironmentVariable("CUMROOMS_MODKIT_OUTPUT");
        var commandLineGamePath = Environment.GetEnvironmentVariable("CUMROOMS_GAME_PROJECT_PATH");
        if (commandLineOutput != null) _outputPath = commandLineOutput;
        if (commandLineGamePath != null) _gameProjectPath = commandLineGamePath;
        _modName = Environment.GetEnvironmentVariable("CUMROOMS_MODKIT_NAME") ?? _modName;
        _author = Environment.GetEnvironmentVariable("CUMROOMS_MODKIT_AUTHOR") ?? _author;
        _exportItems         = EditorPrefs.GetBool("CRModKit_ExItems",    true);
        _exportCharacters    = EditorPrefs.GetBool("CRModKit_ExChars",    true);
        _exportLevels        = EditorPrefs.GetBool("CRModKit_ExLevels",   true);
        _exportSexAnimations = EditorPrefs.GetBool("CRModKit_ExSexAnims", true);
        _exportProceduralProps = EditorPrefs.GetBool("CRModKit_ExProps", true);
        _exportScripts = EditorPrefs.GetBool("CRModKit_ExScripts", false);
        if (!Guid.TryParse(_modId, out _))
        {
            _modId = Guid.NewGuid().ToString("N");
            SaveProjectModId(_modId);
        }
        RefreshCanCopy();
    }

    private void Save()
    {
        EditorPrefs.SetString("CRModKit_ModName",  _modName);
        EditorPrefs.SetString("CRModKit_ModId",    _modId);
        SaveProjectModId(_modId);
        EditorPrefs.SetString("CRModKit_Author",   _author);
        EditorPrefs.SetString("CRModKit_Version",  _version);
        EditorPrefs.SetString("CRModKit_Desc",     _description);
        EditorPrefs.SetString("CRModKit_ExperimentalTargetVersion", _targetGameVersion);
        EditorPrefs.SetString("CRModKit_Output",   _outputPath);
        EditorPrefs.SetString("CRModKit_GamePath", _gameProjectPath);
        EditorPrefs.SetBool("CRModKit_ExItems",    _exportItems);
        EditorPrefs.SetBool("CRModKit_ExChars",    _exportCharacters);
        EditorPrefs.SetBool("CRModKit_ExLevels",   _exportLevels);
        EditorPrefs.SetBool("CRModKit_ExSexAnims", _exportSexAnimations);
        EditorPrefs.SetBool("CRModKit_ExProps", _exportProceduralProps);
        EditorPrefs.SetBool("CRModKit_ExScripts", _exportScripts);
        RefreshCanCopy();
    }

    private void RefreshCanCopy()
    {
        _canCopy = !string.IsNullOrWhiteSpace(_gameProjectPath)
                   && !string.IsNullOrWhiteSpace(_modName)
                   && Directory.Exists(_outputPath)
                   && File.Exists(Path.Combine(_outputPath, "manifest.json"));
    }

    private void OnGUI()
    {
        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        EditorGUI.BeginChangeCheck();

        EditorGUILayout.LabelField("Mod Info", EditorStyles.boldLabel);
        _modName     = EditorGUILayout.TextField("Mod Name",    _modName);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PrefixLabel("Stable Mod ID");
        EditorGUILayout.SelectableLabel(_modId, EditorStyles.textField, GUILayout.Height(EditorGUIUtility.singleLineHeight));
        if (GUILayout.Button("Regenerate", GUILayout.Width(85)) &&
            EditorUtility.DisplayDialog("Regenerate Mod ID?",
                "Existing saves and Workshop updates use this ID. Only regenerate it when creating a different mod.",
                "Regenerate", "Cancel"))
        {
            _modId = Guid.NewGuid().ToString("N");
            Save();
        }
        EditorGUILayout.EndHorizontal();
        _author      = EditorGUILayout.TextField("Author",      _author);
        _version     = EditorGUILayout.TextField("Version",     _version);
        _description = EditorGUILayout.TextField("Description", _description);
        _targetGameVersion = EditorGUILayout.TextField("Target Game Version", _targetGameVersion);

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Output", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        _outputPath = EditorGUILayout.TextField("Output Folder", _outputPath);
        if (GUILayout.Button("...", GUILayout.Width(30)))
        {
            var picked = EditorUtility.OpenFolderPanel("Select output folder", _outputPath, "");
            if (!string.IsNullOrEmpty(picked)) { _outputPath = picked; Save(); }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Content", EditorStyles.boldLabel);

        var allItems         = FindAllAssets<ModItemData>();
        var allCharacters    = FindAllAssets<ModCharacterData>();
        var allLevels        = FindAllAssets<ModLevelData>();
        var allSexAnimations = FindAllAssets<ModSexAnimationData>();
        var allProps = FindAllAssets<ModProceduralPropData>();

        EditorGUI.BeginDisabledGroup(allItems.Count == 0);
        _exportItems = EditorGUILayout.ToggleLeft($"Items ({allItems.Count} found)", _exportItems && allItems.Count > 0);
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(allCharacters.Count == 0);
        _exportCharacters = EditorGUILayout.ToggleLeft($"Characters ({allCharacters.Count} found)", _exportCharacters && allCharacters.Count > 0);
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(allLevels.Count == 0);
        _exportLevels = EditorGUILayout.ToggleLeft($"Levels ({allLevels.Count} found)", _exportLevels && allLevels.Count > 0);
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(allSexAnimations.Count == 0);
        _exportSexAnimations = EditorGUILayout.ToggleLeft($"Sex Animations ({allSexAnimations.Count} found)", _exportSexAnimations && allSexAnimations.Count > 0);
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(allProps.Count == 0);
        _exportProceduralProps = EditorGUILayout.ToggleLeft($"Procedural Props ({allProps.Count} found)",
            _exportProceduralProps && allProps.Count > 0);
        EditorGUI.EndDisabledGroup();
        _exportScripts = EditorGUILayout.ToggleLeft("Scripts (ModContent.dll)", _exportScripts);

        var items         = _exportItems         ? allItems         : new List<ModItemData>();
        var characters    = _exportCharacters    ? allCharacters    : new List<ModCharacterData>();
        var levels        = _exportLevels        ? allLevels        : new List<ModLevelData>();
        var sexAnimations = _exportSexAnimations ? allSexAnimations : new List<ModSexAnimationData>();
        var props = _exportProceduralProps ? allProps : new List<ModProceduralPropData>();

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Platform", EditorStyles.boldLabel);
        DrawPlatformRow("Windows", BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64, "Windows Build Support");
        DrawPlatformRow("macOS",   BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX,       "Mac Build Support");
        DrawPlatformRow("Linux",   BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64,   "Linux Build Support");
        EditorGUILayout.HelpBox(
            $"This build exports only the active target ({EditorUserBuildSettings.activeBuildTarget}). " +
            "Switch target before building, or use -buildTarget for command-line builds. Existing output for other platforms is preserved.",
            MessageType.Info);

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Testing", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        _gameProjectPath = EditorGUILayout.TextField("Game Data Folder", _gameProjectPath);
        if (GUILayout.Button("...", GUILayout.Width(30)))
        {
            var picked = EditorUtility.OpenFolderPanel("Select Cumrooms game data folder", _gameProjectPath, "");
            if (!string.IsNullOrEmpty(picked)) { _gameProjectPath = picked; Save(); }
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.HelpBox("Windows: C:\\Users\\<YourName>\\AppData\\LocalLow\\Moon Loom Studio\\Cumrooms", MessageType.None);

        EditorGUILayout.Space(16);
        if (EditorGUI.EndChangeCheck()) Save();

        var nothingSelected = items.Count + characters.Count + levels.Count + sexAnimations.Count + props.Count == 0 &&
                              !_exportScripts;
        EditorGUI.BeginDisabledGroup(nothingSelected);
        if (GUILayout.Button(nothingSelected ? "Select at least one content type" : "Build Mod", GUILayout.Height(36)))
            BuildMod(items, characters, levels, sexAnimations, props, _exportScripts);
        EditorGUI.EndDisabledGroup();

        EditorGUI.BeginDisabledGroup(!_canCopy);
        if (GUILayout.Button("Copy to Testing Folder", GUILayout.Height(28)))
            CopyToTesting();
        EditorGUI.EndDisabledGroup();

        if (!string.IsNullOrEmpty(_statusMessage))
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.HelpBox(_statusMessage, _statusType);
        }

        EditorGUILayout.EndScrollView();
    }

    private void BuildMod(List<ModItemData> items, List<ModCharacterData> characters,
        List<ModLevelData> levels, List<ModSexAnimationData> sexAnimations,
        List<ModProceduralPropData> props, bool exportScripts)
    {
        if (string.IsNullOrWhiteSpace(_modName) || string.IsNullOrWhiteSpace(_author))
        {
            SetStatus("Mod Name and Author are required.", MessageType.Error);
            return;
        }
        if (!Guid.TryParseExact(_modId, "N", out _))
        {
            SetStatus("Stable Mod ID is invalid. Use Regenerate to create one.", MessageType.Error);
            return;
        }
        if (items.Count + characters.Count + levels.Count + sexAnimations.Count + props.Count == 0)
        {
            if (exportScripts)
                BuildScriptsOnly();
            else
                SetStatus("Select at least one content type.", MessageType.Error);
            return;
        }

        if (!ValidateBuildInputs(items, characters, levels, sexAnimations, props)) return;
        FixDirectModScripts(items);

        // Sync the asset database with disk before touching any bundle names — avoids
        // "modification time mismatch" import errors when a previous build crashed mid-cleanup.
        AssetDatabase.Refresh();

        // Clear every stale bundle assignment left over from any previous build session
        // (handles the case where cleanup was skipped because of a crash or early return).
        foreach (var bn in AssetDatabase.GetAllAssetBundleNames())
            foreach (var stalePath in AssetDatabase.GetAssetPathsFromAssetBundle(bn))
            {
                var si = AssetImporter.GetAtPath(stalePath);
                if (si != null) si.assetBundleName = "";
            }
        AssetDatabase.RemoveUnusedAssetBundleNames();

        var assigned = new List<string>(); // paths we touched, to reset after build

        try
        {
            // Wipe only a confirmed mod output so stale bundles don't accumulate.
            if (!PrepareOutputDirectory()) return;

            // --- Assign AssetBundle names ---
            var rootAssetPaths = new List<string>(); // top-level mod assets for GetDependencies

            void Assign(string assetPath, string bundleName)
            {
                if (string.IsNullOrEmpty(assetPath)) return;
                var imp = AssetImporter.GetAtPath(assetPath);
                if (imp == null) return;
                imp.assetBundleName = bundleName;
                assigned.Add(assetPath);
            }

            void Track(string assetPath)
            {
                if (!string.IsNullOrEmpty(assetPath)) rootAssetPaths.Add(assetPath);
            }

            // Unique bundle name per mod so multiple mods never share an internal bundle name,
            // which would cause Unity to refuse loading the second mod's bundle.
            var contentBundleName = "mod_" + Regex.Replace(_modName.ToLowerInvariant(), @"[^a-z0-9]", "_");

            foreach (var item in items)
            {
                var p = AssetDatabase.GetAssetPath(item);
                Assign(p, contentBundleName); Track(p);
                if (item.handPrefab != null)
                {
                    p = AssetDatabase.GetAssetPath(item.handPrefab);
                    Assign(p, contentBundleName); Track(p);
                }
            }

            foreach (var ch in characters)
            {
                var p = AssetDatabase.GetAssetPath(ch);
                Assign(p, contentBundleName); Track(p);
                if (ch.characterPrefab != null)
                {
                    p = AssetDatabase.GetAssetPath(ch.characterPrefab);
                    Assign(p, contentBundleName); Track(p);
                }
            }

            foreach (var anim in sexAnimations)
            {
                var p = AssetDatabase.GetAssetPath(anim);
                Assign(p, contentBundleName); Track(p);
                if (anim.animationPrefab != null)
                {
                    p = AssetDatabase.GetAssetPath(anim.animationPrefab);
                    Assign(p, contentBundleName); Track(p);
                }
            }

            foreach (var prop in props)
            {
                var path = AssetDatabase.GetAssetPath(prop);
                Assign(path, contentBundleName);
                Track(path);
                if (prop.definition.prefab != null)
                    Track(AssetDatabase.GetAssetPath(prop.definition.prefab));
            }

            foreach (var lvl in levels)
            {
                var p = AssetDatabase.GetAssetPath(lvl);
                Assign(p, contentBundleName); Track(p);

                if (lvl.proceduralRooms != null)
                {
                    foreach (var room in lvl.proceduralRooms)
                    {
                        if (room == null) continue;
                        p = AssetDatabase.GetAssetPath(room.gameObject);
                        Assign(p, contentBundleName); Track(p);
                    }
                }

                if (lvl.scene == null)
                {
                    Debug.LogWarning($"[ModKit] Level '{lvl.levelName}' has no scene assigned — drag a .unity file into its Scene field.");
                    continue;
                }

                var scenePath       = AssetDatabase.GetAssetPath(lvl.scene);
                var sceneBundleName = "scene_" + Regex.Replace(
                    Path.GetFileNameWithoutExtension(scenePath).ToLowerInvariant(), @"[^a-z0-9]", "_");
                Assign(scenePath, sceneBundleName); Track(scenePath);
                lvl.sceneBundleName = sceneBundleName;
                EditorUtility.SetDirty(lvl);
            }

            AssetDatabase.SaveAssets();

            // --- Bundle all project-level shader assets found in mod dependencies ---
            var allDeps = AssetDatabase.GetDependencies(rootAssetPaths.ToArray(), recursive: true);
            foreach (var dep in allDeps)
            {
                if (dep.EndsWith(".shader", StringComparison.OrdinalIgnoreCase) ||
                    dep.EndsWith(".shadergraph", StringComparison.OrdinalIgnoreCase))
                    Assign(dep, contentBundleName);
            }

            // --- Detect built-in shaders (can't be bundled, must live in the player) ---
            var pathsToScan = new HashSet<string>(rootAssetPaths.Concat(allDeps));
            var builtinIds = CollectBuiltinShaderIds(pathsToScan);

            // --- Build only the active target. Building several standalone targets in one
            // editor process can leave serialized type trees/imported assets in the wrong state. ---
            var allPlatforms = new[]
            {
                (BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64, "windows"),
                (BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX,       "macos"),
                (BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64,   "linux"),
            };

            var platformsToRun = allPlatforms
                .Where(p => p.Item2 == EditorUserBuildSettings.activeBuildTarget)
                .ToArray();
            if (platformsToRun.Length != 1 || !BuildPipeline.IsBuildTargetSupported(platformsToRun[0].Item1, platformsToRun[0].Item2))
            {
                SetStatus($"Active build target '{EditorUserBuildSettings.activeBuildTarget}' is not a supported standalone target or its module is missing.", MessageType.Error);
                return;
            }

            var builtPlatforms = new List<(BuildTarget target, string folder)>();

            foreach (var (group, target, folder) in platformsToRun)
            {
                var platformBundlesPath = Path.Combine(_outputPath, folder, "bundles");
                var platformOutputPath = Path.Combine(_outputPath, folder);
                if (Directory.Exists(platformOutputPath))
                    Directory.Delete(platformOutputPath, recursive: true);
                Directory.CreateDirectory(platformBundlesPath);
                var m = BuildPipeline.BuildAssetBundles(
                    platformBundlesPath,
                    BuildAssetBundleOptions.ForceRebuildAssetBundle,
                    target);
                if (m == null)
                {
                    SetStatus($"BuildAssetBundles failed for {target} — check the Console.", MessageType.Error);
                    return;
                }
                builtPlatforms.Add((target, folder));
            }

            if (builtPlatforms.Count == 0)
            {
                SetStatus("No supported build platforms found. Install at least Windows Build Support in Unity Hub.", MessageType.Error);
                return;
            }

            // --- Patch game GraphicsSettings for built-in shaders ---
            var builtinPatchCount = 0;
            if (builtinIds.Count > 0 && !string.IsNullOrWhiteSpace(_gameProjectPath))
            {
                builtinPatchCount = PatchGameGraphicsSettings(_gameProjectPath, builtinIds);
                if (builtinPatchCount > 0)
                    Debug.Log($"[ModKit] Added {builtinPatchCount} built-in shader(s) to game GraphicsSettings.");
            }

            // --- DLL (platform-independent, copy into every platform folder) ---
            var hasAssembly = false;
            var requiresAssembly = exportScripts || items.Any(i => !string.IsNullOrEmpty(i.scriptClass)) ||
                                   allDeps.Any(p => p.StartsWith("Assets/ModContent/", StringComparison.OrdinalIgnoreCase) &&
                                                    p.EndsWith(".cs", StringComparison.OrdinalIgnoreCase));
            if (requiresAssembly)
            {
                var assemblyBytes = CompileModScripts(requirePlugin: false);

                foreach (var (_, folder) in builtPlatforms)
                    File.WriteAllBytes(Path.Combine(_outputPath, folder, "bundles", ModManifest.DefaultAssemblyFileName),
                        assemblyBytes);
                hasAssembly = true;
            }

            // --- manifest.json ---
            var declaredPlatforms = new HashSet<string>(builtPlatforms.Select(p => p.folder), StringComparer.OrdinalIgnoreCase);

            var modManifest = CreateManifest();
            modManifest.platforms = declaredPlatforms.OrderBy(p => p).ToArray();
            modManifest.hasItems = items.Count > 0;
            modManifest.hasCharacters = characters.Count > 0;
            modManifest.hasLevels = levels.Count > 0;
            modManifest.hasSexAnimations = sexAnimations.Count > 0;
            modManifest.hasProceduralProps = props.Count > 0;
            modManifest.hasAssembly = hasAssembly;
            modManifest.assemblyFileName = hasAssembly ? ModManifest.DefaultAssemblyFileName : "";
            modManifest.contentBundleName = contentBundleName;
            WriteManifest(modManifest);

            var builtNames   = string.Join(", ", builtPlatforms.Select(p => p.folder));
            var skippedCount = 0;
            var platformNote = $"\nBuilt active target: {builtNames}. Package contains: {string.Join(", ", declaredPlatforms.OrderBy(p => p))}.";
            var shaderNote = builtinIds.Count > 0 && string.IsNullOrWhiteSpace(_gameProjectPath)
                ? $"\nWARNING: {builtinIds.Count} built-in shader(s) used. Set Game Project Path to auto-patch GraphicsSettings."
                : builtinPatchCount > 0
                    ? $"\nPatched {builtinPatchCount} built-in shader(s) into game GraphicsSettings."
                    : "";
            var hasWarning = skippedCount > 0 || (builtinIds.Count > 0 && string.IsNullOrWhiteSpace(_gameProjectPath));
            SetStatus($"Build complete!\n{_outputPath}{platformNote}{shaderNote}", hasWarning ? MessageType.Warning : MessageType.Info);
            if (!Application.isBatchMode)
                EditorUtility.RevealInFinder(_outputPath);
        }
        catch (Exception e)
        {
            SetStatus($"Build error: {e.Message}", MessageType.Error);
            Debug.LogException(e);
        }
        finally
        {
            // Always reset bundle names — even if the build failed or returned early.
            foreach (var p in assigned)
            {
                var imp = AssetImporter.GetAtPath(p);
                if (imp != null) imp.assetBundleName = "";
            }
            AssetDatabase.RemoveUnusedAssetBundleNames();
            AssetDatabase.SaveAssets();
        }
    }

    private ModManifest CreateManifest() => new ModManifest
    {
        schemaVersion = ModManifest.CurrentSchemaVersion,
        modId = _modId,
        modName = _modName,
        author = _author,
        version = _version,
        description = _description,
        modApiVersion = ModManifest.CurrentModApiVersion,
        targetGameVersion = _targetGameVersion,
        unityVersion = Application.unityVersion
    };

    private void WriteManifest(ModManifest manifest) =>
        File.WriteAllText(Path.Combine(_outputPath, "manifest.json"), JsonUtility.ToJson(manifest, prettyPrint: true));

    private void BuildScriptsOnly()
    {
        try
        {
            var assembly = CompileModScripts(requirePlugin: true);
            if (!PrepareOutputDirectory())
                return;
            Directory.CreateDirectory(_outputPath);
            File.WriteAllBytes(Path.Combine(_outputPath, ModManifest.DefaultAssemblyFileName), assembly);
            var manifest = CreateManifest();
            manifest.scriptOnly = true;
            manifest.hasAssembly = true;
            manifest.assemblyFileName = ModManifest.DefaultAssemblyFileName;
            manifest.platforms = Array.Empty<string>();
            WriteManifest(manifest);
            SetStatus($"Script mod built successfully.\n{_outputPath}", MessageType.Info);
            if (!Application.isBatchMode)
                EditorUtility.RevealInFinder(_outputPath);
        }
        catch (Exception exception)
        {
            SetStatus($"Script build error: {exception.Message}", MessageType.Error);
            Debug.LogException(exception);
        }
    }

    private static byte[] CompileModScripts(bool requirePlugin)
    {
        var plugins = TypeCache.GetTypesDerivedFrom<ModPlugin>().Where(type =>
            type.Assembly.GetName().Name == "ModContent" && !type.IsAbstract && !type.ContainsGenericParameters)
            .ToArray();
        if (plugins.Length > 1 || (requirePlugin && plugins.Length == 0) ||
            (plugins.Length == 1 && plugins[0].GetConstructor(Type.EmptyTypes) == null))
            throw new InvalidOperationException("A script-only mod needs one concrete ModPlugin with a public parameterless constructor. A bundled mod can also declare one.");

        var target = EditorUserBuildSettings.activeBuildTarget;
        var group = BuildPipeline.GetBuildTargetGroup(target);
        if (group != BuildTargetGroup.Standalone || !BuildPipeline.IsBuildTargetSupported(group, target))
            throw new InvalidOperationException("Switch to an installed standalone target before compiling scripts.");

        var scratch = Path.GetFullPath(Path.Combine("Library", "ModKitPlayerScripts", Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(scratch);
        try
        {
            PlayerBuildInterface.CompilePlayerScripts(new ScriptCompilationSettings
            {
                target = target,
                group = group
            }, scratch);
            var assemblyPath = Path.Combine(scratch, ModManifest.DefaultAssemblyFileName);
            if (!File.Exists(assemblyPath))
                throw new InvalidOperationException("ModContent.dll was not compiled. Check the Console and place runtime scripts under Assets/ModContent.");
            var bytes = File.ReadAllBytes(assemblyPath);
            if (ContainsAscii(bytes, "OpenURL"))
                throw new InvalidOperationException("ModContent.dll uses UnityEngine.Application.OpenURL, which is not allowed in Workshop mods.");
            return bytes;
        }
        finally
        {
            Directory.Delete(scratch, recursive: true);
        }
    }

    private static bool ContainsAscii(byte[] bytes, string value)
    {
        if (bytes == null || string.IsNullOrEmpty(value) || bytes.Length < value.Length) return false;
        for (var i = 0; i <= bytes.Length - value.Length; i++)
        {
            var matches = true;
            for (var j = 0; j < value.Length; j++)
            {
                if (bytes[i + j] == (byte)value[j]) continue;
                matches = false;
                break;
            }
            if (matches) return true;
        }
        return false;
    }

    private bool ValidateBuildInputs(List<ModItemData> items, List<ModCharacterData> characters,
        List<ModLevelData> levels, List<ModSexAnimationData> sexAnimations, List<ModProceduralPropData> props)
    {
        var errors = new List<string>();
        var networkSpawnIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.itemName)) errors.Add($"Item '{item.name}' has no itemName.");
            if (item.handPrefab == null && item.unlockableType == ModItemData.ModUnlockableType.No)
                errors.Add($"Item '{item.itemName}' has no hand prefab.");
            if (item.networkSpawnables == null) continue;
            foreach (var spawnable in item.networkSpawnables)
            {
                if (spawnable == null)
                {
                    errors.Add($"Item '{item.itemName}' has an empty multiplayer spawnable entry.");
                    continue;
                }
                var spawnId = spawnable.spawnId?.Trim();
                if (string.IsNullOrWhiteSpace(spawnId))
                    errors.Add($"Item '{item.itemName}' has a multiplayer spawnable without an ID.");
                else if (!Regex.IsMatch(spawnId, "^[A-Za-z0-9._-]+$"))
                    errors.Add($"Multiplayer spawn ID '{spawnId}' may only use letters, numbers, '.', '_' and '-'.");
                else if (!networkSpawnIds.Add(spawnId))
                    errors.Add($"Multiplayer spawn ID '{spawnId}' is duplicated in this mod.");
                if (spawnable.prefab == null)
                    errors.Add($"Multiplayer spawnable '{spawnId}' has no prefab.");
                else if (spawnable.synchronizePhysics && spawnable.prefab.GetComponent<Rigidbody>() == null)
                    errors.Add($"Multiplayer spawnable '{spawnId}' synchronizes physics but its prefab root has no Rigidbody.");
                if (spawnable.defaultLifetime < 0f || spawnable.defaultLifetime > 300f)
                    errors.Add($"Multiplayer spawnable '{spawnId}' lifetime must be between 0 and 300 seconds.");
            }
        }
        foreach (var character in characters)
        {
            if (string.IsNullOrWhiteSpace(character.characterName)) errors.Add($"Character '{character.name}' has no characterName.");
            if (character.characterPrefab == null) errors.Add($"Character '{character.characterName}' has no prefab.");
        }
        foreach (var level in levels)
        {
            if (string.IsNullOrWhiteSpace(level.levelName)) errors.Add($"Level '{level.name}' has no levelName.");
            if (level.scene == null) errors.Add($"Level '{level.levelName}' has no scene assigned.");
            if (level.proceduralRooms == null) continue;
            var roomNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var room in level.proceduralRooms)
            {
                if (room == null) { errors.Add($"Level '{level.levelName}' has a missing procedural room reference."); continue; }
                if (!roomNames.Add(room.name)) errors.Add($"Level '{level.levelName}' repeats procedural room name '{room.name}'.");
                if (room.localBounds.size.x <= 0.1f || room.localBounds.size.y <= 0.1f || room.localBounds.size.z <= 0.1f)
                    errors.Add($"Procedural room '{room.name}' has invalid Local Bounds.");
                if (room.GetSockets().Length == 0)
                    errors.Add($"Procedural room '{room.name}' has no Room Socket.");
            }
        }
        foreach (var animation in sexAnimations)
        {
            if (string.IsNullOrWhiteSpace(animation.animationName)) errors.Add($"Animation '{animation.name}' has no animationName.");
            if (animation.animationPrefab == null) errors.Add($"Animation '{animation.animationName}' has no prefab.");
        }

        var propIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var prop in props)
        {
            if (prop.definition == null)
                errors.Add($"Procedural prop '{prop.name}' has no definition.");
            else if (!prop.definition.Validate(out var error))
                errors.Add($"Procedural prop '{prop.name}': {error}");
            else if (!propIds.Add(prop.definition.id))
                errors.Add($"Duplicate procedural prop ID '{prop.definition.id}'.");
            else if (prop.definition.prefab != null && !PrefabUtility.IsPartOfPrefabAsset(prop.definition.prefab))
                errors.Add($"Procedural prop '{prop.name}' must reference a prefab asset.");
        }

        var duplicateNames = items.Select(i => i.itemName)
            .Concat(characters.Select(c => c.characterName))
            .Concat(levels.Select(l => l.levelName))
            .Concat(sexAnimations.Select(a => a.animationName))
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray();
        if (duplicateNames.Length > 0)
            errors.Add("Duplicate content names: " + string.Join(", ", duplicateNames));

        var postLayers = UnityEngine.Object.FindObjectsOfType<UnityEngine.Rendering.PostProcessing.PostProcessLayer>();
        var postVolumes = UnityEngine.Object.FindObjectsOfType<UnityEngine.Rendering.PostProcessing.PostProcessVolume>();
        if (postLayers.Length > 0 || postVolumes.Length > 0)
            errors.Add("The open scene contains PostProcessLayer/PostProcessVolume components. Remove them; the game injects post-processing at runtime.");

        if (errors.Count == 0) return true;
        SetStatus("Build validation failed:\n• " + string.Join("\n• ", errors), MessageType.Error);
        return false;
    }

    private bool PrepareOutputDirectory()
    {
        if (string.IsNullOrWhiteSpace(_outputPath))
        {
            SetStatus("Select a dedicated output folder.", MessageType.Error);
            return false;
        }

        var fullOutput = Path.GetFullPath(_outputPath);
        var projectRoot = Path.GetFullPath(Path.GetDirectoryName(Application.dataPath));
        if (fullOutput == Path.GetPathRoot(fullOutput) ||
            fullOutput.Equals(projectRoot, StringComparison.OrdinalIgnoreCase) ||
            fullOutput.Equals(Application.dataPath, StringComparison.OrdinalIgnoreCase))
        {
            SetStatus("The project, Assets folder, or filesystem root cannot be used as mod output.", MessageType.Error);
            return false;
        }

        if (!Directory.Exists(fullOutput)) return true;
        var entries = Directory.GetFileSystemEntries(fullOutput);
        if (entries.Length == 0) return true;

        var existingManifestPath = Path.Combine(fullOutput, "manifest.json");
        var ownedByThisMod = false;
        if (File.Exists(existingManifestPath))
        {
            try
            {
                var oldManifest = JsonUtility.FromJson<ModManifest>(File.ReadAllText(existingManifestPath));
                ownedByThisMod = oldManifest != null && oldManifest.modId == _modId;
            }
            catch { }
        }

        if (!ownedByThisMod && !EditorUtility.DisplayDialog("Replace output folder?",
                $"The selected folder contains files not identified as output for this mod:\n\n{fullOutput}\n\nIts contents will be deleted.",
                "Delete and Build", "Cancel"))
        {
            SetStatus("Build cancelled; output folder was not changed.", MessageType.Warning);
            return false;
        }

        Directory.Delete(fullOutput, recursive: true);
        return true;
    }

    private static Dictionary<string, string> FixDirectModScripts(List<ModItemData> exportedItems)
    {
        var scriptMap = new Dictionary<string, string>();
        var modContentDir = Path.Combine(Application.dataPath, "ModContent");
        if (Directory.Exists(modContentDir))
        {
            foreach (var csFile in Directory.GetFiles(modContentDir, "*.cs", SearchOption.AllDirectories))
            {
                var metaFile = csFile + ".meta";
                if (!File.Exists(metaFile)) continue;
                var m = Regex.Match(File.ReadAllText(metaFile), @"^guid: ([0-9a-f]{32})", RegexOptions.Multiline);
                if (!m.Success) continue;
                scriptMap[m.Groups[1].Value] = Path.GetFileNameWithoutExtension(csFile);
            }
        }
        if (scriptMap.Count == 0) return new Dictionary<string, string>();

        bool dirty = false;
        foreach (var sg in AssetDatabase.FindAssets("t:ModItemData", new[] { "Assets" }))
        {
            var itemData = AssetDatabase.LoadAssetAtPath<ModItemData>(AssetDatabase.GUIDToAssetPath(sg));
            if (itemData?.handPrefab == null) continue;
            if (!exportedItems.Contains(itemData)) continue;

            var prefabPath = AssetDatabase.GetAssetPath(itemData.handPrefab);
            if (string.IsNullOrEmpty(prefabPath)) continue;
            var prefabText = File.ReadAllText(Path.GetFullPath(prefabPath));

            foreach (var kv in scriptMap)
            {
                if (!prefabText.Contains(kv.Key)) continue;
                var objRefs = ExtractObjectRefsFromYaml(prefabText, kv.Key);
                var desired = kv.Value;
                itemData.scriptObjectRefFieldNames = objRefs.Keys.ToArray();
                itemData.scriptObjectRefs = objRefs.Values
                    .Select(guid => AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(AssetDatabase.GUIDToAssetPath(guid)))
                    .ToArray();
                itemData.scriptClass = desired;
                EditorUtility.SetDirty(itemData);
                dirty = true;
                break;
            }
        }

        if (dirty) AssetDatabase.SaveAssets();
        return new Dictionary<string, string>();
    }

    private static Dictionary<string, string> ExtractObjectRefsFromYaml(string yaml, string scriptGuid)
    {
        var refs = new Dictionary<string, string>();
        bool inBlock = false, collecting = false;
        foreach (var raw in yaml.Split('\n'))
        {
            var t = raw.TrimEnd();
            if (t.StartsWith("---"))       { inBlock = false; collecting = false; continue; }
            if (!inBlock && t.StartsWith("  m_Script:") && t.Contains(scriptGuid)) { inBlock = true; continue; }
            if (inBlock && t.StartsWith("  m_EditorClassIdentifier:"))              { collecting = true; continue; }
            if (!collecting) continue;
            if (t.Length <= 2 || !t.StartsWith("  ") || t.StartsWith("  -")) continue;
            var colon = t.IndexOf(':', 2);
            if (colon <= 2) continue;
            var val = t.Substring(colon + 1).Trim();
            var gm = Regex.Match(val, @"guid: ([0-9a-f]{32})");
            if (gm.Success)
                refs[t.Substring(2, colon - 2).Trim()] = gm.Groups[1].Value;
        }
        return refs;
    }

    // Scans .mat, .prefab, and .unity files for shader references to Unity's built-in resource
    // library (guid 0000000000000000f000000000000000). These shaders can't be embedded in asset
    // bundles — they must be present in the player build via GraphicsSettings.
    private static HashSet<int> CollectBuiltinShaderIds(IEnumerable<string> assetPaths)
    {
        var ids = new HashSet<int>();
        var re = new Regex(
            @"m_Shader:\s*\{fileID:\s*(\d+),\s*guid:\s*0000000000000000f000000000000000",
            RegexOptions.Compiled);

        foreach (var path in assetPaths)
        {
            if (!path.EndsWith(".mat",    StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".unity",  StringComparison.OrdinalIgnoreCase)) continue;

            var fullPath = Path.GetFullPath(path);
            if (!File.Exists(fullPath)) continue;

            try
            {
                foreach (Match m in re.Matches(File.ReadAllText(fullPath)))
                    if (int.TryParse(m.Groups[1].Value, out var id))
                        ids.Add(id);
            }
            catch { }
        }
        return ids;
    }

    // Appends any missing built-in shader entries to m_AlwaysIncludedShaders in the game's
    // GraphicsSettings.asset so they survive player build shader stripping.
    private static int PatchGameGraphicsSettings(string gameProjectPath, IEnumerable<int> shaderIds)
    {
        var settingsPath = Path.Combine(gameProjectPath, "ProjectSettings", "GraphicsSettings.asset");
        if (!File.Exists(settingsPath)) return 0;

        var text = File.ReadAllText(settingsPath);

        var existRe = new Regex(@"\{fileID:\s*(\d+),\s*guid:\s*0000000000000000f000000000000000");
        var existing = new HashSet<int>();
        foreach (Match m in existRe.Matches(text))
            if (int.TryParse(m.Groups[1].Value, out var id)) existing.Add(id);

        var toAdd = shaderIds.Where(id => !existing.Contains(id)).ToList();
        if (toAdd.Count == 0) return 0;

        const string insertMarker = "  m_PreloadedShaders:";
        var idx = text.IndexOf(insertMarker, StringComparison.Ordinal);
        if (idx < 0) return 0;

        var newLines = string.Join("\n", toAdd.Select(id =>
            $"  - {{fileID: {id}, guid: 0000000000000000f000000000000000, type: 0}}")) + "\n";
        File.WriteAllText(settingsPath, text.Insert(idx, newLines));
        return toAdd.Count;
    }

    private void CopyToTesting()
    {
        var safeName = string.Concat(_modName.Split(Path.GetInvalidFileNameChars()));
        var basePath = Path.GetFullPath(_gameProjectPath.Replace('/', Path.DirectorySeparatorChar)
                                                         .Replace('\\', Path.DirectorySeparatorChar));
        var dest     = Path.Combine(basePath, "Mods", "Testing", safeName);

        try
        {
            if (Directory.Exists(dest))
                Directory.Delete(dest, recursive: true);

            CopyDirectory(_outputPath, dest);
            SetStatus($"Copied to:\n{dest}", MessageType.Info);
        }
        catch (Exception e)
        {
            SetStatus($"Copy failed: {e.Message}", MessageType.Error);
            return;
        }

        try { EditorUtility.RevealInFinder(dest); }
        catch { /* RevealInFinder is best-effort */ }
    }

    private static void CopyDirectory(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (var file in Directory.GetFiles(src))
            File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), overwrite: true);
        foreach (var dir in Directory.GetDirectories(src))
            CopyDirectory(dir, Path.Combine(dst, Path.GetFileName(dir)));
    }

    private static List<T> FindAllAssets<T>() where T : UnityEngine.Object
    {
        var result = new List<T>();
        foreach (var guid in AssetDatabase.FindAssets($"t:{typeof(T).Name}"))
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null) result.Add(asset);
        }
        return result;
    }

    private static void DrawPlatformRow(string label, BuildTargetGroup group, BuildTarget target, string moduleName)
    {
        var supported = BuildPipeline.IsBuildTargetSupported(group, target);
        EditorGUILayout.BeginHorizontal();

        var prevColor = GUI.contentColor;
        GUI.contentColor = supported ? new Color(0.4f, 1f, 0.4f) : new Color(1f, 0.35f, 0.35f);
        EditorGUILayout.LabelField(supported ? "✔" : "✘", GUILayout.Width(18));
        GUI.contentColor = prevColor;

        EditorGUILayout.LabelField(label, GUILayout.Width(70));

        if (supported)
            EditorGUILayout.LabelField(target == EditorUserBuildSettings.activeBuildTarget ? "Installed — active target" : "Installed — switch target to build", EditorStyles.miniLabel);
        else
            EditorGUILayout.LabelField($"Not installed — will be skipped. Install \"{moduleName}\" in Unity Hub → Installs → Add Modules.", EditorStyles.miniLabel);

        EditorGUILayout.EndHorizontal();
    }

    private void SetStatus(string msg, MessageType type)
    {
        _statusMessage = msg;
        _statusType    = type;
        Repaint();
    }

    private static string LoadProjectModId()
    {
        var path = Path.Combine(Path.GetDirectoryName(Application.dataPath), "ProjectSettings", "CumroomsModKitSettings.json");
        if (File.Exists(path))
        {
            try
            {
                var settings = JsonUtility.FromJson<ProjectModSettings>(File.ReadAllText(path));
                if (settings != null && Guid.TryParseExact(settings.modId, "N", out _)) return settings.modId;
            }
            catch { }
        }
        return EditorPrefs.GetString("CRModKit_ModId", "");
    }

    private static void SaveProjectModId(string modId)
    {
        if (!Guid.TryParseExact(modId, "N", out _)) return;
        var path = Path.Combine(Path.GetDirectoryName(Application.dataPath), "ProjectSettings", "CumroomsModKitSettings.json");
        File.WriteAllText(path, JsonUtility.ToJson(new ProjectModSettings { modId = modId }, true));
    }
}
