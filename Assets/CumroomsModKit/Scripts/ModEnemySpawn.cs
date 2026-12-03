using UnityEngine;

namespace Mods
{
    // Place one per possible enemy position in your level.
    // The game decides which character spawns here based on the player's Advanced Settings selection.
    [AddComponentMenu("Cumrooms Mod Kit/Enemy Spawn")]
    public class ModEnemySpawn : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 1f);
            Gizmos.DrawSphere(transform.position, 0.35f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.2f, 0.2f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.6f, "ENEMY SPAWN");
#endif
        }
    }
}
