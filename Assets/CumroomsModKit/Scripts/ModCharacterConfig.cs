using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mods
{
    [AddComponentMenu("Cumrooms Mod Kit/Character Config")]
    public class ModCharacterConfig : MonoBehaviour
    {
        // ── Navigation ───────────────────────────────────────────────────────────────
        [Header("Navigation (NavMesh Agent)")]
        [Tooltip("Movement speed in units/s.")]
        public float moveSpeed = 3.5f;
        [Tooltip("How fast the agent turns.")]
        public float navAngularSpeed = 120f;
        [Tooltip("How fast the agent accelerates.")]
        public float navAcceleration = 8f;
        [Tooltip("Distance from destination before the agent stops.")]
        public float navStoppingDistance = 0.5f;
        [Tooltip("Radius of the NavMesh agent cylinder.")]
        public float navAgentRadius = 0.4f;
        [Tooltip("Height of the NavMesh agent cylinder.")]
        public float navAgentHeight = 2f;
        [Tooltip("Vertical offset of the agent cylinder from the GameObject pivot. Set to half the character height if your pivot is at the feet.")]
        public float navBaseOffset = 0f;

        // ── Field of View ────────────────────────────────────────────────────────────
        [Header("Field of View")]
        [Tooltip("How far the enemy can see.")]
        public float fovRadius = 10f;
        [Tooltip("Cone angle in degrees (total, not half).")]
        public float fovAngle = 90f;

        // ── AI Behaviour ─────────────────────────────────────────────────────────────
        [Header("AI Behaviour")]
        public bool canHearFootsteps = false;
        public bool canTeleport = false;
        [Range(0f, 1f)] public float teleportChance = 0.3f;
        public float teleportWaitTime = 2f;
        public bool turnsOffLightInPresence = false;
        public float lightDetectionRadius = 10f;
        [Tooltip("Enemy ignores the player completely.")]
        public bool dumb = false;
        [Tooltip("Footstep sound interval.")]
        public float stepInterval = 5f;
        // ── Required Transforms ───────────────────────────────────────────────────────
        [Header("Required Transforms — assign on prefab")]
        [Tooltip("Empty child transform at eye level, facing forward — used for the contact raycast.")]
        public Transform detectionPoint;
        [Tooltip("Camera that plays during the death sequence.")]
        public Transform deathCamera;
        [Tooltip("Head bone — used for look-at logic.")]
        public Transform head;

        // ── Audio ────────────────────────────────────────────────────────────────────
        [Header("Audio — Footsteps")]
        public AudioClip[] footstepSounds;

        [Header("Audio — Player Spotted")]
        public AudioClip[] foundSounds;
        [Tooltip("AudioSource used for 'spotted' sound effects (separate from footsteps).")]
        public AudioSource foundSoundSource;

        [Header("Audio — Teleport Effect (optional)")]
        public GameObject smokeEffectPrefab;

        // ── Skin (optional) ──────────────────────────────────────────────────────────
        [Header("Skin System (optional)")]
        [Tooltip("Body part roots — used for the body customisation sliders.")]
        public Transform boobRoot, buttRoot, bellyRoot, peenRoot;
        public SkinnedMeshRenderer bra, panties;
        public List<SkinClass> skinClasses = new List<SkinClass>();

        // ── Censor Mode (optional) ────────────────────────────────────────────────────
        [Header("Censor Mode (optional)")]
        [Tooltip("Objects enabled when Censor Mode is on.")]
        public List<GameObject> censorObjects = new List<GameObject>();

        // ── Nested types mirroring SkinInit ──────────────────────────────────────────
        [Serializable]
        public class SkinClass
        {
            public string SkinName;
            public Sprite SkinIcon;
            public string SkinDesc;
            public List<GameObject> ThingsToDisable = new List<GameObject>();
            public List<GameObject> ThingsToEnable  = new List<GameObject>();
            public List<BlendShape>       BlendShapes      = new List<BlendShape>();
            public List<MaterialExchange> MaterialExchanges = new List<MaterialExchange>();
            public SkinnedMeshRenderer BlendShapeObject;
            public Material BraMaterial, PantiesMaterial;
        }

        [Serializable]
        public class MaterialExchange
        {
            public Renderer renderer;
            public int materialIndex;
            public Material material;
        }

        [Serializable]
        public class BlendShape
        {
            public int BlendShapeIndex;
            [Range(0, 100)] public int BlendShapeValue;
        }

        // ── Gizmos ───────────────────────────────────────────────────────────────────
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0f, 0.08f);
            Gizmos.DrawSphere(transform.position, fovRadius);
            Gizmos.color = new Color(1f, 0.85f, 0f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, fovRadius);
            Gizmos.DrawRay(transform.position, transform.forward * fovRadius);

            if (detectionPoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(detectionPoint.position, detectionPoint.forward * 1.2f);
            }

#if UNITY_EDITOR
            var scale          = transform.lossyScale;
            var scaledRadius   = navAgentRadius  * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            var scaledOffset   = navBaseOffset   * Mathf.Abs(scale.y);
            var scaledHeight   = navAgentHeight  * Mathf.Abs(scale.y);
            var navColor = new Color(0f, 0.75f, 1f, 0.9f);
            UnityEditor.Handles.color = navColor;
            var bottom = transform.position + Vector3.up * scaledOffset;
            var top    = transform.position + Vector3.up * (scaledOffset + scaledHeight);
            UnityEditor.Handles.DrawWireDisc(bottom, Vector3.up, scaledRadius);
            UnityEditor.Handles.DrawWireDisc(top,    Vector3.up, scaledRadius);
            foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left })
                UnityEditor.Handles.DrawLine(bottom + dir * scaledRadius, top + dir * scaledRadius);

#endif
        }
    }
}
