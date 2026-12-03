using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mods
{
    /// <summary>
    /// Static access to Cumrooms game systems from any mod MonoBehaviour.
    /// Add "using Mods;" to your script and call these directly.
    /// These are stubs — the real implementation runs inside the game at runtime.
    /// </summary>
    public static class CumroomsAPI
    {
        // ── Audio ─────────────────────────────────────────────────────────────

        /// <summary>Play a 2D sound through the game's audio system.</summary>
        public static void PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f) { }

        /// <summary>Play a 3D spatial sound at a world position.</summary>
        public static void PlaySoundAt(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f) { }

        // ── Dialogue ──────────────────────────────────────────────────────────

        /// <summary>Show a single message in the player's dialogue UI.</summary>
        public static void ShowMessage(string message, float duration = 3f) { }

        /// <summary>Show a sequence of messages with individual durations.</summary>
        public static void ShowMessages(string[] messages, float[] durations) { }

        /// <summary>Returns true if a dialogue message is currently on screen.</summary>
        public static bool IsDialogueActive => false;

        // ── Notifications ─────────────────────────────────────────────────────

        /// <summary>Show a notification popup.</summary>
        public static void ShowNotification(string header, string message, float duration = 4f) { }

        /// <summary>Show a notification popup with a custom icon sprite.</summary>
        public static void ShowNotification(Sprite icon, string header, string message, float duration = 4f) { }

        // ── Economy ───────────────────────────────────────────────────────────

        /// <summary>Returns the player's current money balance.</summary>
        public static int GetMoney() => 0;

        /// <summary>Give or take money. Use negative values to subtract.</summary>
        public static void AddMoney(int amount) { }

        /// <summary>Returns the player's current CumToken balance.</summary>
        public static int GetCumTokens() => 0;

        /// <summary>Give or take CumTokens. Use negative values to subtract.</summary>
        public static void AddCumTokens(int amount) { }

        // ── Achievements ──────────────────────────────────────────────────────

        /// <summary>Unlock a Steam achievement by name.</summary>
        public static void UnlockAchievement(string achievementName) { }

        // ── Horny Level ───────────────────────────────────────────────────────

        /// <summary>Returns the current horny level (0 = none, higher = more alert NPCs).</summary>
        public static int GetHornyLevel() => 0;

        /// <summary>Increase the horny level by 1. Raises NPC aggression.</summary>
        public static void IncreaseHornyLevel() { }

        /// <summary>Reset the horny level to its baseline.</summary>
        public static void ResetHornyLevel() { }

        // ── AI / NPCs ─────────────────────────────────────────────────────────

        /// <summary>Returns all active NPC GameObjects in the current scene.</summary>
        public static List<GameObject> GetNPCs() => new List<GameObject>();

        /// <summary>Returns true if any NPC currently has line-of-sight on the player.</summary>
        public static bool IsPlayerSpotted() => false;

        /// <summary>Returns true if the given NPC is stunned.</summary>
        public static bool IsNPCStunned(GameObject npc) => false;

        /// <summary>Send an NPC to a world position.</summary>
        public static void SetNPCDestination(GameObject npc, Vector3 position) { }

        /// <summary>Override an NPC's movement speed. 1.5 = slow, 3 = normal, 5 = fast.</summary>
        public static void SetNPCSpeed(GameObject npc, float speed) { }

        /// <summary>Trigger the horny spray visual effect on an NPC.</summary>
        public static void SprayNPC(GameObject npc) { }

        /// <summary>Returns the NPC closest to the player. Null if no enemies exist.</summary>
        public static GameObject GetClosestEnemyToPlayer() => null;

        /// <summary>Returns the NPC closest to a world position. Null if no enemies exist.</summary>
        public static GameObject GetClosestEnemy(Vector3 position) => null;

        /// <summary>Highlight an NPC with a colour. Call StopHighlightEnemy to remove it.</summary>
        public static void HighlightEnemy(GameObject npc, Color color) { }

        /// <summary>Highlight an NPC with a colour for a set duration, then remove it automatically.</summary>
        public static void HighlightEnemy(GameObject npc, Color color, float duration) { }

        /// <summary>Remove a highlight applied by HighlightEnemy.</summary>
        public static void StopHighlightEnemy(GameObject npc) { }

        // ── Camera ────────────────────────────────────────────────────────────

        /// <summary>Shake the player's camera.</summary>
        public static void ShakeCamera(float duration = 0.3f, float intensity = 0.7f) { }

        // ── Player ────────────────────────────────────────────────────────────

        /// <summary>Returns true if the player currently has an item with this name equipped.</summary>
        public static bool IsItemEquipped(string itemName) => false;

        /// <summary>Consume one use of the currently held item.</summary>
        public static void UseCurrentItem() { }

        /// <summary>Unequip whatever the player is currently holding.</summary>
        public static void UnequipCurrentItem() { }

        /// <summary>Add bonus money awarded at level end (stacks with normal payout).</summary>
        public static void AddEndLevelBonus(int amount) { }

        /// <summary>Lock or unlock player interaction (clicking on world objects).</summary>
        public static void SetInteractionEnabled(bool enabled) { }

        // ── Quests ────────────────────────────────────────────────────────────

        /// <summary>Advance the current quest's progress counter.</summary>
        public static void ProgressQuest(int amount = 1) { }

        /// <summary>Returns true if a quest is currently active.</summary>
        public static bool IsQuestActive() => false;

        // ── Scene ─────────────────────────────────────────────────────────────

        /// <summary>Returns the name of the currently loaded scene.</summary>
        public static string GetCurrentScene() => SceneManager.GetActiveScene().name;

        /// <summary>Returns true if the game is currently paused.</summary>
        public static bool IsPaused() => false;
    }

    // Minimal coroutine host — works in both Mod Kit and game.
    internal class CoroutineRunner : MonoBehaviour
    {
        private static CoroutineRunner _instance;

        internal static void Run(IEnumerator routine)
        {
            if (_instance == null)
            {
                var go = new GameObject("[CumroomsAPI CoroutineRunner]");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<CoroutineRunner>();
            }
            _instance.StartCoroutine(routine);
        }
    }
}
