using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Reads the five setup settings from the project that is actually open and
/// lights the plates on the entrance gate accordingly.
///
/// It only ever reads. Nothing here writes to the URP Asset or to Project
/// Settings - if a check is red, that is a decision for you to make.
/// </summary>
public class EnvHealth : MonoBehaviour
{
    /// <summary>Serializable so the plates still point at something after a scene save.</summary>
    [System.Serializable]
    public class Plate
    {
        public int Index;
        public GameObject Body;
        public GameObject Lamp;
        public Text Label;
    }

    public Plate[] Plates;

    static readonly Color Pass = EnvTheme.Hex("4ADE80");
    static readonly Color Fail = EnvTheme.Hex("FB7185");
    static readonly Color Unknown = EnvTheme.Hex("FFB454");

    /// <summary>null means "could not be determined here".</summary>
    public static bool? Check(int index)
    {
        switch (index)
        {
            case 0: return QualitySettings.activeColorSpace == ColorSpace.Linear;
            case 1: { var a = Urp(); return a == null ? (bool?)null : a.supportsHDR; }
            case 2: { var a = Urp(); return a == null ? (bool?)null : a.supportsCameraDepthTexture; }
            case 3: return PostProcessingOn();
            case 4: return ForwardPlus();
        }
        return null;
    }

    public static string Detail(int index)
    {
        bool? v = Check(index);
        if (!v.HasValue) return "unknown";
        switch (index)
        {
            case 0: return v.Value ? "Linear" : "Gamma - fix it";
            case 1: return v.Value ? "on" : "off - no Bloom";
            case 2: return v.Value ? "on" : "off - no fog, DoF or SSAO";
            case 3: return v.Value ? "on" : "off - no post at all";
            case 4: return v.Value ? "Forward+" : "not Forward+";
        }
        return "";
    }

    static UniversalRenderPipelineAsset Urp()
    {
        return GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
    }

    static bool? PostProcessingOn()
    {
        var cam = Camera.main;
        if (cam == null) return null;
        var data = cam.GetComponent<UniversalAdditionalCameraData>();
        if (data == null) return null;
        return data.renderPostProcessing;
    }

    /// <summary>
    /// The renderer list is not public API, so this is a best effort. When it
    /// cannot be read the plate goes amber rather than red - an unknown is not a
    /// failure, and telling somebody their project is broken when it is not is worse
    /// than saying nothing.
    /// </summary>
    static bool? ForwardPlus()
    {
        var asset = Urp();
        if (asset == null) return null;
        try
        {
            var field = typeof(UniversalRenderPipelineAsset)
                .GetField("m_RendererDataList", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null) return null;

            var list = field.GetValue(asset) as ScriptableRendererData[];
            if (list == null) return null;

            for (int i = 0; i < list.Length; i++)
            {
                var urd = list[i] as UniversalRendererData;
                if (urd == null) continue;
                return urd.renderingMode == RenderingMode.ForwardPlus;
            }
        }
        catch (System.Exception)
        {
            // Reading private state is allowed to fail across versions; the plate
            // simply reports "unknown" and the walk continues.
        }
        return null;
    }

    void Start() { Refresh(); }

    public void Refresh()
    {
        if (Plates == null) return;

        for (int i = 0; i < Plates.Length; i++)
        {
            var p = Plates[i];
            if (p == null || p.Lamp == null) continue;

            bool? v = Check(p.Index);
            Color c = !v.HasValue ? Unknown : (v.Value ? Pass : Fail);

            var mr = p.Lamp.GetComponent<MeshRenderer>();
            if (mr != null) mr.sharedMaterial = EnvTheme.Emissive(c, v.HasValue && v.Value ? 2.6f : 2.0f);
            if (p.Label != null) p.Label.color = Color.Lerp(EnvTheme.Hex("C3CFE0"), c, 0.55f);
        }
    }
}
