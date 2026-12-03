using UnityEngine;

namespace Mods
{
    [AddComponentMenu("Cumrooms Mod Kit/Post Processing")]
    public class ModPostProcessing : MonoBehaviour
    {
        [Header("Bloom")]
        public bool bloomEnabled;
        [Range(0f, 10f)] public float bloomIntensity = 1f;
        [Range(0f, 2f)]  public float bloomThreshold = 1f;
        public Color bloomColor = Color.white;

        [Header("Color Grading")]
        public bool colorGradingEnabled;
        [Range(-100f, 100f)] public float temperature;
        [Range(-100f, 100f)] public float tint;
        [Range(-100f, 100f)] public float saturation;
        [Range(-100f, 100f)] public float contrast;
        [Range(-100f, 100f)] public float hueShift;
        [Range(-5f, 5f)]     public float postExposure;

        [Header("LUT")]
        public bool lutEnabled;
        public Texture2D lutTexture;
        [Range(0f, 1f)] public float lutContribution = 1f;

        [Header("Vignette")]
        public bool vignetteEnabled;
        public Color vignetteColor = Color.black;
        [Range(0f, 1f)] public float vignetteIntensity = 0.4f;
        [Range(0.01f, 1f)] public float vignetteSmoothness = 0.4f;

        [Header("Chromatic Aberration")]
        public bool chromaticAberrationEnabled;
        [Range(0f, 1f)] public float chromaticAberrationIntensity = 0.5f;

        [Header("Depth of Field")]
        public bool depthOfFieldEnabled;
        [Range(0.1f, 100f)] public float focusDistance = 10f;
        [Range(0.1f, 32f)]  public float aperture = 5.6f;
        [Range(1f, 300f)]   public float focalLength = 50f;

        [Header("Film Grain")]
        public bool filmGrainEnabled;
        [Range(0f, 1f)] public float filmGrainIntensity = 0.5f;
        [Range(0f, 1f)] public float filmGrainLuminanceContribution = 0.8f;

        [Header("Lens Distortion")]
        public bool lensDistortionEnabled;
        [Range(-100f, 100f)] public float lensDistortionIntensity;

        [Header("Ambient Occlusion")]
        public bool ambientOcclusionEnabled;
        [Range(0f, 4f)] public float ambientOcclusionIntensity = 0.5f;
        [Range(0f, 1f)] public float ambientOcclusionRadius = 0.3f;

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.5f, 1f, 0.5f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.3f, "POST PROCESSING");
#endif
        }
    }
}
