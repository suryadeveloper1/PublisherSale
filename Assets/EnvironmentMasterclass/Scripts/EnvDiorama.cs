using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One small ruin that can be shown at any stage of the pipeline.
///
/// Every station in the gallery shows the same geometry - only the stage differs.
/// That is the whole teaching device: the shape never improves, and yet the ruin
/// at station 10 looks nothing like the one at station 1.
///
/// It is built once, complete, and then <see cref="SetStage"/> takes things away
/// again. That way the hero stage can walk the ten steps live without rebuilding.
/// </summary>
public class EnvDiorama : MonoBehaviour
{
    [Range(1, 10)] public int Stage = 10;

    // What has arrived by each stage - the running total of the walk.
    public static bool HasTextures(int s) { return s >= 6; }
    public static bool HasKeyLight(int s) { return s >= 3; }
    public static bool HasFill(int s) { return s >= 4; }
    public static bool HasBounce(int s) { return s >= 7; }
    public static bool HasAir(int s) { return s >= 8; }
    public static bool HasDetail(int s) { return s >= 9; }
    public static bool HasRim(int s) { return s >= 10; }

    [HideInInspector] public GameObject AirGroup;
    [HideInInspector] public GameObject DetailGroup;
    [HideInInspector] public Light KeyLight, FillLight, BounceLight, RimLight;

    // Renderers that have both a greybox and a finished material, so step 6 has
    // something visible to do.
    [HideInInspector] public Renderer[] Swap;
    [HideInInspector] public Material[] GreyMaterial;
    [HideInInspector] public Material[] FinalMaterial;

    readonly List<Renderer> _swap = new List<Renderer>();
    readonly List<Material> _grey = new List<Material>();
    readonly List<Material> _final = new List<Material>();

    // ==========================================================================
    public static GameObject Build(Transform parent, string name, int stage, float scale,
                                   Color accent, int seed, bool withLights = true)
    {
        var root = EnvBuild.Empty(parent, name);
        root.transform.localScale = Vector3.one * scale;
        var d = root.AddComponent<EnvDiorama>();
        d.Compose(accent, seed, withLights, scale);
        d.SetStage(stage);
        return root;
    }

    void Compose(Color accent, int seed, bool withLights, float scale)
    {
        var t = transform;

        // Light range is in world units and ignores the transform's scale, and
        // brightness falls off with the square of distance. So both have to be
        // scaled by hand, or the hero ruin ends up lit for a model half its size.
        float lightRange = Mathf.Max(0.2f, scale);
        float lightPower = lightRange * lightRange;

        // Finished materials, and the flat grey each one starts life as.
        var groundF = EnvTheme.Lit(EnvTheme.StoneDark, 0.22f);
        var stoneAF = EnvTheme.Lit(EnvTheme.Stone, 0.18f);
        var stoneBF = EnvTheme.Lit(EnvTheme.StoneDark, 0.14f);
        var woodF = EnvTheme.Lit(EnvTheme.Wood, 0.30f);
        var greyA = EnvTheme.Lit(EnvTheme.Greybox, 0.12f);
        var greyB = EnvTheme.Lit(EnvTheme.GreyboxAlt, 0.12f);

        // ---- ground -----------------------------------------------------------
        Reg(EnvBuild.Box(t, "Ground", new Vector3(0f, -0.08f, 0f),
                         new Vector3(4.4f, 0.16f, 4.4f), groundF), greyB, groundF);
        Reg(EnvBuild.Box(t, "Flagstone", new Vector3(-1.1f, 0.01f, 0.9f),
                         new Vector3(1.5f, 0.05f, 1.3f), stoneBF), greyA, stoneBF);
        Reg(EnvBuild.Box(t, "Flagstone", new Vector3(0.7f, 0.01f, 1.4f),
                         new Vector3(1.2f, 0.05f, 1.0f), stoneBF), greyA, stoneBF);

        // ---- back wall with a doorway -----------------------------------------
        var wall = EnvBuild.Empty(t, "Wall");
        wall.transform.localPosition = new Vector3(0f, 0f, -1.85f);
        RegTree(EnvBuild.BrickWall(wall.transform, "Left", new Vector3(-1.5f, 0f, 0f),
                                   1.7f, 2.5f, 0.42f, stoneAF, stoneBF, seed), greyA, greyB);
        RegTree(EnvBuild.BrickWall(wall.transform, "Right", new Vector3(1.55f, 0f, 0f),
                                   1.5f, 1.75f, 0.42f, stoneAF, stoneBF, seed + 7), greyA, greyB);
        RegTree(EnvBuild.BrickWall(wall.transform, "Lintel", new Vector3(0.15f, 2.5f, 0f),
                                   2.6f, 0.34f, 0.42f, stoneAF, stoneBF, seed + 13), greyA, greyB);

        // ---- the arch, which is what the light comes through -------------------
        var arch = EnvBuild.Empty(t, "Arch");
        arch.transform.localPosition = new Vector3(0.35f, 0f, 0.6f);
        Reg(EnvBuild.Cyl(arch.transform, "Column L", new Vector3(-0.95f, 1.05f, 0f),
                         new Vector3(0.3f, 1.05f, 0.3f), stoneAF), greyA, stoneAF);
        Reg(EnvBuild.Cyl(arch.transform, "Column R", new Vector3(0.95f, 1.05f, 0f),
                         new Vector3(0.3f, 1.05f, 0.3f), stoneAF), greyA, stoneAF);
        Reg(EnvBuild.Box(arch.transform, "Capital L", new Vector3(-0.95f, 2.16f, 0f),
                         new Vector3(0.44f, 0.14f, 0.44f), stoneBF), greyB, stoneBF);
        Reg(EnvBuild.Box(arch.transform, "Capital R", new Vector3(0.95f, 2.16f, 0f),
                         new Vector3(0.44f, 0.14f, 0.44f), stoneBF), greyB, stoneBF);
        Reg(EnvBuild.Box(arch.transform, "Lintel", new Vector3(0f, 2.35f, 0f),
                         new Vector3(2.5f, 0.24f, 0.5f), stoneAF), greyA, stoneAF);
        Reg(EnvBuild.Box(arch.transform, "Cornice", new Vector3(0f, 2.52f, 0f),
                         new Vector3(2.7f, 0.12f, 0.6f), stoneBF), greyB, stoneBF);

        // ---- a fallen column, because ruins are made of what fell ---------------
        var fallen = EnvBuild.Empty(t, "Fallen Column");
        fallen.transform.localPosition = new Vector3(-1.5f, 0.18f, 1.35f);
        fallen.transform.localEulerAngles = new Vector3(0f, 24f, 90f);
        for (int i = 0; i < 3; i++)
        {
            var fin = i % 2 == 0 ? stoneAF : stoneBF;
            Reg(EnvBuild.Cyl(fallen.transform, "Drum", new Vector3(0f, i * 0.62f - 0.2f, 0f),
                             new Vector3(0.3f, 0.28f, 0.3f), fin), i % 2 == 0 ? greyA : greyB, fin);
        }

        // ---- a leaning beam ------------------------------------------------------
        var beam = EnvBuild.Box(t, "Beam", new Vector3(1.55f, 0.85f, -0.55f),
                                new Vector3(0.16f, 2.3f, 0.16f), woodF);
        beam.transform.localEulerAngles = new Vector3(14f, 18f, 26f);
        Reg(beam, greyA, woodF);

        RegTree(EnvBuild.Rubble(t, "Rubble", new Vector3(0.2f, 0f, 0.2f), 1.9f, 11, stoneBF, seed + 3),
                greyB, greyB);

        // ---- lights --------------------------------------------------------------
        // Chapter 9's warm key against cool fill, arriving one step at a time.
        if (withLights)
        {
            KeyLight = EnvBuild.Spot(t, "Key (sun)", new Vector3(-3.4f, 5.2f, 3.0f),
                new Vector3(46f, 132f, 0f), EnvTheme.Kelvin(3100f), 130f * lightPower, 17f * lightRange, 58f, true);
            KeyLight.shadowStrength = 0.9f;

            // No shadow on the fill: a fill light that casts shadows is not a fill light.
            FillLight = EnvBuild.Point(t, "Fill (sky)", new Vector3(2.8f, 3.0f, 2.4f),
                EnvTheme.Kelvin(8800f), 34f * lightPower, 11f * lightRange);

            // Standing in for light bounced off the warm floor - what baking gives you.
            BounceLight = EnvBuild.Point(t, "Bounce (GI)", new Vector3(-0.4f, 0.45f, 1.2f),
                EnvTheme.Kelvin(2600f), 9f * lightPower, 6.5f * lightRange);

            RimLight = EnvBuild.Spot(t, "Rim", new Vector3(1.2f, 3.4f, -4.2f),
                new Vector3(34f, -12f, 0f), accent, 60f * lightPower, 13f * lightRange, 70f);
        }

        // ---- air: fog cards and dust ----------------------------------------------
        AirGroup = EnvBuild.Empty(t, "Air");
        // URP has no volumetric fog, so mist is a stack of very faint cards - exactly
        // the workaround Chapter 16 describes.
        for (int i = 0; i < 3; i++)
        {
            EnvBuild.Card(AirGroup.transform, "Fog Card",
                new Vector3(0f, 0.28f + i * 0.30f, 0.1f), new Vector3(90f, 0f, 0f),
                new Vector2(4.6f, 4.6f), EnvTheme.Translucent(EnvTheme.Hex("BFD0DE"), 0.045f));
        }
        Dust(AirGroup.transform, new Vector3(0f, 1.4f, 0.3f), 3.6f, 2.6f,
             EnvTheme.Kelvin(3400f), 22, 0.030f);

        // ---- detail pass ------------------------------------------------------------
        DetailGroup = EnvBuild.Empty(t, "Detail");
        var grassMat = EnvTheme.Lit(EnvTheme.Grass, 0.10f);
        var rng = new System.Random(seed + 21);

        // Chapter 28: grass grows where things meet, not out in the open.
        GrassLine(DetailGroup.transform, grassMat, new Vector3(-1.5f, 0f, -1.55f),
                  new Vector3(1.7f, 0f, -1.55f), 9, rng);
        GrassLine(DetailGroup.transform, grassMat, new Vector3(-2.05f, 0f, -1.4f),
                  new Vector3(-2.05f, 0f, 1.6f), 7, rng);
        GrassLine(DetailGroup.transform, grassMat, new Vector3(-0.7f, 0f, 0.62f),
                  new Vector3(1.4f, 0f, 0.62f), 5, rng);

        // Chapter 31: stains and cracks, laid flat and always with soft edges.
        var stain = EnvTheme.Translucent(EnvTheme.Hex("0E1116"), 0.32f);
        for (int i = 0; i < 5; i++)
        {
            float a = (float)rng.NextDouble() * 360f;
            float r = 0.5f + (float)rng.NextDouble() * 1.5f;
            float s = 0.5f + (float)rng.NextDouble() * 0.9f;
            EnvBuild.Card(DetailGroup.transform, "Decal",
                new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * r, 0.035f, Mathf.Sin(a * Mathf.Deg2Rad) * r),
                new Vector3(90f, a, 0f), new Vector2(s, s * 0.8f), stain);
        }

        Swap = _swap.ToArray();
        GreyMaterial = _grey.ToArray();
        FinalMaterial = _final.ToArray();
    }

    // ---- stage control ----------------------------------------------------------
    public void SetStage(int stage)
    {
        Stage = Mathf.Clamp(stage, 1, 10);
        int s = Stage;

        bool tex = HasTextures(s);
        if (Swap != null)
        {
            for (int i = 0; i < Swap.Length; i++)
            {
                if (Swap[i] == null) continue;
                Swap[i].sharedMaterial = tex ? FinalMaterial[i] : GreyMaterial[i];
            }
        }

        if (KeyLight != null) KeyLight.gameObject.SetActive(HasKeyLight(s));
        if (FillLight != null) FillLight.gameObject.SetActive(HasFill(s));
        if (BounceLight != null) BounceLight.gameObject.SetActive(HasBounce(s));
        if (RimLight != null) RimLight.gameObject.SetActive(HasRim(s));

        if (AirGroup != null) AirGroup.SetActive(HasAir(s));
        if (DetailGroup != null) DetailGroup.SetActive(HasDetail(s));
    }

    // ---- helpers -------------------------------------------------------------------
    void Reg(GameObject go, Material grey, Material final)
    {
        var r = go.GetComponent<Renderer>();
        if (r == null) return;
        _swap.Add(r); _grey.Add(grey); _final.Add(final);
    }

    void RegTree(GameObject root, Material greyA, Material greyB)
    {
        var rs = root.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < rs.Length; i++)
        {
            _swap.Add(rs[i]);
            _grey.Add(i % 3 == 0 ? greyB : greyA);
            _final.Add(rs[i].sharedMaterial);
        }
    }

    static void GrassLine(Transform parent, Material mat, Vector3 a, Vector3 b,
                          int count, System.Random rng)
    {
        for (int i = 0; i < count; i++)
        {
            float t = (i + (float)rng.NextDouble() * 0.6f) / count;
            Vector3 p = Vector3.Lerp(a, b, t);
            p.x += (float)rng.NextDouble() * 0.22f - 0.11f;
            p.z += (float)rng.NextDouble() * 0.22f - 0.11f;

            float h = 0.16f + (float)rng.NextDouble() * 0.22f;
            var blade = EnvBuild.Box(parent, "Grass", p + new Vector3(0f, h * 0.5f, 0f),
                                     new Vector3(0.05f, h, 0.05f), mat);
            blade.transform.localEulerAngles = new Vector3(
                (float)rng.NextDouble() * 18f - 9f,
                (float)rng.NextDouble() * 360f,
                (float)rng.NextDouble() * 18f - 9f);
            EnvBuild.NoShadow(blade);
        }
    }

    /// <summary>
    /// Slow, sparse motes. Chapter 30's rule is that twenty of these beat five
    /// hundred, and that what you are really doing is making the light visible.
    /// </summary>
    public static ParticleSystem Dust(Transform parent, Vector3 pos, float radius, float height,
                                      Color colour, int rate, float size)
    {
        var go = EnvBuild.Empty(parent, "Dust");
        go.transform.localPosition = pos;

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(9f, 17f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.09f);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size * 1.8f);
        main.startColor = new ParticleSystem.MinMaxGradient(EnvTheme.WithAlpha(colour, 0.5f));
        main.gravityModifier = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = Mathf.Max(8, rate * 18);
        main.playOnAwake = true;
        main.prewarm = true;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(radius, height, radius);

        var noise = ps.noise;                       // without turbulence it reads as fake
        noise.enabled = true;
        noise.strength = 0.10f;
        noise.frequency = 0.13f;
        noise.scrollSpeed = 0.05f;

        var col = ps.colorOverLifetime;             // fade in and out, never pop
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[]
            {
                new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.22f),
                new GradientAlphaKey(1f, 0.78f), new GradientAlphaKey(0f, 1f),
            });
        col.color = new ParticleSystem.MinMaxGradient(grad);

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sharedMaterial = EnvTheme.ParticleAdditive(colour, 1f);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.sortingFudge = -4f;
        return ps;
    }
}
