using UnityEngine;

namespace Mods
{
    // Place one or more of these in your scene as possible locations for the puzzle computer terminal.
    // The game randomly picks one and instantiates the computer prefab there.
    [AddComponentMenu("Cumrooms Mod Kit/Puzzle Computer Slot")]
    public class ModPuzzleComputerSlot : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0f, 1f, 0.5f, 1f);
            Gizmos.DrawWireCube(transform.position, new Vector3(0.6f, 1.4f, 0.4f));
            Gizmos.color = new Color(0f, 1f, 0.5f, 0.15f);
            Gizmos.DrawCube(transform.position, new Vector3(0.6f, 1.4f, 0.4f));
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0f, 1f, 0.5f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.9f, "COMPUTER SLOT");
#endif
        }
    }
}
