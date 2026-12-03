using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cumrooms.Networking
{
    // Compile-time ModKit API. The main game provides the runtime implementation.
    public static class Networking
    {
        public static bool IsMultiplayer => false;
        public static bool IsHost => false;
    }

    public sealed class NetworkPlayer
    {
        public uint Id => 0;
        public string Name => "Player";
        public Vector3 Position => Vector3.zero;
        public Transform Transform => null;
        public bool IsLocal => false;
        public bool IsHost => false;
        public bool IsAlive => true;
        public bool IsSpectating => false;
    }

    public static class Players
    {
        private static readonly NetworkPlayer[] Empty = Array.Empty<NetworkPlayer>();
        public static NetworkPlayer Local => null;
        public static IReadOnlyList<NetworkPlayer> All => Empty;
        public static NetworkPlayer GetById(uint id) => null;
        public static NetworkPlayer GetClosest(Vector3 position, bool includeLocal = false) => null;
    }

    public readonly struct NetworkEvent
    {
        public uint SenderId => 0;
        public string ModId => string.Empty;
        public string ItemName => string.Empty;
        public string EventName => string.Empty;
        public string Payload => string.Empty;
        public NetworkPlayer Sender => null;
    }

    public static class NetworkEvents
    {
#pragma warning disable 0067
        public static event Action<NetworkEvent> Received;
#pragma warning restore 0067
        internal static void SendForMod(string modId, string itemName, string eventName, string payload) { }
    }

    public readonly struct NetworkSpawnHandle
    {
        public bool IsValid => false;
        public GameObject GameObject => null;
        public void SetTransform(Vector3 position, Quaternion rotation) { }
        public void Despawn() { }
    }

    public static class NetworkObjects
    {
        internal static NetworkSpawnHandle SpawnForMod(string modId, string spawnId, Vector3 position,
            Quaternion rotation, Vector3 velocity, float lifetime) => default;
    }
}
