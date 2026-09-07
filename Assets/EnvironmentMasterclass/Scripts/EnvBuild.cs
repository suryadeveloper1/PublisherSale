using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Small builders that turn primitives into a scene. Everything here works the
/// same whether it is called from Awake at runtime or from the editor menu, so
/// the gallery can be played immediately or saved out as a real, editable scene.
/// </summary>
public static class EnvBuild
{
    // ---- Objects --------------------------------------------------------------
    public static GameObject Empty(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    /// <summary>A renderer-only primitive. No collider: nothing in this scene needs physics.</summary>
    public static GameObject Shape(Transform parent, string name, PrimitiveType type,
                                   Vector3 pos, Vector3 scale, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;

        go.AddComponent<MeshFilter>().sharedMesh = EnvTheme.Primitive(type);
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        return go;
    }

    public static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        return Shape(parent, name, PrimitiveType.Cube, pos, scale, mat);
    }

    public static GameObject Cyl(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        return Shape(parent, name, PrimitiveType.Cylinder, pos, scale, mat);
    }

    public static GameObject Ball(Transform parent, string name, Vector3 pos, float d, Material mat)
    {
        return Shape(parent, name, PrimitiveType.Sphere, pos, Vector3.one * d, mat);
    }

    /// <summary>A flat card. Quads are single-sided, so it is turned to face <paramref name="euler"/>.</summary>
    public static GameObject Card(Transform parent, string name, Vector3 pos, Vector3 euler,
                                  Vector2 size, Material mat)
    {
        var go = Shape(parent, name, PrimitiveType.Quad, pos, new Vector3(size.x, size.y, 1f), mat);
        go.transform.localEulerAngles = euler;
        var mr = go.GetComponent<MeshRenderer>();
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
        return go;
    }

    public static GameObject Rotated(GameObject go, Vector3 euler)
    {
        go.transform.localEulerAngles = euler;
        return go;
    }

    /// <summary>Marks a renderer as not worth a shadow - most decoration is not.</summary>
    public static GameObject NoShadow(GameObject go)
    {
        var mr = go.GetComponent<MeshRenderer>();
        if (mr != null) mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    // ---- Lights ----------------------------------------------------------------
    public static Light Spot(Transform parent, string name, Vector3 pos, Vector3 euler,
                             Color colour, float intensity, float range, float angle,
                             bool shadows = false)
    {
        var go = Empty(parent, name);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = euler;

        var l = go.AddComponent<Light>();
        l.type = LightType.Spot;
        l.color = colour;
        l.intensity = intensity;
        l.range = range;
        l.spotAngle = angle;
        l.innerSpotAngle = angle * 0.7f;          // 70% - the value that reads most naturally
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        l.shadowStrength = 0.85f;
        l.renderMode = LightRenderMode.Auto;
        return l;
    }

    public static Light Point(Transform parent, string name, Vector3 pos,
                              Color colour, float intensity, float range, bool shadows = false)
    {
        var go = Empty(parent, name);
        go.transform.localPosition = pos;

        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = colour;
        l.intensity = intensity;
        l.range = range;
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return l;
    }

    // ---- World-space text -------------------------------------------------------
    /// <summary>
    /// A world-space uGUI label. Built the same way LabKit builds its screen UI, so
    /// it needs no imported font and no TextMeshPro assets.
    /// </summary>
    public static Text WorldLabel(Transform parent, string name, string text, Vector3 pos,
                                  Vector3 euler, float width, float height, int fontSize,
                                  Color colour, TextAnchor anchor = TextAnchor.UpperLeft,
                                  FontStyle style = FontStyle.Normal, float pixelsPerUnit = 100f)
    {
        var canvasGo = new GameObject(name, typeof(RectTransform));
        canvasGo.transform.SetParent(parent, false);
        canvasGo.transform.localPosition = pos;
        canvasGo.transform.localEulerAngles = euler;

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        var crt = (RectTransform)canvasGo.transform;
        crt.sizeDelta = new Vector2(width * pixelsPerUnit, height * pixelsPerUnit);
        crt.localScale = Vector3.one / pixelsPerUnit;

        var t = new GameObject("Text", typeof(RectTransform));
        t.transform.SetParent(canvasGo.transform, false);
        var trt = (RectTransform)t.transform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        var label = t.AddComponent<Text>();
        label.font = LabTheme.Font;
        label.text = text;
        label.fontSize = fontSize;
        label.color = colour;
        label.alignment = anchor;
        label.fontStyle = style;
        label.lineSpacing = 1.1f;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;
        label.supportRichText = true;
        return label;
    }

    // ---- Big numerals, built from blocks ---------------------------------------
    // Seven-segment layout. Text at this size would need an imported font; blocks
    // read cleanly from any distance and cost nothing.
    //        aaa
    //       f   b
    //        ggg
    //       e   c
    //        ddd
    static readonly bool[][] Segments =
    {
        //          a      b      c      d      e      f      g
        new[] { true,  true,  true,  true,  true,  true,  false }, // 0
        new[] { false, true,  true,  false, false, false, false }, // 1
        new[] { true,  true,  false, true,  true,  false, true  }, // 2
        new[] { true,  true,  true,  true,  false, false, true  }, // 3
        new[] { false, true,  true,  false, false, true,  true  }, // 4
        new[] { true,  false, true,  true,  false, true,  true  }, // 5
        new[] { true,  false, true,  true,  true,  true,  true  }, // 6
        new[] { true,  true,  true,  false, false, false, false }, // 7
        new[] { true,  true,  true,  true,  true,  true,  true  }, // 8
        new[] { true,  true,  true,  true,  false, true,  true  }, // 9
    };

    /// <summary>
    /// Builds a numeral out of blocks. <paramref name="h"/> is the full glyph height;
    /// the returned object is centred on its own origin.
    /// </summary>
    public static GameObject Digit(Transform parent, int value, Vector3 pos, float h,
                                   float thickness, Material mat)
    {
        value = Mathf.Clamp(value, 0, 9);
        var root = Empty(parent, "Digit " + value);
        root.transform.localPosition = pos;

        float w = h * 0.58f;
        float t = thickness;
        float d = thickness;                 // depth, so the numeral has some body
        float half = h * 0.5f;
        var seg = Segments[value];

        // horizontal bars: a (top), g (middle), d (bottom)
        if (seg[0]) Box(root.transform, "a", new Vector3(0, half, 0), new Vector3(w, t, d), mat);
        if (seg[6]) Box(root.transform, "g", new Vector3(0, 0, 0), new Vector3(w, t, d), mat);
        if (seg[3]) Box(root.transform, "d", new Vector3(0, -half, 0), new Vector3(w, t, d), mat);

        // vertical bars
        float vy = h * 0.25f;
        float vh = half + t * 0.5f;
        float vx = (w - t) * 0.5f;
        if (seg[5]) Box(root.transform, "f", new Vector3(-vx, vy, 0), new Vector3(t, vh, d), mat);
        if (seg[1]) Box(root.transform, "b", new Vector3(vx, vy, 0), new Vector3(t, vh, d), mat);
        if (seg[4]) Box(root.transform, "e", new Vector3(-vx, -vy, 0), new Vector3(t, vh, d), mat);
        if (seg[2]) Box(root.transform, "c", new Vector3(vx, -vy, 0), new Vector3(t, vh, d), mat);

        foreach (Transform child in root.transform) NoShadow(child.gameObject);
        return root;
    }

    /// <summary>A whole number, laid out left to right and centred on its origin.</summary>
    public static GameObject Number(Transform parent, int value, Vector3 pos, float h,
                                    float thickness, Material mat)
    {
        var root = Empty(parent, "Number " + value);
        root.transform.localPosition = pos;

        string s = value.ToString();
        float w = h * 0.58f;
        float gap = w * 0.28f;
        float total = s.Length * w + (s.Length - 1) * gap;
        float x = -total * 0.5f + w * 0.5f;

        for (int i = 0; i < s.Length; i++)
        {
            Digit(root.transform, s[i] - '0', new Vector3(x, 0f, 0f), h, thickness, mat);
            x += w + gap;
        }
        return root;
    }

    // ---- Composite props ---------------------------------------------------------
    /// <summary>A stone block wall, laid in courses with a bit of jitter so it is not a slab.</summary>
    public static GameObject BrickWall(Transform parent, string name, Vector3 pos,
                                       float width, float height, float depth,
                                       Material a, Material b, int seed)
    {
        var root = Empty(parent, name);
        root.transform.localPosition = pos;

        var rng = new System.Random(seed);
        float course = 0.34f;
        int rows = Mathf.Max(1, Mathf.RoundToInt(height / course));
        float brick = 0.78f;

        for (int r = 0; r < rows; r++)
        {
            float y = course * (r + 0.5f);
            float offset = (r % 2 == 0) ? 0f : brick * 0.5f;
            for (float x = -width * 0.5f + offset; x < width * 0.5f; x += brick)
            {
                float bw = brick * (0.86f + (float)rng.NextDouble() * 0.12f);
                if (x + bw > width * 0.5f) bw = width * 0.5f - x;
                if (bw < 0.12f) continue;

                var mat = rng.NextDouble() > 0.65 ? b : a;
                Box(root.transform, "Block",
                    new Vector3(x + bw * 0.5f, y, 0f),
                    new Vector3(bw * 0.94f, course * 0.9f, depth), mat);
            }
        }
        return root;
    }

    /// <summary>Loose rubble around a point - varied size and rotation, as Chapter 31 asks for.</summary>
    public static GameObject Rubble(Transform parent, string name, Vector3 centre, float spread,
                                    int count, Material mat, int seed)
    {
        var root = Empty(parent, name);
        root.transform.localPosition = centre;
        var rng = new System.Random(seed);

        for (int i = 0; i < count; i++)
        {
            float a = (float)rng.NextDouble() * Mathf.PI * 2f;
            float r = spread * (0.25f + (float)rng.NextDouble() * 0.75f);
            float s = 0.14f + (float)rng.NextDouble() * 0.30f;

            var go = Box(root.transform, "Stone",
                new Vector3(Mathf.Cos(a) * r, s * 0.4f, Mathf.Sin(a) * r),
                new Vector3(s * 1.4f, s * 0.75f, s * 1.1f), mat);
            go.transform.localEulerAngles = new Vector3(
                (float)rng.NextDouble() * 22f - 11f,
                (float)rng.NextDouble() * 360f,
                (float)rng.NextDouble() * 22f - 11f);
        }
        return root;
    }
}
