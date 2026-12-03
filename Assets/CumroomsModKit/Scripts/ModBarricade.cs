using UnityEngine;

namespace Mods
{
    // Place this on any GameObject to mark where a barricade will appear.
    // The game spawns the real barricade prefab here at level load.
    // The difficulty system automatically decides how many barricades to enable —
    // you do not need to worry about that.
    [AddComponentMenu("Cumrooms Mod Kit/Barricade")]
    public class ModBarricade : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            // Size scaled to match Barricade prefab at xyz-scale = 1 (Y rotated 90°).
            var size   = new Vector3(4.8f, 4.0f, 0.8f);
            var center = transform.position + Vector3.up * 2.0f;

            Gizmos.color = new Color(0.85f, 0.55f, 0.1f, 0.2f);
            Gizmos.matrix = Matrix4x4.TRS(center, transform.rotation * Quaternion.Euler(0, 90, 0), Vector3.one);
            Gizmos.DrawCube(Vector3.zero, size);
            Gizmos.color = new Color(0.85f, 0.55f, 0.1f, 1f);
            Gizmos.DrawWireCube(Vector3.zero, size);
            Gizmos.matrix = Matrix4x4.identity;

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.85f, 0.55f, 0.1f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 4.5f, "BARRICADE");
#endif
        }
    }
}
