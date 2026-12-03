using UnityEngine;

namespace Mods
{
    // Place this to mark where a lube dispenser (water cooler) will appear.
    // The game spawns the real lube dispenser prefab here automatically.
    [AddComponentMenu("Cumrooms Mod Kit/Lube Dispenser")]
    public class ModLubeDispenser : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            // Base unit + bottle on top — roughly water-cooler shaped
            var baseCenter   = transform.position + Vector3.up * 0.6f;
            var bottleCenter = transform.position + Vector3.up * 1.35f;

            Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.2f);
            Gizmos.matrix = Matrix4x4.TRS(baseCenter, transform.rotation, Vector3.one);
            Gizmos.DrawCube(Vector3.zero, new Vector3(0.35f, 1.2f, 0.35f));
            Gizmos.color = new Color(0.4f, 0.8f, 1f, 1f);
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(0.35f, 1.2f, 0.35f));
            Gizmos.matrix = Matrix4x4.identity;

            // Bottle
            Gizmos.DrawWireSphere(bottleCenter, 0.13f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.4f, 0.8f, 1f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 1.65f, "LUBE DISPENSER");
#endif
        }
    }
}
