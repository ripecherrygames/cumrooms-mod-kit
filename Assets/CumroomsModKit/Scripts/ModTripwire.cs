using UnityEngine;

namespace Mods
{
    // Place this to mark where a tripwire will appear.
    // The game spawns the real tripwire prefab here. The difficulty system controls
    // how many tripwires are active — you do not need to worry about that.
    [AddComponentMenu("Cumrooms Mod Kit/Tripwire")]
    public class ModTripwire : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            // Wire runs along forward (Z) — Y rotated 90° relative to old X layout.
            // Span of 1.53 each side matches Tripwire prefab at z-scale = 1.
            var front = transform.position + transform.forward *  1.53f;
            var back  = transform.position - transform.forward *  1.53f;
            var frontWire = front + Vector3.up * 0.18f;
            var backWire  = back  + Vector3.up * 0.18f;

            Gizmos.color = new Color(1f, 0.15f, 0.15f, 1f);
            // Posts
            Gizmos.DrawLine(front, front + Vector3.up * 0.35f);
            Gizmos.DrawLine(back,  back  + Vector3.up * 0.35f);
            // Wire
            Gizmos.DrawLine(frontWire, backWire);
            Gizmos.DrawSphere(frontWire, 0.04f);
            Gizmos.DrawSphere(backWire,  0.04f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.15f, 0.15f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, "TRIPWIRE");
#endif
        }
    }
}
