using UnityEngine;

namespace Mods
{
    // Marks a possible position where a puzzle note can appear.
    // Add several of these to your scene and reference them in a ModLadderPuzzle marker.
    // The game randomly picks 3 and places note objects at those positions.
    [AddComponentMenu("Cumrooms Mod Kit/Note Slot")]
    public class ModNoteSlot : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 1f, 0.2f, 1f);
            Gizmos.DrawWireCube(transform.position, new Vector3(0.22f, 0.02f, 0.3f));
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 1f, 0.2f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.1f, "NOTE SLOT");
#endif
        }
    }
}
