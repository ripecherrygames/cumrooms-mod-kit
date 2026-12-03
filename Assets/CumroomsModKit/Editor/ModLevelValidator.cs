using System.Collections.Generic;
using System.Linq;
using Mods;
using Cumrooms.ProceduralGeneration;
using UnityEditor;
using UnityEngine;

public class ModLevelValidator : EditorWindow
{
    private Vector2 _scroll;
    private List<ValidationResult> _results = new List<ValidationResult>();
    private bool _hasRun;

    private int _errorCount;
    private int _warningCount;

    [MenuItem("Cumrooms Mod Kit/Level Validator")]
    public static void Open() => GetWindow<ModLevelValidator>("Level Validator");

    private void OnGUI()
    {
        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Mod Level Validator", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Run this before you publish. It will tell you exactly what is broken and how to fix it.", EditorStyles.miniLabel);
        EditorGUILayout.Space(4);

        if (GUILayout.Button("Check My Level", GUILayout.Height(34)))
            RunValidation();

        if (!_hasRun) return;

        EditorGUILayout.Space(6);

        if (_errorCount > 0)
            EditorGUILayout.HelpBox(
                $"YOUR LEVEL HAS {_errorCount} BROKEN THING(S) — players will have a bad experience or the level will not work at all. Read the red messages below and fix every single one.",
                MessageType.Error);
        else if (_warningCount > 0)
            EditorGUILayout.HelpBox(
                $"No broken things! But there are {_warningCount} warning(s) — these are not disasters but you should still read them.",
                MessageType.Warning);
        else
            EditorGUILayout.HelpBox("Everything looks good! You are ready to publish.", MessageType.Info);

        EditorGUILayout.Space(4);

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (var r in _results)
            DrawResult(r);
        EditorGUILayout.EndScrollView();
    }

    private static void DrawResult(ValidationResult r)
    {
        var icon  = r.Type == ResultType.Error   ? "✘" :
                    r.Type == ResultType.Warning  ? "⚠" : "✔";
        var color = r.Type == ResultType.Error   ? new Color(1f, 0.35f, 0.35f) :
                    r.Type == ResultType.Warning  ? new Color(1f, 0.85f, 0.2f)  :
                                                    new Color(0.4f, 1f, 0.4f);

        var labelStyle = new GUIStyle(EditorStyles.label) { richText = true, wordWrap = true };
        var fixStyle   = new GUIStyle(EditorStyles.miniLabel) { richText = true, wordWrap = true, fontStyle = FontStyle.Italic };
        fixStyle.normal.textColor = new Color(0.75f, 0.75f, 0.75f);

        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

        var prevColor = GUI.contentColor;
        GUI.contentColor = color;
        EditorGUILayout.LabelField(icon, GUILayout.Width(16));
        GUI.contentColor = prevColor;

        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField($"<b>{r.Category}</b>  —  {r.Message}", labelStyle);
        if (!string.IsNullOrEmpty(r.HowToFix))
            EditorGUILayout.LabelField($"HOW TO FIX: {r.HowToFix}", fixStyle);
        if (r.Target != null && GUILayout.Button("Select Object", GUILayout.Width(100)))
            Selection.activeObject = r.Target;
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(2);
    }

    // ── Validation entry point ────────────────────────────────────────────────

    private void RunValidation()
    {
        _results.Clear();
        _hasRun = true;

        CheckPlayerSpawn();
        CheckExitSpawn();
        CheckLevelSetup();
        CheckEnemySpawns();
        CheckSpawnColliders();
        CheckHidingSpots();
        CheckCafeteriaBalls();
        CheckPuzzleComputer();
        CheckLadderPuzzle();
        CheckBarricades();
        CheckTraps();
        CheckLubeDispensers();
        CheckWhackAKar();
        CheckQuest();
        CheckTeleportPositions();
        CheckProceduralRooms();

        _errorCount   = _results.Count(r => r.Type == ResultType.Error);
        _warningCount = _results.Count(r => r.Type == ResultType.Warning);

        Repaint();
    }

    // ── Checks ───────────────────────────────────────────────────────────────

    private void CheckPlayerSpawn()
    {
        var spawns = FindAll<ModPlayerSpawn>();
        if (spawns.Length == 0)
            Error("Player Spawn", "You have no player spawn! The player will appear at the center of the world (0,0,0) which is almost certainly wrong.",
                "Add a ModPlayerSpawn component (Cumrooms Mod Kit → Player Spawn) to an empty GameObject and place it where you want the player to start.");
        else if (spawns.Length > 1)
            Warning("Player Spawn", $"You have {spawns.Length} player spawns. Only the first one the game finds will be used — the rest are ignored.",
                "Delete the extra ModPlayerSpawn markers and keep only one.", spawns[1].gameObject);
        else
            Pass("Player Spawn", "Player will spawn in the right place.");
    }

    private void CheckExitSpawn()
    {
        var exits = FindAll<ModExitSpawn>();
        if (exits.Length == 0)
            Error("Exit / Escape Hatch", "There is no exit in your level! Players are trapped forever and can never finish.",
                "Add at least one ModExitSpawn (Cumrooms Mod Kit → Exit Spawn) to mark where the escape hatch will appear.");
        else
            Pass("Exit / Escape Hatch", $"Good — {exits.Length} exit(s) found. Players can escape.");
    }

    private void CheckLevelSetup()
    {
        var setups = FindAll<ModLevelSetup>();
        if (setups.Length == 0)
        {
            Warning("Level Setup", "No Level Setup found. The level will use default reward values and have no background music.",
                "Add a ModLevelSetup component (Cumrooms Mod Kit → Level Setup) to any GameObject in the scene and fill in the reward amounts and ambient audio.");
            return;
        }

        if (setups.Length > 1)
            Warning("Level Setup", $"You have {setups.Length} Level Setup components. Only one will be used — delete the extras.",
                "Delete the extra ModLevelSetup objects from the Hierarchy.", setups[1].gameObject);

        var s = setups[0];
        if (s.minReward > s.maxReward)
            Error("Level Setup", $"Min reward (${s.minReward}) is higher than max reward (${s.maxReward}). This will crash the reward calculation.",
                "Open the ModLevelSetup component and make Min Reward smaller than or equal to Max Reward.", s.gameObject);
        else
            Pass("Level Setup", $"Reward range ${s.minReward}–${s.maxReward} looks correct.");
    }

    private void CheckEnemySpawns()
    {
        var spawns = FindAll<ModEnemySpawn>();
        if (spawns.Length == 0)
        {
            Warning("Enemies", "No enemies in this level. Players will have nothing to run from.",
                "Add ModEnemySpawn markers (Cumrooms Mod Kit → Enemy Spawn) to place enemies. This is optional but most levels need at least one.");
            return;
        }

        Pass("Enemies", $"{spawns.Length} enemy spawn(s) set up correctly.");
    }

    private void CheckSpawnColliders()
    {
        var colliders = FindAll<ModSpawnCollider>();
        if (colliders.Length == 0) return;

        var broken = 0;
        foreach (var sc in colliders)
        {
            if (sc.linkedEnemy == null)
            {
                Error("Spawn Triggers", $"Trigger '{sc.name}' has no enemy linked to it. The trigger will do absolutely nothing when the player walks into it.",
                    "Click 'Select Object', then drag a ModEnemySpawn marker from your scene into the Linked Enemy slot in the Inspector.", sc.gameObject);
                broken++;
            }
        }

        if (broken == 0)
            Pass("Spawn Triggers", $"{colliders.Length} spawn trigger(s) are all linked to enemies.");
    }

    private void CheckHidingSpots()
    {
        var spots = FindAll<ModHidingSpot>();
        if (spots.Length == 0)
        {
            Warning("Hiding Spots", "No hiding spots in this level. Players cannot hide from enemies at all.",
                "Add a ModHidingSpot component (Cumrooms Mod Kit → Hiding Spot) to your lockers or cabinets. Then add an empty child GameObject inside it and position it where the player's camera should sit while hiding.");
            return;
        }

        var broken = 0;
        foreach (var spot in spots)
        {
            if (spot.transform.childCount == 0)
            {
                Error("Hiding Spots", $"Hiding spot '{spot.name}' has no child object. Without a child the game does not know where to put the camera when the player hides inside it.",
                    "Click 'Select Object', right-click it in the Hierarchy and choose 'Create Empty'. Place that child object inside the locker/cabinet where the player's head would be.", spot.gameObject);
                broken++;
            }
        }

        if (broken == 0)
            Pass("Hiding Spots", $"{spots.Length} hiding spot(s) all have a camera position child.");
    }

    private void CheckCafeteriaBalls()
    {
        var ballsMarkers = FindAll<ModCafeteriaBalls>();
        if (ballsMarkers.Length == 0) return;

        if (ballsMarkers.Length > 1)
            Warning("Balls Puzzle", $"You have {ballsMarkers.Length} Cafeteria Balls markers. Only the first one is used — delete the extras.",
                "Delete the duplicate ModCafeteriaBalls objects from the Hierarchy.", ballsMarkers[1].gameObject);

        var b     = ballsMarkers[0];
        var count = b.transform.childCount;

        if (count < 5)
            Error("Balls Puzzle", $"Your Cafeteria Balls only has {count} ball(s) as children. The game needs at least 5 or it will skip the puzzle entirely.",
                "Click 'Select Object', then add more ball GameObjects as children of it until you have at least 5.", b.gameObject);
        else
            Pass("Balls Puzzle", $"{count} balls found — enough to run the puzzle.");
    }

    private void CheckPuzzleComputer()
    {
        var ballsOk = FindAll<ModCafeteriaBalls>().Any(b => b.transform.childCount >= 5);
        var slots   = FindAll<ModPuzzleComputerSlot>();

        if (ballsOk && slots.Length == 0)
            Error("Puzzle Computer", "You have balls set up for the puzzle but nowhere for the computer terminal to appear. The puzzle will be skipped.",
                "Add at least one ModPuzzleComputerSlot (Cumrooms Mod Kit → Puzzle Computer Slot) to mark where the terminal can spawn.");
        else if (!ballsOk && slots.Length > 0)
            Warning("Puzzle Computer", "You have computer slot(s) but no working Balls Puzzle. The computer will just be a useless prop.",
                "Either add a ModCafeteriaBalls marker with 5+ ball children, or remove the ModPuzzleComputerSlot markers if you do not want this puzzle.");
        else if (slots.Length > 0)
            Pass("Puzzle Computer", $"{slots.Length} computer slot(s) found. Puzzle will work.");
    }

    private void CheckLadderPuzzle()
    {
        var noteSlots   = FindAll<ModNoteSlot>();
        var lockerSlots = FindAll<ModLockerSlot>();
        var configs     = FindAll<ModLadderPuzzle>();

        if (noteSlots.Length == 0 && lockerSlots.Length == 0 && configs.Length == 0)
            return;

        if (noteSlots.Length > 0 && noteSlots.Length < 3)
            Error("Ladder / Locker Puzzle", $"You have {noteSlots.Length} note slot(s) but the puzzle needs at least 3. It will be skipped completely.",
                "Add more ModNoteSlot markers (Cumrooms Mod Kit → Note Slot) until you have at least 3.", noteSlots[0].gameObject);
        else if (noteSlots.Length >= 3)
            Pass("Ladder / Locker Puzzle", $"{noteSlots.Length} note slots found — enough for the puzzle.");

        if (noteSlots.Length >= 3 && lockerSlots.Length == 0)
            Error("Ladder / Locker Puzzle", "You have note slots but no locker slot. The puzzle needs at least 1 locker slot or it will be skipped.",
                "Add a ModLockerSlot (Cumrooms Mod Kit → Locker Slot) to mark where the combination locker can spawn.");
        else if (lockerSlots.Length > 0)
            Pass("Ladder / Locker Puzzle", $"{lockerSlots.Length} locker slot(s) found.");

        if (configs.Length > 1)
            Warning("Ladder / Locker Puzzle", $"You have {configs.Length} ModLadderPuzzle config objects. Only one is used — delete the extras.",
                "Delete the duplicate ModLadderPuzzle components from the Hierarchy.", configs[1].gameObject);
    }

    private void CheckBarricades()
    {
        var count = FindAll<ModBarricade>().Length;
        if (count > 0)
            Pass("Barricades", $"{count} barricade(s) placed. The game spawns them and controls how many are active based on difficulty.");
        else
            Error("Barricades", "No barricades in this level.",
                "Add ModBarricade markers (Cumrooms Mod Kit → Barricade) where you want barricades to appear. The difficulty system will automatically control how many are enabled.");
    }

    private void CheckTraps()
    {
        var tripwires = FindAll<ModTripwire>().Length;
        if (tripwires > 0)
            Pass("Tripwires", $"{tripwires} tripwire(s) placed. The game spawns them and enables the right amount based on difficulty.");
        else
            Error("Tripwires", "No tripwires in this level.",
                "Add ModTripwire markers (Cumrooms Mod Kit → Tripwire) where you want tripwires to appear.");

        var bearTraps = FindAll<ModBeartrap>().Length;
        if (bearTraps > 0)
            Pass("Bear Traps", $"{bearTraps} bear trap(s) placed. The game spawns them and enables the right amount based on difficulty.");
        else
            Error("Bear Traps", "No bear traps in this level.",
                "Add ModBeartrap markers (Cumrooms Mod Kit → Bear Trap) where you want bear traps to appear.");
    }

    private void CheckLubeDispensers()
    {
        var count = FindAll<ModLubeDispenser>().Length;
        if (count > 0)
            Pass("Lube Dispensers", $"{count} lube dispenser(s) placed.");
        else
            Error("Lube Dispensers", "No lube dispensers in this level.",
                "Add ModLubeDispenser markers (Cumrooms Mod Kit → Lube Dispenser) where you want lube dispensers to appear.");
    }

    private void CheckWhackAKar()
    {
        var count = FindAll<ModWhackAKar>().Length;
        if (count > 0)
            Pass("Whack-A-Kar Machines", $"{count} Whack-A-Kar machine(s) placed.");
        else
            Error("Whack-A-Kar Machines", "No Whack-A-Kar machines in this level.",
                "Add ModWhackAKar markers (Cumrooms Mod Kit → Whack-A-Kar Machine) where you want arcade machines to appear.");
    }

    private void CheckQuest()
    {
        var setups = FindAll<ModQuestSetup>();
        if (setups.Length == 0) return;

        if (setups.Length > 1)
            Warning("Quest", $"You have {setups.Length} Quest Setup components. Only one quest can run at a time — delete the extras.",
                "Delete the extra ModQuestSetup objects from the Hierarchy.", setups[1].gameObject);

        var setup = setups[0];

        if (string.IsNullOrWhiteSpace(setup.questName))
            Warning("Quest", "Your quest has no name. Players will see a blank title in the quest UI.",
                "Click 'Select Object' and type a quest name in the Quest Name field.", setup.gameObject);

        if (setup.requiredAmount <= 0)
            Error("Quest", $"Required amount is {setup.requiredAmount}. It must be at least 1 — a quest that requires 0 things to collect is broken.",
                "Click 'Select Object' and set Required Amount to 1 or higher.", setup.gameObject);

        var interactables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .Count(mb => mb.GetType().Name == "QuestInteractable");

        if (interactables == 0)
            Error("Quest", "You have a Quest Setup but there are zero collectible items in the scene. Players can never complete the quest.",
                "Place QuestInteractable prefabs in your scene. These are the items the player picks up to progress the quest.");
        else if (interactables < setup.requiredAmount)
            Warning("Quest", $"Required amount is {setup.requiredAmount} but only {interactables} collectible item(s) are in the scene. Players will never be able to finish the quest.",
                $"Either add {setup.requiredAmount - interactables} more QuestInteractable object(s), or lower Required Amount to {interactables} or less.", setup.gameObject);
        else
            Pass("Quest", $"Quest looks good — {interactables} collectible(s) in scene, requires {setup.requiredAmount}.");
    }

    private void CheckTeleportPositions()
    {
        var teleports = FindAll<ModTeleportPosition>();
        if (teleports.Length == 0) return;
        Pass("Escape Pills Teleports", $"{teleports.Length} teleport destination(s) set up for Escape Pills.");
    }

    private void CheckProceduralRooms()
    {
        var guids = AssetDatabase.FindAssets("t:ModLevelData");
        var rooms = guids.Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<ModLevelData>)
            .Where(level => level != null && level.proceduralRooms != null)
            .SelectMany(level => level.proceduralRooms)
            .Where(room => room != null)
            .Distinct()
            .ToArray();
        if (rooms.Length == 0) return;

        var broken = 0;
        foreach (var room in rooms)
        {
            var sockets = room.GetSockets();
            if (room.localBounds.size.x <= 0.1f || room.localBounds.size.y <= 0.1f || room.localBounds.size.z <= 0.1f)
            {
                Error("Procedural Rooms", $"Room '{room.name}' has invalid Local Bounds.",
                    "Set Local Bounds to tightly cover the room geometry.", room.gameObject);
                broken++;
            }
            if (sockets.Length == 0)
            {
                Error("Procedural Rooms", $"Room '{room.name}' has no connection sockets.",
                    "Add one or more child GameObjects with RoomSocket components at doorway centers.", room.gameObject);
                broken++;
            }
            foreach (var socket in sockets)
            {
                if (socket.ConnectionWidth > 0.05f && socket.previewHeight > 0.1f) continue;
                Error("Procedural Rooms", $"Room '{room.name}' has an invalid socket opening.",
                    "Give every RoomSocket a positive Preview Width and Preview Height.", socket.gameObject);
                broken++;
            }
        }
        if (broken == 0)
            Pass("Procedural Rooms", $"{rooms.Length} procedural room prefab(s) have valid bounds and sockets.");
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static T[] FindAll<T>() where T : Component =>
        FindObjectsByType<T>(FindObjectsSortMode.None);

    private void Pass(string category, string message) =>
        _results.Add(new ValidationResult(ResultType.Pass, category, message, null, null));

    private void Warning(string category, string message, string howToFix, GameObject target = null) =>
        _results.Add(new ValidationResult(ResultType.Warning, category, message, howToFix, target));

    private void Error(string category, string message, string howToFix, GameObject target = null) =>
        _results.Add(new ValidationResult(ResultType.Error, category, message, howToFix, target));

    // ── Data ──────────────────────────────────────────────────────────────────

    private enum ResultType { Pass, Warning, Error }

    private class ValidationResult
    {
        public readonly ResultType  Type;
        public readonly string      Category;
        public readonly string      Message;
        public readonly string      HowToFix;
        public readonly GameObject  Target;

        public ValidationResult(ResultType type, string category, string message, string howToFix, GameObject target)
        {
            Type = type; Category = category; Message = message; HowToFix = howToFix; Target = target;
        }
    }
}
