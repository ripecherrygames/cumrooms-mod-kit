using UnityEngine;

namespace Mods
{
    [System.Serializable]
    public sealed class ModNetworkSpawnable
    {
        [Tooltip("Unique ID used by SpawnNetworkObject in your item script.")]
        public string spawnId;
        [Tooltip("Prefab created for every player. Put Rigidbody on the prefab root for synchronized physics.")]
        public GameObject prefab;
        public bool synchronizePhysics = true;
        [Min(0f), Tooltip("0 keeps the object until the script despawns it. Maximum is 300 seconds.")]
        public float defaultLifetime = 10f;
    }

    // Enum order must match Item.UnlockableType in the main game exactly.
    // Do NOT reorder these values.
    [CreateAssetMenu(fileName = "ModItem", menuName = "Cumrooms Mod Kit/Item", order = 1)]
    public class ModItemData : ScriptableObject
    {
        public enum ModUnlockableType { No, Yes, Permanent, Skin, Challenge }

        [Header("Shop / Inventory")]
        public string itemName;
        public string itemDescription;
        public Sprite itemImage;
        public Sprite itemImageInactive;
        public int itemPrice;
        public bool fetishItem;
        public bool takesInventorySpace = true;
        public ModUnlockableType unlockableType;

        [Header("In-hand 3D (UnlockableType.No only)")]
        [Tooltip("Prefab spawned in the player's hand when this item is equipped. " +
                 "Set the prefab root's position and rotation in the editor — that transform is used as-is.")]
        public GameObject handPrefab;

        [Header("Multiplayer Spawnables (optional)")]
        [Tooltip("Prefabs this item may create through SpawnNetworkObject. IDs must be unique inside the mod.")]
        public ModNetworkSpawnable[] networkSpawnables;

        [Header("Custom Script (optional)")]
        [Tooltip("Class name of your ModItemScript subclass inside ModContent/. E.g. 'MyItemBehaviour'")]
        public string scriptClass;

        [HideInInspector] public string[] scriptObjectRefFieldNames;
        [HideInInspector] public UnityEngine.Object[] scriptObjectRefs;
    }
}
