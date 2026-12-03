using System.Collections.Generic;
using UnityEngine;

namespace Mods
{
    [AddComponentMenu("Cumrooms Mod Kit/Dynamic Bone")]
    public class ModDynamicBone : MonoBehaviour
    {
        [Tooltip("Root of the bone chain to simulate. Leave empty to use this GameObject.")]
        public Transform root;
        [Tooltip("Additional roots if you need multiple chains on one component.")]
        public List<Transform> roots = new List<Transform>();

        [Tooltip("Internal physics simulation rate.")]
        public float updateRate = 60f;

        public enum UpdateMode { Normal, AnimatePhysics, UnscaledTime, Default }
        public UpdateMode updateMode = UpdateMode.Default;

        [Header("Physics")]
        [Range(0, 1), Tooltip("How much the bones slow down.")]
        public float damping = 0.1f;
        public AnimationCurve dampingDistrib;

        [Range(0, 1), Tooltip("Force applied to return each bone to original orientation.")]
        public float elasticity = 0.1f;
        public AnimationCurve elasticityDistrib;

        [Range(0, 1), Tooltip("How much original bone orientation is preserved.")]
        public float stiffness = 0.1f;
        public AnimationCurve stiffnessDistrib;

        [Range(0, 1), Tooltip("How much character position change is ignored in simulation.")]
        public float inert = 0f;
        public AnimationCurve inertDistrib;

        [Tooltip("How much bones slow down when colliding.")]
        public float friction = 0f;
        public AnimationCurve frictionDistrib;

        [Tooltip("Collision sphere radius per bone.")]
        public float radius = 0f;
        public AnimationCurve radiusDistrib;

        [Header("End Bone")]
        [Tooltip("Generates an extra bone at the end of the chain if non-zero.")]
        public float endLength = 0f;
        public Vector3 endOffset = Vector3.zero;

        [Header("Forces")]
        [Tooltip("Gravity-like force applied to bones.")]
        public Vector3 gravity = Vector3.zero;
        [Tooltip("Constant force applied to bones.")]
        public Vector3 force = Vector3.zero;

        [Header("Blend")]
        [Range(0, 1), Tooltip("How much physics blends with existing animation.")]
        public float blendWeight = 1f;

        [Header("Constraints")]
        [Tooltip("Bones excluded from simulation.")]
        public List<Transform> exclusions = new List<Transform>();

        public enum FreezeAxis { None, X, Y, Z }
        [Tooltip("Constrain bones to move on a plane.")]
        public FreezeAxis freezeAxis = FreezeAxis.None;

        [Header("Distance Disable")]
        [Tooltip("Disable simulation automatically when far from camera/player.")]
        public bool distantDisable = false;
        public Transform referenceObject;
        public float distanceToObject = 20f;
    }
}
