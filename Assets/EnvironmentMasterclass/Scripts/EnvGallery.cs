using System.Collections.Generic;
using UnityEngine;

/// <summary>Where the camera stands to look at one station, and what it is looking at.</summary>
public class EnvStop
{
    public int Step;                  // 0 = the entrance, 1..10 = stations, 11 = the hero stage
    public string Name;
    public Vector3 CamPos;
    public Vector3 LookAt;
    public Transform Root;
}

/// <summary>
/// Builds the hall, the ten stations and the hero stage.
///
/// Layout: one long gallery running down +Z. Stations alternate left and right of
/// a central walkway so the eye has somewhere to go, and the whole thing points at
/// a bright window at the far end - you literally walk towards the light.
/// </summary>
public static class EnvGallery
{
    public const float FirstStation = 8f;
    public const float Spacing = 11f;
    public const float StationOffsetX = 8.6f;
    public const float HallHalfWidth = 17f;
    public const float HeroZ = 126f;
    public const float HallEndZ = 143f;
    public const float HallStartZ = -14f;
    public const float CeilingY = 9.5f;

    public static float StationZ(int step) { return FirstStation + (step - 1) * Spacing; }
    public static float StationX(int step) { return (step % 2 == 1) ? -StationOffsetX : StationOffsetX; }

    /// <summary>
    /// The camera pose for a stop, worked out from the layout constants alone.
    ///
    /// It deliberately depends on nothing in the scene, so a scene that was saved
    /// to disk can rebuild its own stop list at play time without having to find
    /// and trust a pile of objects by name.
    /// </summary>
    public static EnvStop StopFor(int step)
    {
        if (step <= 0)
        {
            return new EnvStop
            {
                Step = 0,
                Name = "SETUP",
                CamPos = new Vector3(0f, 1.7f, -11f),
                LookAt = new Vector3(0f, 3.0f, -3f),
            };
        }

        if (step > EnvContent.Steps.Length)
        {
            return new EnvStop
            {
                Step = 11,
                Name = "LIVE DEMO",
                CamPos = new Vector3(0f, 2.4f, HeroZ - 15.5f),
                LookAt = new Vector3(0f, 3.0f, HeroZ + 0.5f),
            };
        }

        float z = StationZ(step);
        float x = StationX(step);
        bool left = x < 0f;
        return new EnvStop
        {
            Step = step,
            Name = EnvContent.Steps[step - 1].Name,
            // stand on the walkway, a little short of the station, looking across at it
            CamPos = new Vector3(left ? 1.3f : -1.3f, 1.75f, z - 6.2f),
            LookAt = new Vector3(x * 0.72f, 2.4f, z + 0.4f),
        };
    }

    /// <summary>Every stop, in walking order: setup, the ten stations, the live demo.</summary>
    public static List<EnvStop> AllStops()
    {
        var list = new List<EnvStop> { StopFor(0) };
        for (int i = 1; i <= EnvContent.Steps.Length; i++) list.Add(StopFor(i));
        list.Add(StopFor(EnvContent.Steps.Length + 1));
        return list;
    }

    public static List<EnvStop> Build(Transform root, out EnvHeroStage hero)
    {
        var stops = AllStops();

        BuildHall(root);
        stops[0].Root = BuildEntrance(root);

        var stationsRoot = EnvBuild.Empty(root, "---STATIONS---").transform;
        foreach (var step in EnvContent.Steps)
            stops[step.Index].Root = BuildStation(stationsRoot, step);

        hero = EnvHeroStage.Build(root);
        stops[stops.Count - 1].Root = hero.transform;
        return stops;
    }

    // =====================================================================
    // The hall
    // =====================================================================
    static void BuildHall(Transform root)
    {
        var hall = EnvBuild.Empty(root, "---HALL---").transform;

        var floorMat = EnvTheme.Lit(EnvTheme.HallFloor, 0.42f);   // slightly polished: it returns the lights
        var walkMat = EnvTheme.Lit(EnvTheme.Walkway, 0.55f);
        var wallMat = EnvTheme.Lit(EnvTheme.HallWall, 0.12f);
        var trimMat = EnvTheme.Lit(EnvTheme.HallTrim, 0.30f);

        float len = HallEndZ - HallStartZ;
        float midZ = (HallEndZ + HallStartZ) * 0.5f;

        EnvBuild.Box(hall, "Floor", new Vector3(0f, -0.25f, midZ),
                     new Vector3(HallHalfWidth * 2f, 0.5f, len), floorMat);

        // The walkway. Darker and glossier than the floor, so the reflected strip
        // of the ceiling lights draws the eye down the hall on its own.
        EnvBuild.Box(hall, "Walkway", new Vector3(0f, 0.015f, midZ),
                     new Vector3(5.2f, 0.06f, len), walkMat);
        EnvBuild.Box(hall, "Walk Edge L", new Vector3(-2.62f, 0.04f, midZ),
                     new Vector3(0.1f, 0.08f, len), trimMat);
        EnvBuild.Box(hall, "Walk Edge R", new Vector3(2.62f, 0.04f, midZ),
                     new Vector3(0.1f, 0.08f, len), trimMat);

        // Chevrons pointing the way. The order of the walk is the whole lesson,
        // so the floor is allowed to say so.
        var chevMat = EnvTheme.Emissive(EnvTheme.Hex("39506B"), 1.1f);
        for (float z = HallStartZ + 6f; z < HeroZ - 4f; z += 3.6f)
        {
            var c = EnvBuild.Empty(hall, "Chevron");
            c.transform.localPosition = new Vector3(0f, 0.06f, z);
            var a = EnvBuild.Box(c.transform, "A", new Vector3(-0.34f, 0f, 0f),
                                 new Vector3(1.0f, 0.03f, 0.16f), chevMat);
            var b = EnvBuild.Box(c.transform, "B", new Vector3(0.34f, 0f, 0f),
                                 new Vector3(1.0f, 0.03f, 0.16f), chevMat);
            a.transform.localEulerAngles = new Vector3(0f, -32f, 0f);
            b.transform.localEulerAngles = new Vector3(0f, 32f, 0f);
            EnvBuild.NoShadow(a); EnvBuild.NoShadow(b);
        }

        // Side walls and a ceiling, to keep the light contained. A hall with no
        // ceiling has nothing for the light to fall out of.
        for (int s = -1; s <= 1; s += 2)
        {
            EnvBuild.Box(hall, "Wall", new Vector3(HallHalfWidth * s, 5f, midZ),
                         new Vector3(0.8f, 11f, len), wallMat);
            EnvBuild.Box(hall, "Wall Base", new Vector3((HallHalfWidth - 0.5f) * s, 0.35f, midZ),
                         new Vector3(0.5f, 0.7f, len), trimMat);
        }
        EnvBuild.Box(hall, "Ceiling", new Vector3(0f, CeilingY + 0.4f, midZ),
                     new Vector3(HallHalfWidth * 2f, 0.8f, len), wallMat);
        EnvBuild.Box(hall, "Back Wall", new Vector3(0f, 5f, HallStartZ - 0.4f),
                     new Vector3(HallHalfWidth * 2f, 11f, 0.8f), wallMat);

        // Columns down both sides, between the stations.
        for (float z = HallStartZ + 4f; z < HallEndZ - 3f; z += Spacing * 0.5f)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                float x = (HallHalfWidth - 1.6f) * s;
                EnvBuild.Box(hall, "Column", new Vector3(x, 4.6f, z),
                             new Vector3(1.0f, 9.2f, 1.0f), wallMat);
                EnvBuild.Box(hall, "Column Cap", new Vector3(x, 9.25f, z),
                             new Vector3(1.3f, 0.3f, 1.3f), trimMat);
                EnvBuild.Box(hall, "Column Base", new Vector3(x, 0.2f, z),
                             new Vector3(1.3f, 0.4f, 1.3f), trimMat);
            }
        }

        // Ceiling strips. Emissive geometry standing in for lights, which is exactly
        // the trick Chapter 17 recommends - free, and it bakes.
        var stripMat = EnvTheme.Emissive(EnvTheme.Hex("BFD4E8"), 1.5f);
        for (int s = -1; s <= 1; s += 2)
        {
            EnvBuild.Box(hall, "Ceiling Strip", new Vector3(7.5f * s, CeilingY - 0.05f, midZ),
                         new Vector3(0.5f, 0.1f, len - 6f), stripMat);
        }

        // Real lights along the hall. Emissive geometry looks like a light but does
        // not light anything until you bake, so the ceiling gets actual lamps too -
        // one pair every half-station, kept cheap by never casting a shadow.
        for (float z = HallStartZ + 5f; z < HeroZ + 4f; z += Spacing * 0.5f)
        {
            EnvBuild.Point(hall, "Hall Fill", new Vector3(0f, 6.6f, z),
                           EnvTheme.Kelvin(6000f), 45f, 30f);
            for (int s = -1; s <= 1; s += 2)
                EnvBuild.Point(hall, "Strip Lamp", new Vector3(7.5f * s, CeilingY - 0.6f, z),
                               EnvTheme.Kelvin(6600f), 50f, 20f);
        }

        BuildWindow(hall);

        // The sun, arriving through that window. Its position is meaningless and its
        // rotation is everything - which is the single most useful thing to know
        // about a Directional Light (Chapter 6).
        var sunGo = EnvBuild.Empty(hall, "Sun (Directional)");
        sunGo.transform.localPosition = new Vector3(0f, 8f, HallEndZ - 8f);
        sunGo.transform.localEulerAngles = new Vector3(24f, 182f, 0f);
        var sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = EnvTheme.Kelvin(3200f);      // low evening sun, warm
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        sun.shadowBias = 0.05f;
        sun.shadowNormalBias = 0.5f;
        RenderSettings.sun = sun;
    }

    /// <summary>
    /// The window at the far end. It is the brightest thing in the scene, which
    /// makes it the focal point from anywhere in the hall.
    /// </summary>
    static void BuildWindow(Transform hall)
    {
        var wallMat = EnvTheme.Lit(EnvTheme.HallWall, 0.12f);
        var trimMat = EnvTheme.Lit(EnvTheme.HallTrim, 0.3f);
        var skyMat = EnvTheme.Emissive(EnvTheme.Hex("FFC98A"), 3.4f);

        float z = HallEndZ;
        // wall around the opening
        EnvBuild.Box(hall, "End Wall L", new Vector3(-11.5f, 5f, z), new Vector3(11f, 11f, 0.8f), wallMat);
        EnvBuild.Box(hall, "End Wall R", new Vector3(11.5f, 5f, z), new Vector3(11f, 11f, 0.8f), wallMat);
        EnvBuild.Box(hall, "End Wall Top", new Vector3(0f, 8.6f, z), new Vector3(23f, 3.8f, 0.8f), wallMat);
        EnvBuild.Box(hall, "End Wall Sill", new Vector3(0f, 0.6f, z), new Vector3(23f, 1.2f, 0.8f), trimMat);

        // the bright opening itself
        EnvBuild.Box(hall, "Window", new Vector3(0f, 4.0f, z + 0.15f), new Vector3(12f, 6.0f, 0.2f), skyMat);

        // mullions, so the light lands in bands on the floor
        for (int i = -2; i <= 2; i++)
            EnvBuild.Box(hall, "Mullion", new Vector3(i * 2.4f, 4.0f, z - 0.15f),
                         new Vector3(0.28f, 6.0f, 0.3f), trimMat);
        EnvBuild.Box(hall, "Transom", new Vector3(0f, 4.0f, z - 0.15f),
                     new Vector3(12f, 0.28f, 0.3f), trimMat);
    }

    // =====================================================================
    // The entrance - step zero
    // =====================================================================
    static Transform BuildEntrance(Transform root)
    {
        var gate = EnvBuild.Empty(root, "---ENTRANCE (Step 0 - Setup)---").transform;
        gate.localPosition = new Vector3(0f, 0f, -3f);

        var trim = EnvTheme.Lit(EnvTheme.HallTrim, 0.3f);
        var accent = EnvTheme.Hex("FFB454");

        EnvBuild.Box(gate, "Post L", new Vector3(-6.4f, 3.0f, 0f), new Vector3(0.7f, 6.0f, 0.7f), trim);
        EnvBuild.Box(gate, "Post R", new Vector3(6.4f, 3.0f, 0f), new Vector3(0.7f, 6.0f, 0.7f), trim);
        EnvBuild.Box(gate, "Beam", new Vector3(0f, 6.15f, 0f), new Vector3(13.5f, 0.6f, 0.9f), trim);
        EnvBuild.Box(gate, "Beam Light", new Vector3(0f, 5.8f, 0.35f), new Vector3(13.0f, 0.12f, 0.12f),
                     EnvTheme.Emissive(accent, 2.2f));

        EnvBuild.WorldLabel(gate, "Gate Title",
            "<b>BEFORE STEP ONE</b>\nRead live from this project. Green is set, red is not, amber could not be read.",
            new Vector3(0f, 5.0f, 0.5f), Vector3.zero, 12f, 1.4f, 34,
            EnvTheme.Hex("EEF2F8"), TextAnchor.UpperCenter);

        // Four plates, one per setup check. EnvHealth colours them in from the
        // project's real settings once the scene runs.
        var health = gate.gameObject.AddComponent<EnvHealth>();
        var plates = new EnvHealth.Plate[EnvContent.SetupChecks.Length];
        int n = EnvContent.SetupChecks.Length;
        for (int i = 0; i < n; i++)
        {
            float x = (i - (n - 1) * 0.5f) * 2.45f;
            var body = EnvBuild.Box(gate, "Check Plate", new Vector3(x, 1.75f, 0f),
                                    new Vector3(2.0f, 1.1f, 0.22f), EnvTheme.Lit(EnvTheme.Hex("11141B"), 0.2f));
            var lamp = EnvBuild.Box(gate, "Check Lamp", new Vector3(x, 1.34f, 0.13f),
                                    new Vector3(1.8f, 0.22f, 0.16f), EnvTheme.Emissive(Color.grey, 1f));
            // Above the plate, not on it - the plate is a lamp housing, not a sign.
            var label = EnvBuild.WorldLabel(gate, "Check Label", EnvContent.SetupChecks[i],
                                            new Vector3(x, 3.25f, 0.2f), Vector3.zero,
                                            2.3f, 1.2f, 30, EnvTheme.Hex("DCE5F0"), TextAnchor.UpperCenter);
            plates[i] = new EnvHealth.Plate { Body = body, Lamp = lamp, Label = label, Index = i };
        }
        health.Plates = plates;

        EnvBuild.Spot(gate, "Gate Key", new Vector3(0f, 8.5f, -7f), new Vector3(46f, 0f, 0f),
                      EnvTheme.Kelvin(4400f), 150f, 28f, 72f);
        EnvBuild.Point(gate, "Gate Fill", new Vector3(0f, 3.4f, -3.5f),
                       EnvTheme.Kelvin(6400f), 24f, 16f);

        return gate;
    }

    // =====================================================================
    // One station
    // =====================================================================
    static Transform BuildStation(Transform parent, EnvStep step)
    {
        float z = StationZ(step.Index);
        float x = StationX(step.Index);
        bool left = x < 0f;
        // Turn the station to face the walkway. With this sign, local +Z points away
        // from the walkway (where the backdrop goes) and local -Z points at the viewer.
        float facing = left ? -90f : 90f;

        var root = EnvBuild.Empty(parent, string.Format("Station {0:00} - {1}", step.Index, step.Name));
        root.transform.localPosition = new Vector3(x, 0f, z);
        root.transform.localEulerAngles = new Vector3(0f, facing, 0f);

        var t = root.transform;
        var plinthMat = EnvTheme.Lit(EnvTheme.Plinth, 0.25f);
        var trimMat = EnvTheme.Lit(EnvTheme.HallTrim, 0.35f);
        var accentEmit = EnvTheme.Emissive(step.Accent, 2.4f);

        // ---- plinth -------------------------------------------------------
        // Local +X now points down the hall, local -Z points at the walkway.
        EnvBuild.Box(t, "Plinth", new Vector3(0f, 0.2f, -0.4f), new Vector3(9.6f, 0.4f, 7.6f), plinthMat);
        EnvBuild.Box(t, "Plinth Trim", new Vector3(0f, 0.42f, -0.4f), new Vector3(9.8f, 0.06f, 7.8f), trimMat);
        EnvBuild.Box(t, "Accent Line", new Vector3(0f, 0.30f, -4.24f),
                     new Vector3(9.6f, 0.10f, 0.10f), accentEmit);

        // ---- backdrop -----------------------------------------------------
        EnvBuild.Box(t, "Backdrop", new Vector3(0f, 3.4f, 3.5f), new Vector3(10.4f, 6.8f, 0.3f),
                     EnvTheme.Lit(EnvTheme.HallWall, 0.1f));
        EnvBuild.Box(t, "Backdrop Glow", new Vector3(0f, 0.9f, 3.3f), new Vector3(10.0f, 0.12f, 0.1f),
                     EnvTheme.Emissive(step.Accent, 1.8f));

        // ---- the numeral, big enough to read from the other end of the hall
        // Text and numerals face the way the viewer is looking - along local +Z,
        // away from the walkway - because that is the side they read from.
        EnvBuild.Number(t, step.Index, new Vector3(-3.9f, 5.4f, 3.2f), 2.0f, 0.30f, accentEmit);

        // ---- titles -------------------------------------------------------
        EnvBuild.WorldLabel(t, "Name", "<b>" + step.Name + "</b>",
            new Vector3(0.9f, 6.1f, 3.15f), Vector3.zero, 6.4f, 1.0f, 62,
            step.Accent, TextAnchor.LowerLeft);
        EnvBuild.WorldLabel(t, "Headline", step.Headline,
            new Vector3(0.9f, 5.05f, 3.15f), Vector3.zero, 6.4f, 1.1f, 32,
            EnvTheme.Hex("C3CFE0"), TextAnchor.UpperLeft);
        EnvBuild.WorldLabel(t, "Chapters", step.Chapters,
            new Vector3(-3.9f, 3.9f, 3.15f), Vector3.zero, 3.0f, 0.5f, 26,
            EnvTheme.Hex("6E7A8E"), TextAnchor.UpperCenter);

        // ---- the ruin, built to this step's stage --------------------------
        var dio = EnvDiorama.Build(t, "Diorama", step.Index, 0.92f, step.Accent, 100 + step.Index * 17);
        dio.transform.localPosition = new Vector3(-2.6f, 0.4f, -0.2f);
        dio.transform.localEulerAngles = new Vector3(0f, 24f, 0f);

        // ---- the exhibit ---------------------------------------------------
        var pedestal = EnvBuild.Box(t, "Pedestal", new Vector3(3.0f, 0.85f, -0.2f),
                                    new Vector3(4.2f, 0.9f, 3.4f), plinthMat);
        EnvBuild.Box(t, "Pedestal Top", new Vector3(3.0f, 1.32f, -0.2f),
                     new Vector3(4.4f, 0.08f, 3.6f), trimMat);

        var exhibit = EnvStationProps.Build(t, step.Index, step.Accent);
        exhibit.transform.localPosition = new Vector3(3.0f, 1.36f, 0.35f);
        exhibit.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
        exhibit.transform.localScale = Vector3.one * 0.62f;

        EnvBuild.WorldLabel(t, "Caption", EnvStationProps.Caption(step.Index),
            new Vector3(3.0f, 1.02f, -2.02f), Vector3.zero, 4.6f, 1.0f, 21,
            EnvTheme.Hex("C6D2E2"), TextAnchor.UpperCenter);

        // ---- station lighting ------------------------------------------------
        // Two lights per station, and only the first casts shadows. Chapter 35's
        // first rule is that shadow casters are what actually cost you.
        EnvBuild.Spot(t, "Station Key", new Vector3(-2.4f, 7.6f, -3.2f), new Vector3(58f, 0f, 0f),
                      EnvTheme.Kelvin(4600f), 190f, 24f, 68f, step.Index >= 3);
        EnvBuild.Point(t, "Station Fill", new Vector3(1.0f, 4.4f, -1.6f),
                       EnvTheme.Kelvin(7200f), 38f, 14f);
        EnvBuild.Spot(t, "Accent Wash", new Vector3(3.0f, 6.8f, 2.6f),
                      new Vector3(56f, 180f, 0f), step.Accent, 70f, 16f, 78f);

        // A lamp on the exhibit itself, so the small things on the pedestal read.
        EnvBuild.Spot(t, "Exhibit Lamp", new Vector3(3.0f, 5.4f, -2.4f), new Vector3(66f, 0f, 0f),
                      EnvTheme.Kelvin(5000f), 95f, 14f, 60f);

        // a marker post at the walkway edge, so you can count them from a distance
        var post = EnvBuild.Empty(t, "Marker Post");
        post.transform.localPosition = new Vector3(0f, 0f, -5.6f);
        EnvBuild.Box(post.transform, "Post", new Vector3(0f, 1.1f, 0f), new Vector3(0.26f, 2.2f, 0.26f), trimMat);
        EnvBuild.Box(post.transform, "Head", new Vector3(0f, 2.3f, 0f), new Vector3(0.9f, 0.5f, 0.16f), plinthMat);
        EnvBuild.Number(post.transform, step.Index, new Vector3(0f, 2.3f, -0.12f), 0.34f, 0.055f, accentEmit);
        EnvBuild.Number(post.transform, step.Index, new Vector3(0f, 2.3f, 0.12f), 0.34f, 0.055f, accentEmit)
                .transform.localEulerAngles = new Vector3(0f, 180f, 0f);

        return root.transform;
    }
}
