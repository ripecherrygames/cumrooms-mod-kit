using System.Collections.Generic;
using UnityEngine;

namespace Mods
{
    // Drop one of these in your scene to set up the locker combination puzzle.
    // Reference your ModNoteSlot and ModLockerSlot markers.
    // Needs at least 3 note slots and 1 locker slot.
    [AddComponentMenu("Cumrooms Mod Kit/Ladder Puzzle")]
    public class ModLadderPuzzle : MonoBehaviour
    {
        [Tooltip("Template strings printed on the clue notes. {0} = ordinal word (first/second/third), {1} = digit.")]
        public List<string> possibleNotes = new List<string>
        {
            "The <b>{0}</b> night has been hard, but only {1} erections."
        };

        [Tooltip("All possible positions where clue notes can appear. At least 3 required.")]
        public List<ModNoteSlot> noteSlots;

        [Tooltip("All possible positions where the combination locker can appear. At least 1 required.")]
        public List<ModLockerSlot> lockerSlots;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.8f, 0.45f, 0f, 1f);
            Gizmos.DrawWireSphere(transform.position, 0.45f);
#if UNITY_EDITOR
            var ns = noteSlots != null ? noteSlots.Count : 0;
            var ls = lockerSlots != null ? lockerSlots.Count : 0;
            UnityEditor.Handles.color = new Color(0.8f, 0.45f, 0f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.7f,
                $"LADDER PUZZLE  {ns} note slots / {ls} locker slots");
#endif
        }
    }
}
