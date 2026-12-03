using UnityEngine;
using Cumrooms.Networking;

namespace Mods
{
    // Base class for custom mod item scripts.
    // Attach a subclass of this to your hand prefab to receive equip/unequip callbacks.
    // Handle input in your own Update() — use whatever key or mouse button you want.
    //
    // Example:
    //   public class MyFlashlightBehaviour : ModItemBehaviour
    //   {
    //       [SerializeField] private Light spotlight;
    //
    //       public override void OnEquip() => spotlight.enabled = true;
    //       public override void OnUnequip() => spotlight.enabled = false;
    //
    //       private void Update()
    //       {
    //           if (Input.GetMouseButtonDown(0)) spotlight.enabled = !spotlight.enabled;
    //       }
    //   }
    public abstract class ModItemBehaviour : MonoBehaviour
    {
        internal string ModId { get; private set; }
        internal string ItemName { get; private set; }

        internal void ConfigureNetworking(string modId, string itemName)
        {
            ModId = modId;
            ItemName = itemName;
        }

        // Called when the player selects this item (prefab becomes active).
        public virtual void OnEquip() { }

        // Called when the player switches away or unequips (prefab becomes inactive).
        public virtual void OnUnequip() { }

        protected NetworkSpawnHandle SpawnNetworkObject(string spawnId, Vector3 position,
            Quaternion rotation, Vector3 velocity = default, float lifetime = -1f) =>
            NetworkObjects.SpawnForMod(ModId, spawnId, position, rotation, velocity, lifetime);

        protected void SendNetworkEvent(string eventName, string payload = "") =>
            NetworkEvents.SendForMod(ModId, ItemName, eventName, payload);
    }
}
