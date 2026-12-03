using UnityEngine;

namespace Mods
{
    // Configures the active quest for a mod level.
    // Place one of these anywhere in your scene. The game reads it at load time
    // and sets up QuestSystem with these values.
    [AddComponentMenu("Cumrooms Mod Kit/Quest Setup")]
    public class ModQuestSetup : MonoBehaviour
    {
        [Tooltip("Short display name shown in the quest UI.")]
        public string questName = "Collect Items";

        [Tooltip("Description shown in the quest log.")]
        public string questDescription = "Collect the required items.";

        [Tooltip("How many quest items the player must collect to complete the quest.")]
        public int requiredAmount = 3;

        [Tooltip("Money reward on completion.")]
        public int reward = 500;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.25f);
            Gizmos.DrawSphere(transform.position, 0.4f);
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 1f);
            Gizmos.DrawWireSphere(transform.position, 0.4f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.8f, 0.1f, 1f);
            var label = string.IsNullOrEmpty(questName) ? "QUEST (unnamed)" : $"QUEST: {questName}  ×{requiredAmount}";
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.55f, label);
#endif
        }
    }
}
