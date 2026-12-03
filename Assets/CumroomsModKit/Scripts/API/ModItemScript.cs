using UnityEngine;
using Cumrooms.Networking;

namespace Mods
{
    // Plain C# base class for mod item behaviour — no MonoBehaviour needed.
    // Subclass this in your mod's ModContent folder.
    //
    // Example:
    //   public class MyItemBehaviour : ModItemScript
    //   {
    //       public override void OnEquip()   => Debug.Log("equipped");
    //       public override void OnUpdate()
    //       {
    //           if (Input.GetMouseButtonDown(0)) Debug.Log("used!");
    //       }
    //   }
    //
    // Then set ModItemData.scriptClass = "MyItemBehaviour"
    public abstract class ModItemScript
    {
        // The instantiated hand prefab — control lights, animators, audio sources on it.
        public GameObject HandObject { get; internal set; }
        internal string ModId { get; set; }
        internal string ItemName { get; set; }

        public virtual void OnEquip() { }
        public virtual void OnUnequip() { }

        // Called every frame while held — put input logic here.
        public virtual void OnUpdate() { }

        // ── Audio ────────────────────────────────────────────────────────────
        protected ModItemReferences GetReferences()
            => HandObject != null ? HandObject.GetComponent<ModItemReferences>() : null;

        // Stubs — real implementations live in the main game's Assembly-CSharp.
        // These compile in the Mod Kit but the game's version runs at runtime.

        // Play a sound through the game's audio system (2D, no position).
        protected void PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f) { }

        // Play a spatial sound at the item's current world position.
        protected void PlaySoundAt(AudioClip clip, float volume = 1f, float pitch = 1f) { }

        protected NetworkSpawnHandle SpawnNetworkObject(string spawnId, Vector3 position,
            Quaternion rotation, Vector3 velocity = default, float lifetime = -1f) =>
            NetworkObjects.SpawnForMod(ModId, spawnId, position, rotation, velocity, lifetime);

        protected void SendNetworkEvent(string eventName, string payload = "") =>
            NetworkEvents.SendForMod(ModId, ItemName, eventName, payload);
    }
}
