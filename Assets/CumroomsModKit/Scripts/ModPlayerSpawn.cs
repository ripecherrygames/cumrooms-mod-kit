using UnityEngine;

namespace Mods
{
    // Place one in your level scene — marks where the player spawns.
    // The player faces the direction this object's forward arrow points.
    [AddComponentMenu("Cumrooms Mod Kit/Player Spawn")]
    public class ModPlayerSpawn : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 1f, 0.2f, 1f);
            Gizmos.DrawSphere(transform.position, 0.35f);
            Gizmos.color = new Color(0.2f, 1f, 0.2f, 0.6f);
            Gizmos.DrawRay(transform.position, transform.forward * 1.2f);
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.2f, 1f, 0.2f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.6f, "PLAYER SPAWN");
#endif
        }
    }
}
