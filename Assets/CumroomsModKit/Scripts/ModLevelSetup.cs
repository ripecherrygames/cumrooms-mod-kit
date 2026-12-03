using UnityEngine;

namespace Mods
{
    // Drop this on any GameObject in your mod scene.
    // Spawn points are placed as separate components: ModPlayerSpawn, ModEnemySpawn, ModExitSpawn.
    [AddComponentMenu("Cumrooms Mod Kit/Level Setup")]
    public class ModLevelSetup : MonoBehaviour
    {
        [Header("Rewards")]
        [Tooltip("Minimum dollar payout when the player escapes.")]
        public int minReward = 50;
        [Tooltip("Maximum dollar payout when the player escapes.")]
        public int maxReward = 100;

        [Header("Ambient Audio")]
        [Tooltip("Optional background music / ambient loop for this level.")]
        public AudioClip ambientAudio;
        [Range(0f, 1f)] public float ambientVolume = 0.4f;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            UnityEditor.Handles.color = Color.white;
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.3f,
                $"Level Setup  reward:${minReward}-${maxReward}");
        }
#endif
    }
}
