using UnityEngine;

namespace Mods
{
    // Marks a possible position for the combination locker.
    // Add several of these and reference them in a ModLadderPuzzle marker.
    // The game picks one at random and places the locker there.
    [AddComponentMenu("Cumrooms Mod Kit/Locker Slot")]
    public class ModLockerSlot : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.65f, 0.4f, 0.1f, 1f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.9f, new Vector3(0.7f, 1.8f, 0.4f));
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.65f, 0.4f, 0.1f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 1.9f, "LOCKER SLOT");
#endif
        }
    }
}
