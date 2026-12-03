using UnityEngine;
using UnityEngine.Events;

namespace Mods
{
    // No-code input component. Drop this onto your hand prefab and wire up events
    // in the Inspector — no C# required.
    // For custom logic, write a MonoBehaviour or subclass ModItemBehaviour instead.
    public class ModItemInputHelper : MonoBehaviour
    {
        [Header("Primary action (e.g. left click / E key)")]
        [Tooltip("Set to -1 to disable mouse input for this action.")]
        public int primaryMouseButton = 0;
        public KeyCode primaryKey = KeyCode.None;
        public UnityEvent onPrimaryAction;

        [Header("Secondary action (e.g. right click / R key)")]
        [Tooltip("Set to -1 to disable mouse input for this action.")]
        public int secondaryMouseButton = -1;
        public KeyCode secondaryKey = KeyCode.None;
        public UnityEvent onSecondaryAction;

        private void Update()
        {
            if (primaryMouseButton >= 0 && Input.GetMouseButtonDown(primaryMouseButton))
                onPrimaryAction?.Invoke();
            else if (primaryKey != KeyCode.None && Input.GetKeyDown(primaryKey))
                onPrimaryAction?.Invoke();

            if (secondaryMouseButton >= 0 && Input.GetMouseButtonDown(secondaryMouseButton))
                onSecondaryAction?.Invoke();
            else if (secondaryKey != KeyCode.None && Input.GetKeyDown(secondaryKey))
                onSecondaryAction?.Invoke();
        }
    }
}
