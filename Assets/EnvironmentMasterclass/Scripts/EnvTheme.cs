using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Colour, material and mesh supply for the Environment Masterclass gallery.
///
/// Everything the scene renders is made here at build time - no imported art -
/// so the scene works in a fresh project with nothing but URP installed.
/// </summary>
public static class EnvTheme
{
    // ---- Hall surfaces -----------------------------------------------------
    public static readonly Color HallFloor  = Hex("15181F");
    public static readonly Color HallWall   = Hex("1A1E27");
    public static readonly Color HallTrim   = Hex("242A36");
    public static readonly Color Walkway    = Hex("101319");
    public static readonly Color Plinth     = Hex("1E232D");

    // ---- Diorama surfaces ---------------------------------------------------
    /// <summary>The flat grey every diorama starts as, before materials arrive.</summary>
    public static readonly Color Greybox    = Hex("9AA0AB");
    public static readonly Color GreyboxAlt = Hex("848A96");
    public static readonly Color Stone      = Hex("8A7F70");
    public static readonly Color StoneDark  = Hex("6B6156");
    public static readonly Color Wood       = Hex("7A5636");
    public static readonly Color Sand       = Hex("A8967C");
    public static readonly Color Grass      = Hex("4E6B3A");
    public static readonly Color RedWall    = Hex("A8382E");

    // ---- One accent per step -------------------------------------------------
    // Deliberately a journey: dull grey at step 1, rich and warm by step 10.
    static readonly Color[] StepAccents =
    {
        Hex("7C8698"), // 1  Blockout      - grey, no opinion yet
        Hex("5EEAD4"), // 2  Camera        - cyan
        Hex("FFB454"), // 3  Sky + Sun     - amber
        Hex("58B6FF"), // 4  Ambient       - sky blue
        Hex("A78BFA"), // 5  Tonemapping   - violet
        Hex("C08457"), // 6  Materials     - tan
        Hex("FFD166"), // 7  Bake / GI     - warm gold
        Hex("8FB8C9"), // 8  Fog           - pale blue
        Hex("4ADE80"), // 9  Detail        - green
        Hex("FB7185"), // 10 Grading       - rose
    };

    public static Color Accent(int step)
    {
        if (step < 1) return Hex("7C8698");
        if (step > StepAccents.Length) return StepAccents[StepAccents.Length - 1];
        return StepAccents[step - 1];
    }

    // ---- Light colours -------------------------------------------------------
    /// <summary>Approximate sRGB for a colour temperature, so the scene can talk in kelvin.</summary>
    public static Color Kelvin(float k)
    {
        // Cheap Tanner Helland style approximation - accurate enough to teach with.
        float t = Mathf.Clamp(k, 1000f, 20000f) / 100f;
        float r, g, b;

        if (t <= 66f) r = 255f;
        else r = 329.698727446f * Mathf.Pow(t - 60f, -0.1332047592f);

        if (t <= 66f) g = 99.4708025861f * Mathf.Log(t) - 161.1195681661f;
        else g = 288.1221695283f * Mathf.Pow(t - 60f, -0.0755148492f);

        if (t >= 66f) b = 255f;
        else if (t <= 19f) b = 0f;
        else b = 138.5177312231f * Mathf.Log(t - 10f) - 305.0447927307f;

        return new Color(Mathf.Clamp01(r / 255f), Mathf.Clamp01(g / 255f), Mathf.Clamp01(b / 255f));
    }

    // ==========================================================================
    // Materials
    // ==========================================================================
    static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();
    static Shader _lit, _unlit;

    public static Shader LitShader
    {
        get
        {
            if (_lit == null) _lit = Shader.Find("Universal Render Pipeline/Lit");
            if (_lit == null) _lit = Shader.Find("Standard");        // last-ditch fallback
            return _lit;
        }
    }

    public static Shader UnlitShader
    {
        get
        {
            if (_unlit == null) _unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (_unlit == null) _unlit = Shader.Find("Unlit/Color");
            return _unlit;
        }
    }

    /// <summary>Anything created here is handed to this so the editor build can save it as an asset.</summary>
    public static System.Action<Object, string> OnAssetCreated;

    static Material Register(Material m, string key)
    {
        m.name = key;
        Cache[key] = m;
        if (OnAssetCreated != null) OnAssetCreated(m, key);
        return m;
    }

    /// <summary>An opaque lit material. Smoothness is the setting Chapter 17 spends its time on.</summary>
    public static Material Lit(Color colour, float smoothness = 0.15f, float metallic = 0f)
    {
        string key = string.Format("Lit_{0}_{1:F2}_{2:F2}", ColorUtility.ToHtmlStringRGB(colour), smoothness, metallic);
        Material m;
        if (Cache.TryGetValue(key, out m) && m != null) return m;

        m = new Material(LitShader);
        m.SetColor("_BaseColor", colour);
        m.SetColor("_Color", colour);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_Glossiness", smoothness);
        m.SetFloat("_Metallic", metallic);
        return Register(m, key);
    }

    /// <summary>
    /// A lit material that also emits. Emission colour is pushed above 1 on purpose -
    /// that is the only way Bloom can see it (Chapter 3 and Chapter 17).
    /// </summary>
    public static Material Emissive(Color colour, float intensity = 2f, float smoothness = 0.4f)
    {
        string key = string.Format("Emit_{0}_{1:F2}", ColorUtility.ToHtmlStringRGB(colour), intensity);
        Material m;
        if (Cache.TryGetValue(key, out m) && m != null) return m;

        m = new Material(LitShader);
        Color dim = colour * 0.35f;
        dim.a = 1f;
        m.SetColor("_BaseColor", dim);
        m.SetColor("_Color", dim);
        m.SetFloat("_Smoothness", smoothness);
        m.SetFloat("_Metallic", 0f);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        m.SetColor("_EmissionColor", colour * intensity);
        return Register(m, key);
    }

    /// <summary>A soft additive card - fog sheets, light shafts, glow planes.</summary>
    public static Material Additive(Color colour, float alpha)
    {
        string key = string.Format("Add_{0}_{1:F3}", ColorUtility.ToHtmlStringRGB(colour), alpha);
        Material m;
        if (Cache.TryGetValue(key, out m) && m != null) return m;

        m = new Material(UnlitShader);
        Color c = colour;
        c.a = alpha;
        m.SetColor("_BaseColor", c);
        m.SetColor("_Color", c);
        // URP Unlit transparent setup, done by hand because we have no inspector here.
        m.SetFloat("_Surface", 1f);                       // transparent
        m.SetFloat("_Blend", 1f);                         // additive-ish premultiply
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.One);
        m.SetFloat("_ZWrite", 0f);
        m.renderQueue = (int)RenderQueue.Transparent;
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        return Register(m, key);
    }

    /// <summary>A plain alpha-blended card - fog banks, decals, shadow patches.</summary>
    public static Material Translucent(Color colour, float alpha)
    {
        string key = string.Format("Tra_{0}_{1:F3}", ColorUtility.ToHtmlStringRGB(colour), alpha);
        Material m;
        if (Cache.TryGetValue(key, out m) && m != null) return m;

        m = new Material(UnlitShader);
        Color c = colour;
        c.a = alpha;
        m.SetColor("_BaseColor", c);
        m.SetColor("_Color", c);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);                         // alpha
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.renderQueue = (int)RenderQueue.Transparent;
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        return Register(m, key);
    }

    /// <summary>
    /// Material for a Particle System. Uses the URP particle shader when it is
    /// available so per-particle colour and size still work, and falls back to a
    /// plain additive card when it is not.
    /// </summary>
    public static Material ParticleAdditive(Color colour, float alpha)
    {
        string key = string.Format("Par_{0}_{1:F3}", ColorUtility.ToHtmlStringRGB(colour), alpha);
        Material m;
        if (Cache.TryGetValue(key, out m) && m != null) return m;

        var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh == null) return Additive(colour, alpha);

        m = new Material(sh);
        Color c = colour;
        c.a = alpha;
        m.SetColor("_BaseColor", c);
        m.SetColor("_Color", c);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 1f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.One);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_ColorMode", 0f);
        m.renderQueue = (int)RenderQueue.Transparent;
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        return Register(m, key);
    }

    /// <summary>Flat unlit colour - used where lighting would only get in the way.</summary>
    public static Material Flat(Color colour)
    {
        string key = "Flat_" + ColorUtility.ToHtmlStringRGB(colour);
        Material m;
        if (Cache.TryGetValue(key, out m) && m != null) return m;

        m = new Material(UnlitShader);
        m.SetColor("_BaseColor", colour);
        m.SetColor("_Color", colour);
        return Register(m, key);
    }

    // ==========================================================================
    // Meshes
    // ==========================================================================
    static readonly Dictionary<PrimitiveType, Mesh> Prims = new Dictionary<PrimitiveType, Mesh>();

    /// <summary>
    /// Borrows the built-in primitive mesh once, instead of creating (and leaking)
    /// a GameObject for every block in the scene.
    /// </summary>
    public static Mesh Primitive(PrimitiveType type)
    {
        Mesh mesh;
        if (Prims.TryGetValue(type, out mesh) && mesh != null) return mesh;

        var temp = GameObject.CreatePrimitive(type);
        mesh = temp.GetComponent<MeshFilter>().sharedMesh;
        if (Application.isPlaying) Object.Destroy(temp); else Object.DestroyImmediate(temp);
        Prims[type] = mesh;
        return mesh;
    }

    public static void ClearCache()
    {
        Cache.Clear();
        Prims.Clear();
    }

    // ---- Helpers ---------------------------------------------------------------
    public static Color Hex(string hex)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out c)) return c;
        return Color.magenta;
    }

    public static Color WithAlpha(Color c, float a) { c.a = a; return c; }
}
