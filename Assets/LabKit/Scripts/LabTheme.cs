using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Single source of truth for colour, type and shape across every question scene.
/// </summary>
public static class LabTheme
{
    // ---- Surfaces -------------------------------------------------------
    public static readonly Color Bg       = Hex("0B0E14");
    public static readonly Color Surface  = Hex("141924");
    public static readonly Color Surface2 = Hex("1E2534");
    public static readonly Color Line     = Hex("262F41");

    // ---- Text -----------------------------------------------------------
    public static readonly Color Ink    = Hex("EEF2F8");
    public static readonly Color InkMid = Hex("C3CFE0");
    public static readonly Color InkDim = Hex("97A6BE");

    // ---- Accents ---------------------------------------------------------
    public static readonly Color Blue   = Hex("58B6FF");
    public static readonly Color Amber  = Hex("FFB454");
    public static readonly Color Violet = Hex("A78BFA");
    public static readonly Color Green  = Hex("4ADE80");
    public static readonly Color Red    = Hex("FB7185");
    public static readonly Color Cyan   = Hex("5EEAD4");

    // ---- Type scale -------------------------------------------------------
    public const int Display = 40;
    public const int Number  = 68;
    public const int H1      = 22;
    public const int Body    = 18;
    public const int Small   = 15;
    public const int Caption = 13;

    // ---- Font -------------------------------------------------------------
    static Font _font;
    public static Font Font
    {
        get
        {
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }
            return _font;
        }
    }

    // ---- Rounded rectangle sprites ----------------------------------------
    static readonly Dictionary<int, Sprite> Rounded = new Dictionary<int, Sprite>();

    /// <summary>
    /// Builds (and caches) a 9-sliced rounded rectangle, so panels and buttons
    /// get soft corners without needing any imported art.
    /// </summary>
    public static Sprite RoundedRect(int radius)
    {
        Sprite s;
        if (Rounded.TryGetValue(radius, out s) && s != null) return s;

        int size = radius * 2 + 4;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.name = "LabRounded" + radius;
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float half = size * 0.5f;
        var px = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // signed distance to a rounded rect, used as 1px antialiasing
                float qx = Mathf.Abs(x + 0.5f - half) - (half - radius);
                float qy = Mathf.Abs(y + 0.5f - half) - (half - radius);
                float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude;
                float dist = Mathf.Min(Mathf.Max(qx, qy), 0f) + outside - radius;
                byte a = (byte)(Mathf.Clamp01(0.5f - dist) * 255f);
                px[y * size + x] = new Color32(255, 255, 255, a);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();

        float b = radius + 1f;
        s = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f),
                          100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        s.name = "LabRoundedSprite" + radius;

        Rounded[radius] = s;
        return s;
    }

    // ---- Helpers ----------------------------------------------------------
    public static Color Hex(string hex)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#" + hex, out c)) return c;
        return Color.magenta;
    }

    public static Color A(this Color c, float alpha)
    {
        c.a = alpha;
        return c;
    }

    /// <summary>Opening rich-text colour tag. Close it with "</color>".</summary>
    public static string Tag(Color c) { return "<color=#" + ColorUtility.ToHtmlStringRGB(c) + ">"; }
}
