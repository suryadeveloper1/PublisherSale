using UnityEngine;

/// <summary>
/// The small exhibit that sits beside each station's ruin.
///
/// The ruin shows you what the step did. The exhibit shows you the idea behind
/// it - the kelvin scale, the smoothness ladder, the colour bleed - so that a
/// viewer who has not read the chapter can still see the point being made.
/// </summary>
public static class EnvStationProps
{
    /// <summary>Builds the exhibit for a step. Origin is the top of its pedestal.</summary>
    public static GameObject Build(Transform parent, int step, Color accent)
    {
        var root = EnvBuild.Empty(parent, "Exhibit " + step);
        switch (step)
        {
            case 1:  Scale(root.transform); break;
            case 2:  Thirds(root.transform, accent); break;
            case 3:  KelvinScale(root.transform); break;
            case 4:  WarmCool(root.transform); break;
            case 5:  ExposureRamp(root.transform); break;
            case 6:  SmoothnessLadder(root.transform); break;
            case 7:  ColourBleed(root.transform); break;
            case 8:  DepthPosts(root.transform); break;
            case 9:  SetDressing(root.transform); break;
            case 10: TealAndOrange(root.transform); break;
        }
        return root;
    }

    /// <summary>The caption printed on the pedestal under each exhibit.</summary>
    public static string Caption(int step)
    {
        switch (step)
        {
            case 1:  return "1 unit = 1 metre. Everything downstream assumes it.";
            case 2:  return "Rule of thirds. Subject on an intersection, never dead centre.";
            case 3:  return "Kelvin: 1800 K candle, 3000 K evening, 6500 K noon, 9000 K shade.";
            case 4:  return "Left: black shadow. Right: shadow lit blue by the sky.";
            case 5:  return "The same ramp of emissive values. Tonemapping is what keeps them apart.";
            case 6:  return "Smoothness 0.05 to 0.9. One slider, six different materials.";
            case 7:  return "Nobody put a red light here. The wall bounced its own colour.";
            case 8:  return "Identical posts. Fog is the only thing telling you how far away they are.";
            case 9:  return "Clustered, rotated, leaning on things. Nothing evenly spaced.";
            case 10: return "Cool shadows, warm highlights. The whole of Hollywood in two colours.";
        }
        return "";
    }

    // =====================================================================
    // 1 - Scale
    // =====================================================================
    static void Scale(Transform p)
    {
        var grey = EnvTheme.Lit(EnvTheme.Greybox, 0.12f);
        var dark = EnvTheme.Lit(EnvTheme.HallTrim, 0.10f);
        var mark = EnvTheme.Emissive(EnvTheme.Accent(1), 1.4f);

        // a person, at 1.8 m, next to the ruler that proves it
        EnvBuild.Shape(p, "Person", PrimitiveType.Capsule,
            new Vector3(-0.55f, 0.9f, 0f), new Vector3(0.42f, 0.62f, 0.42f), grey);

        // a metre ruler with a band every 0.5 m
        EnvBuild.Box(p, "Ruler", new Vector3(0.35f, 1.05f, 0f), new Vector3(0.09f, 2.1f, 0.09f), dark);
        for (int i = 1; i <= 4; i++)
            EnvBuild.Box(p, "Tick", new Vector3(0.35f, i * 0.5f, 0f),
                         new Vector3(0.24f, 0.035f, 0.11f), i % 2 == 0 ? mark : dark);

        // a doorway at 2.1, the number everybody gets wrong first
        EnvBuild.Box(p, "Door Post", new Vector3(1.0f, 1.05f, 0f), new Vector3(0.08f, 2.1f, 0.08f), dark);
        EnvBuild.Box(p, "Door Post", new Vector3(1.9f, 1.05f, 0f), new Vector3(0.08f, 2.1f, 0.08f), dark);
        EnvBuild.Box(p, "Door Head", new Vector3(1.45f, 2.1f, 0f), new Vector3(0.98f, 0.08f, 0.08f), mark);
    }

    // =====================================================================
    // 2 - Composition
    // =====================================================================
    static void Thirds(Transform p, Color accent)
    {
        var line = EnvTheme.Flat(EnvTheme.Hex("39414F"));
        var hot = EnvTheme.Emissive(accent, 2.2f);
        var frame = EnvTheme.Lit(EnvTheme.HallTrim, 0.2f);

        float w = 3.2f, h = 1.8f, y = 1.3f;

        // the frame
        EnvBuild.Box(p, "Frame T", new Vector3(0f, y + h * 0.5f, 0f), new Vector3(w + 0.1f, 0.07f, 0.07f), frame);
        EnvBuild.Box(p, "Frame B", new Vector3(0f, y - h * 0.5f, 0f), new Vector3(w + 0.1f, 0.07f, 0.07f), frame);
        EnvBuild.Box(p, "Frame L", new Vector3(-w * 0.5f, y, 0f), new Vector3(0.07f, h, 0.07f), frame);
        EnvBuild.Box(p, "Frame R", new Vector3(w * 0.5f, y, 0f), new Vector3(0.07f, h, 0.07f), frame);

        // the thirds
        for (int i = 1; i <= 2; i++)
        {
            float x = -w * 0.5f + w * i / 3f;
            float yy = y - h * 0.5f + h * i / 3f;
            EnvBuild.Box(p, "Third V", new Vector3(x, y, 0f), new Vector3(0.03f, h, 0.03f), line);
            EnvBuild.Box(p, "Third H", new Vector3(0f, yy, 0f), new Vector3(w, 0.03f, 0.03f), line);
        }

        // subject on an intersection, and a wrong one greyed out in the middle
        EnvBuild.Ball(p, "Subject", new Vector3(w / 6f, y + h / 6f, 0.06f), 0.30f, hot);
        EnvBuild.Ball(p, "Centre (wrong)", new Vector3(0f, y, 0.06f), 0.18f,
                      EnvTheme.Lit(EnvTheme.Hex("3A414D"), 0.1f));

        // the camera itself, low and off to one side
        EnvBuild.Box(p, "Camera", new Vector3(-1.6f, 0.32f, 1.5f), new Vector3(0.34f, 0.24f, 0.5f), frame);
        EnvBuild.Cyl(p, "Lens", new Vector3(-1.6f, 0.32f, 1.2f), new Vector3(0.16f, 0.1f, 0.16f), hot);
    }

    // =====================================================================
    // 3 - Kelvin
    // =====================================================================
    static void KelvinScale(Transform p)
    {
        float[] k = { 1800f, 2700f, 4000f, 5500f, 7000f, 9500f };
        for (int i = 0; i < k.Length; i++)
        {
            float x = -2.05f + i * 0.82f;
            var c = EnvTheme.Kelvin(k[i]);
            EnvBuild.Box(p, "K " + k[i], new Vector3(x, 0.55f, 0f),
                         new Vector3(0.66f, 1.0f, 0.16f), EnvTheme.Emissive(c, 2.6f));
            // a small sphere lit by that colour, so you see it land on a surface
            EnvBuild.Ball(p, "Lit", new Vector3(x, 1.5f, 0f), 0.36f, EnvTheme.Lit(Color.white, 0.25f));
            EnvBuild.Point(p, "K light", new Vector3(x, 1.75f, 0.6f), c, 2.4f, 1.2f);
        }

        // the sun, low and warm, because that is the angle this whole gallery is lit at
        var sun = EnvBuild.Ball(p, "Sun", new Vector3(0f, 2.5f, -0.4f), 0.5f,
                                EnvTheme.Emissive(EnvTheme.Kelvin(3000f), 5f));
        for (int i = 0; i < 12; i++)
        {
            float a = i * 30f;
            var ray = EnvBuild.Box(sun.transform, "Ray",
                new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * 0.85f, Mathf.Sin(a * Mathf.Deg2Rad) * 0.85f, 0f),
                new Vector3(0.5f, 0.09f, 0.09f), EnvTheme.Emissive(EnvTheme.Kelvin(3200f), 3f));
            ray.transform.localEulerAngles = new Vector3(0f, 0f, a);
        }
        sun.transform.localScale = Vector3.one * 0.5f;
    }

    // =====================================================================
    // 4 - Warm key, cool fill
    // =====================================================================
    static void WarmCool(Transform p)
    {
        var floor = EnvTheme.Lit(EnvTheme.Hex("B8BCC4"), 0.14f);
        var white = EnvTheme.Lit(Color.white, 0.2f);

        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? -1.3f : 1.3f;
            var cell = EnvBuild.Empty(p, side == 0 ? "Ambient 0" : "Ambient 0.6");
            cell.transform.localPosition = new Vector3(x, 0f, 0f);

            EnvBuild.Box(cell.transform, "Floor", new Vector3(0f, 0.03f, 0f),
                         new Vector3(2.0f, 0.06f, 2.0f), floor);
            EnvBuild.Ball(cell.transform, "Ball", new Vector3(0f, 0.55f, 0f), 0.9f, white);
            EnvBuild.Box(cell.transform, "Block", new Vector3(0.72f, 0.36f, -0.55f),
                         new Vector3(0.5f, 0.6f, 0.5f), white);

            // the same warm key on both sides
            EnvBuild.Spot(cell.transform, "Key", new Vector3(-1.5f, 2.3f, 1.5f),
                          new Vector3(48f, 132f, 0f), EnvTheme.Kelvin(3000f), 12f, 6f, 55f, true);

            // only the right-hand side gets the sky fill - that is the entire comparison
            if (side == 1)
                EnvBuild.Point(cell.transform, "Sky fill", new Vector3(1.3f, 1.7f, 1.1f),
                               EnvTheme.Kelvin(9000f), 3.4f, 4.5f);
        }
    }

    // =====================================================================
    // 5 - Exposure ramp
    // =====================================================================
    static void ExposureRamp(Transform p)
    {
        float[] v = { 0.4f, 0.9f, 1.6f, 3f, 5.5f, 9f };
        for (int i = 0; i < v.Length; i++)
        {
            float x = -2.05f + i * 0.82f;
            EnvBuild.Box(p, "HDR " + v[i], new Vector3(x, 0.75f, 0f),
                         new Vector3(0.66f, 1.4f, 0.2f),
                         EnvTheme.Emissive(EnvTheme.Hex("FFF2DC"), v[i]));
            // a bar under each, so it is obvious the values really are different
            EnvBuild.Box(p, "Step", new Vector3(x, 0.05f, 0.45f),
                         new Vector3(0.66f, 0.08f, 0.16f),
                         EnvTheme.Flat(Color.Lerp(EnvTheme.Hex("2A303C"), EnvTheme.Hex("D9E2EE"), i / 5f)));
        }
        EnvBuild.WorldLabel(p, "Ramp Note", "9      5.5       3      1.6     0.9     0.4\nemission intensity, in HDR",
            new Vector3(0f, 2.0f, 0f), new Vector3(0f, 180f, 0f), 5.6f, 0.9f, 26,
            EnvTheme.Hex("C3CFE0"), TextAnchor.UpperCenter);
    }

    // =====================================================================
    // 6 - Smoothness
    // =====================================================================
    static void SmoothnessLadder(Transform p)
    {
        float[] s = { 0.05f, 0.2f, 0.35f, 0.55f, 0.75f, 0.92f };
        var baseCol = EnvTheme.Hex("BCB3A4");
        for (int i = 0; i < s.Length; i++)
        {
            float x = -2.05f + i * 0.82f;
            EnvBuild.Ball(p, "Smooth " + s[i], new Vector3(x, 0.62f, 0f), 0.7f,
                          EnvTheme.Lit(baseCol, s[i]));
            EnvBuild.Box(p, "Plinth", new Vector3(x, 0.13f, 0f),
                         new Vector3(0.72f, 0.14f, 0.72f), EnvTheme.Lit(EnvTheme.HallTrim, 0.1f));
        }
        // one metal, to show that Metallic is a different question entirely
        EnvBuild.Ball(p, "Metal", new Vector3(2.05f, 1.55f, 0f), 0.5f,
                      EnvTheme.Lit(EnvTheme.Hex("C8CCD4"), 0.85f, 1f));

        EnvBuild.Spot(p, "Ladder key", new Vector3(-0.4f, 3.2f, 2.2f), new Vector3(52f, 168f, 0f),
                      EnvTheme.Kelvin(4800f), 16f, 9f, 66f);
        EnvBuild.WorldLabel(p, "Ladder Note", "0.92     0.75     0.55     0.35     0.2     0.05",
            new Vector3(0f, 1.62f, 0.2f), new Vector3(0f, 180f, 0f), 5.6f, 0.4f, 26,
            EnvTheme.Hex("C3CFE0"), TextAnchor.UpperCenter);
    }

    // =====================================================================
    // 7 - Colour bleed
    // =====================================================================
    static void ColourBleed(Transform p)
    {
        var white = EnvTheme.Lit(EnvTheme.Hex("E4E2DC"), 0.14f);
        var red = EnvTheme.Lit(EnvTheme.RedWall, 0.16f);

        EnvBuild.Box(p, "Floor", new Vector3(0f, 0.04f, 0f), new Vector3(3.4f, 0.08f, 2.4f), white);
        EnvBuild.Box(p, "Red Wall", new Vector3(-1.6f, 0.9f, 0f), new Vector3(0.16f, 1.8f, 2.4f), red);
        EnvBuild.Box(p, "White Wall", new Vector3(0f, 0.9f, -1.15f), new Vector3(3.4f, 1.8f, 0.16f), white);
        EnvBuild.Ball(p, "Ball", new Vector3(0.35f, 0.5f, 0.2f), 0.85f, white);

        // sun through the opening
        EnvBuild.Spot(p, "Sun", new Vector3(2.6f, 3.0f, 1.8f), new Vector3(46f, -140f, 0f),
                      EnvTheme.Kelvin(3400f), 18f, 9f, 60f, true);
        // the bounce itself - a dim red point where the wall would be throwing light back
        EnvBuild.Point(p, "Bounce", new Vector3(-1.0f, 0.55f, 0.2f),
                       EnvTheme.Hex("FF6A55"), 2.6f, 3.2f);

        // probe markers, because probes are how that bounce reaches anything that moves
        var probe = EnvTheme.Emissive(EnvTheme.Hex("FFD166"), 1.6f);
        for (int i = 0; i < 4; i++)
            EnvBuild.Ball(p, "Probe", new Vector3(-1.0f + i * 0.7f, 1.65f, 0.7f), 0.13f, probe);
    }

    // =====================================================================
    // 8 - Depth through fog
    // =====================================================================
    static void DepthPosts(Transform p)
    {
        var post = EnvTheme.Lit(EnvTheme.Hex("4A5568"), 0.15f);
        var haze = EnvTheme.Hex("BFD0DE");

        for (int i = 0; i < 6; i++)
        {
            float z = -0.4f - i * 0.85f;
            EnvBuild.Box(p, "Post " + i, new Vector3(-1.6f + i * 0.62f, 0.65f, z),
                         new Vector3(0.22f, 1.3f, 0.22f), post);
            // a fog sheet between each pair - the posts get paler with no change to their material
            EnvBuild.Card(p, "Haze", new Vector3(0f, 0.9f, z + 0.42f), Vector3.zero,
                          new Vector2(6f, 2.6f), EnvTheme.Translucent(haze, 0.085f));
        }
        EnvDiorama.Dust(p, new Vector3(0f, 1.1f, -2.2f), 4.5f, 2.2f,
                        EnvTheme.Kelvin(4200f), 16, 0.035f);
    }

    // =====================================================================
    // 9 - Set dressing
    // =====================================================================
    static void SetDressing(Transform p)
    {
        var wood = EnvTheme.Lit(EnvTheme.Wood, 0.28f);
        var woodDark = EnvTheme.Lit(EnvTheme.Hex("5A3E27"), 0.22f);
        var stone = EnvTheme.Lit(EnvTheme.StoneDark, 0.16f);
        var grass = EnvTheme.Lit(EnvTheme.Grass, 0.10f);

        EnvBuild.Box(p, "Ground", new Vector3(0f, 0.03f, 0f), new Vector3(3.6f, 0.06f, 2.4f), stone);
        EnvBuild.Box(p, "Wall", new Vector3(0f, 0.75f, -1.1f), new Vector3(3.6f, 1.5f, 0.16f), stone);

        // clustered against the wall, none of them square on - Chapter 31's rules 2, 3 and 4
        var rng = new System.Random(91);
        var crates = new[]
        {
            new Vector3(-1.15f, 0.28f, -0.72f), new Vector3(-0.72f, 0.28f, -0.85f),
            new Vector3(-0.95f, 0.82f, -0.78f), new Vector3(1.25f, 0.24f, -0.80f),
        };
        for (int i = 0; i < crates.Length; i++)
        {
            float s = 0.44f + (float)rng.NextDouble() * 0.16f;
            var c = EnvBuild.Box(p, "Crate", crates[i], new Vector3(s, s, s),
                                 i % 2 == 0 ? wood : woodDark);
            c.transform.localEulerAngles = new Vector3(0f, (float)rng.NextDouble() * 40f - 20f, 0f);
        }
        var barrel = EnvBuild.Cyl(p, "Barrel", new Vector3(0.35f, 0.34f, -0.8f),
                                  new Vector3(0.42f, 0.34f, 0.42f), woodDark);
        barrel.transform.localEulerAngles = new Vector3(4f, 0f, 6f);

        // grass at the base of the wall, thicker in the corners
        for (int i = 0; i < 22; i++)
        {
            float x = -1.75f + (float)rng.NextDouble() * 3.5f;
            float edge = 1f - Mathf.Abs(x) / 1.8f;
            if (rng.NextDouble() < edge * 0.5f) continue;          // thinner in the middle
            float h = 0.13f + (float)rng.NextDouble() * 0.2f;
            var b = EnvBuild.Box(p, "Grass",
                new Vector3(x, h * 0.5f, -1.0f + (float)rng.NextDouble() * 0.24f),
                new Vector3(0.05f, h, 0.05f), grass);
            b.transform.localEulerAngles = new Vector3(0f, (float)rng.NextDouble() * 360f, 0f);
            EnvBuild.NoShadow(b);
        }
        EnvBuild.Rubble(p, "Debris", new Vector3(0.9f, 0.06f, 0.2f), 1.0f, 8, stone, 44);
        EnvBuild.Spot(p, "Key", new Vector3(-2.2f, 2.8f, 2.0f), new Vector3(48f, 138f, 0f),
                      EnvTheme.Kelvin(3200f), 14f, 8f, 62f, true);
    }

    // =====================================================================
    // 10 - Teal and orange
    // =====================================================================
    static void TealAndOrange(Transform p)
    {
        var cool = EnvTheme.Emissive(EnvTheme.Hex("2C4A5C"), 1.5f);
        var mid = EnvTheme.Emissive(EnvTheme.Hex("8E8A83"), 1.4f);
        var warm = EnvTheme.Emissive(EnvTheme.Hex("D8965A"), 2.0f);

        EnvBuild.Box(p, "Shadows", new Vector3(-1.25f, 1.15f, 0f), new Vector3(1.15f, 1.5f, 0.14f), cool);
        EnvBuild.Box(p, "Midtones", new Vector3(0f, 1.15f, 0f), new Vector3(1.15f, 1.5f, 0.14f), mid);
        EnvBuild.Box(p, "Highlights", new Vector3(1.25f, 1.15f, 0f), new Vector3(1.15f, 1.5f, 0.14f), warm);

        EnvBuild.WorldLabel(p, "SMH", "HIGHLIGHTS           MIDTONES            SHADOWS",
            new Vector3(0f, 0.30f, 0.1f), new Vector3(0f, 180f, 0f), 4.4f, 0.34f, 26,
            EnvTheme.Hex("97A6BE"), TextAnchor.UpperCenter, FontStyle.Bold);

        // the same head-height sphere lit by both, which is the reason the recipe works
        EnvBuild.Ball(p, "Subject", new Vector3(0f, 2.35f, 0.1f), 0.72f,
                      EnvTheme.Lit(EnvTheme.Hex("C8B49E"), 0.25f));
        EnvBuild.Point(p, "Warm rim", new Vector3(1.1f, 2.7f, 0.9f), EnvTheme.Hex("FFB454"), 5f, 2.6f);
        EnvBuild.Point(p, "Cool rim", new Vector3(-1.1f, 2.5f, -0.7f), EnvTheme.Hex("58B6FF"), 4f, 2.6f);
    }
}
