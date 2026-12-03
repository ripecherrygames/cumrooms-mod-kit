using Mods;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[CustomEditor(typeof(ModPostProcessing))]
public class ModPostProcessingEditor : Editor
{
    private bool _previewActive;
    private PostProcessVolume _previewVolume;
    private PostProcessProfile _previewProfile;
    private Camera _previewCamera;
    private bool _addedLayerToCamera;

    private void OnDisable() => DestroyPreview();

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Editor Preview", EditorStyles.boldLabel);

        var wasActive = _previewActive;
        _previewActive = EditorGUILayout.Toggle("Enable Preview", _previewActive);

        if (_previewActive != wasActive)
        {
            if (_previewActive) CreatePreview();
            else DestroyPreview();
        }

        if (_previewActive)
        {
            if (GUI.changed || serializedObject.hasModifiedProperties)
                ApplyPreview();

            if (GUILayout.Button("Refresh Preview"))
                ApplyPreview();

            EditorGUILayout.HelpBox("Preview is active. Changes apply live. PostProcessLayer is managed automatically and will not be included in your build.", MessageType.Info);
        }
    }

    private void CreatePreview()
    {
        // Volume + profile — HideAndDontSave so they never enter the bundle
        var go = new GameObject("[ModPP Preview]") { hideFlags = HideFlags.HideAndDontSave };
        _previewVolume            = go.AddComponent<PostProcessVolume>();
        _previewVolume.isGlobal   = true;
        _previewVolume.priority   = 10f;
        _previewProfile           = ScriptableObject.CreateInstance<PostProcessProfile>();
        _previewProfile.hideFlags = HideFlags.HideAndDontSave;
        _previewVolume.profile    = _previewProfile;

        // PostProcessLayer — add to main camera only if it doesn't already have one
        _previewCamera      = Camera.main;
        _addedLayerToCamera = false;
        if (_previewCamera != null && _previewCamera.GetComponent<PostProcessLayer>() == null)
        {
            var layer = _previewCamera.gameObject.AddComponent<PostProcessLayer>();
            layer.volumeLayer = ~0; // Everything
            _addedLayerToCamera = true;
        }

        ApplyPreview();
    }

    private void DestroyPreview()
    {
        if (_previewVolume  != null) DestroyImmediate(_previewVolume.gameObject);
        if (_previewProfile != null) DestroyImmediate(_previewProfile);
        _previewVolume  = null;
        _previewProfile = null;

        // Only remove the layer if we were the ones who added it
        if (_addedLayerToCamera && _previewCamera != null)
        {
            var layer = _previewCamera.GetComponent<PostProcessLayer>();
            if (layer != null) DestroyImmediate(layer);
        }
        _previewCamera      = null;
        _addedLayerToCamera = false;
    }

    private void ApplyPreview()
    {
        if (_previewVolume == null) return;

        // Rebuild profile from scratch so removed effects don't linger
        DestroyImmediate(_previewProfile);
        _previewProfile           = ScriptableObject.CreateInstance<PostProcessProfile>();
        _previewProfile.hideFlags = HideFlags.HideAndDontSave;
        _previewVolume.profile    = _previewProfile;

        var m = (ModPostProcessing)target;

        ApplyBloom(m);
        ApplyColorGradingAndLut(m);
        ApplyVignette(m);
        ApplyChromaticAberration(m);
        ApplyDepthOfField(m);
        ApplyFilmGrain(m);
        ApplyLensDistortion(m);
        ApplyAmbientOcclusion(m);
    }

    // ── Effect helpers ────────────────────────────────────────────────────────

    private void ApplyBloom(ModPostProcessing m)
    {
        if (!m.bloomEnabled) return;
        var fx = _previewProfile.AddSettings<Bloom>();
        fx.enabled.Override(true);
        fx.intensity.Override(m.bloomIntensity);
        fx.threshold.Override(m.bloomThreshold);
        fx.color.Override(m.bloomColor);
    }

    private void ApplyColorGradingAndLut(ModPostProcessing m)
    {
        if (!m.colorGradingEnabled && !m.lutEnabled) return;
        var fx = _previewProfile.AddSettings<ColorGrading>();
        fx.enabled.Override(true);
        if (m.colorGradingEnabled)
        {
            fx.temperature.Override(m.temperature);
            fx.tint.Override(m.tint);
            fx.saturation.Override(m.saturation);
            fx.contrast.Override(m.contrast);
            fx.hueShift.Override(m.hueShift);
            fx.postExposure.Override(m.postExposure);
        }
        if (m.lutEnabled && m.lutTexture != null)
        {
            fx.gradingMode.Override(GradingMode.LowDefinitionRange);
            fx.ldrLut.Override(m.lutTexture);
            fx.ldrLutContribution.Override(m.lutContribution);
        }
    }

    private void ApplyVignette(ModPostProcessing m)
    {
        if (!m.vignetteEnabled) return;
        var fx = _previewProfile.AddSettings<Vignette>();
        fx.enabled.Override(true);
        fx.color.Override(m.vignetteColor);
        fx.intensity.Override(m.vignetteIntensity);
        fx.smoothness.Override(m.vignetteSmoothness);
    }

    private void ApplyChromaticAberration(ModPostProcessing m)
    {
        if (!m.chromaticAberrationEnabled) return;
        var fx = _previewProfile.AddSettings<ChromaticAberration>();
        fx.enabled.Override(true);
        fx.intensity.Override(m.chromaticAberrationIntensity);
    }

    private void ApplyDepthOfField(ModPostProcessing m)
    {
        if (!m.depthOfFieldEnabled) return;
        var fx = _previewProfile.AddSettings<DepthOfField>();
        fx.enabled.Override(true);
        fx.focusDistance.Override(m.focusDistance);
        fx.aperture.Override(m.aperture);
        fx.focalLength.Override(m.focalLength);
    }

    private void ApplyFilmGrain(ModPostProcessing m)
    {
        if (!m.filmGrainEnabled) return;
        var fx = _previewProfile.AddSettings<Grain>();
        fx.enabled.Override(true);
        fx.intensity.Override(m.filmGrainIntensity);
        fx.lumContrib.Override(m.filmGrainLuminanceContribution);
    }

    private void ApplyLensDistortion(ModPostProcessing m)
    {
        if (!m.lensDistortionEnabled) return;
        var fx = _previewProfile.AddSettings<LensDistortion>();
        fx.enabled.Override(true);
        fx.intensity.Override(m.lensDistortionIntensity);
    }

    private void ApplyAmbientOcclusion(ModPostProcessing m)
    {
        if (!m.ambientOcclusionEnabled) return;
        var fx = _previewProfile.AddSettings<AmbientOcclusion>();
        fx.enabled.Override(true);
        fx.intensity.Override(m.ambientOcclusionIntensity);
        fx.radius.Override(m.ambientOcclusionRadius);
    }
}
