using UnityEngine;

namespace Mods
{
    // Place one or more of these box triggers in your level scene.
    // Add child GameObjects as possible enemy spawn positions.
    // Assign linkedEnemy to control which enemy from a ModEnemySpawn marker gets activated.
    [AddComponentMenu("Cumrooms Mod Kit/Spawn Collider")]
    [RequireComponent(typeof(BoxCollider))]
    public class ModSpawnCollider : MonoBehaviour
    {
        [Tooltip("Which ModEnemySpawn marker to link. That enemy starts inactive and spawns here when player enters.")]
        public ModEnemySpawn linkedEnemy;

        // Set by ModLevelLoader at bootstrap — do not assign in editor.
        [HideInInspector] public GameObject runtimeEnemy;

        private bool _triggered;

        private void Awake()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_triggered || runtimeEnemy == null) return;
            if (!other.CompareTag("Player")) return;
            _triggered = true;

            if (transform.childCount > 0)
            {
                var pos = transform.GetChild(Random.Range(0, transform.childCount));
                runtimeEnemy.transform.position = pos.position;
                runtimeEnemy.transform.rotation = pos.rotation;
            }
            runtimeEnemy.SetActive(true);
        }

        private void OnDrawGizmos()
        {
            var col = GetComponent<BoxCollider>();
            Gizmos.color = new Color(1f, 0.6f, 0f, 0.25f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(col != null ? col.center : Vector3.zero,
                            col != null ? col.size   : Vector3.one);
            Gizmos.color = new Color(1f, 0.6f, 0f, 1f);
            Gizmos.DrawWireCube(col != null ? col.center : Vector3.zero,
                                col != null ? col.size   : Vector3.one);
            Gizmos.matrix = Matrix4x4.identity;

            Gizmos.color = new Color(1f, 0.4f, 0f, 1f);
            for (var i = 0; i < transform.childCount; i++)
                Gizmos.DrawSphere(transform.GetChild(i).position, 0.2f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.6f, 0f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.6f,
                $"SPAWN TRIGGER  enemy:{(linkedEnemy != null ? linkedEnemy.name : "none")}");
#endif
        }
    }
}
