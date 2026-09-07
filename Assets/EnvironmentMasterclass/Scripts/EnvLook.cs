using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The scene's global look: one Global Volume holding the starter stack from the
/// handbook, plus the ambient and fog settings that live on the scene itself.
///
/// It also knows how to strip that look back a step at a time, which is what the
/// hero stage's 0-10 demo drives. Level 10 is the finished scene; level 0 is a
/// blockout under flat light, and the whole point is how far apart those two are.
/// </summary>
public class EnvLook : MonoBehaviour
{
    public Volume GlobalVolume;
    public VolumeProfile Profile;

    Tonemapping _tonemap;
    Bloom _bloom;
    ColorAdjustments _colour;
    WhiteBalance _white;
    ShadowsMidtonesHighlights _smh;
    Vignette _vignette;
    FilmGrain _grain;

    public int Level { get; private set; }

    // ---- ambient palettes ---------------------------------------------------
    // Flat grey is what a scene looks like before anybody has made a decision.
    static readonly Color FlatSky = EnvTheme.Hex("6E7481");
    static readonly Color FlatEq = EnvTheme.Hex("6E7481");
    static readonly Color FlatGround = EnvTheme.Hex("6E7481");

    // Cool from above, warm from the floor - Chapter 15's gradient trick.
    static readonly Color MoodSky = EnvTheme.Hex("5B7796");
    static readonly Color MoodEq = EnvTheme.Hex("46506A");
    static readonly Color MoodGround = EnvTheme.Hex("6A5540");

    static readonly Color FogColour = EnvTheme.Hex("2A3547");

    public static EnvLook Build(Transform root)
    {
        var go = EnvBuild.Empty(root, "---LOOK (Global Volume)---");
        var look = go.AddComponent<EnvLook>();

        var volume = go.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 0f;
        volume.weight = 1f;

        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.name = "EnvironmentMasterclass_Look";
        volume.sharedProfile = profile;

        look.GlobalVolume = volume;
        look.Profile = profile;
        look.EnsureOverrides();
        look.Apply(10);

        if (EnvTheme.OnAssetCreated != null) EnvTheme.OnAssetCreated(profile, profile.name);
        return look;
    }

    void Awake() { EnsureOverrides(); }

    /// <summary>
    /// Finds the overrides on the profile, adding any that are missing.
    ///
    /// The references are looked up rather than serialised, so this still works
    /// after the scene has been saved and reopened - and it still works if you
    /// delete an override from the profile by hand, which you are welcome to do.
    /// </summary>
    public void EnsureOverrides()
    {
        if (Profile == null && GlobalVolume != null) Profile = GlobalVolume.sharedProfile;
        if (Profile == null) return;
        if (_tonemap != null && _bloom != null && _colour != null && _white != null
            && _smh != null && _vignette != null && _grain != null) return;

        // Order here mirrors the order the effects are actually applied in, which
        // is also the order the book recommends adding them.
        _tonemap = Get<Tonemapping>();
        _bloom = Get<Bloom>();
        _colour = Get<ColorAdjustments>();
        _white = Get<WhiteBalance>();
        _smh = Get<ShadowsMidtonesHighlights>();
        _vignette = Get<Vignette>();
        _grain = Get<FilmGrain>();

        _tonemap.mode.overrideState = true;

        _bloom.threshold.Override(1.0f);        // only genuinely bright things glow
        _bloom.intensity.Override(0.32f);
        _bloom.scatter.Override(0.72f);
        _bloom.tint.Override(EnvTheme.Hex("FFE8CC"));
        _bloom.highQualityFiltering.Override(true);

        _colour.postExposure.Override(0.25f);
        _colour.contrast.Override(14f);
        _colour.saturation.Override(4f);
        _colour.colorFilter.Override(EnvTheme.Hex("FFF3E6"));

        _white.temperature.Override(6f);
        _white.tint.Override(-2f);

        // Cool shadows, warm highlights. Two numbers, and the whole scene reads
        // as though somebody graded it.
        _smh.shadows.Override(new Vector4(0.86f, 0.96f, 1.18f, 0f));
        _smh.midtones.Override(new Vector4(1f, 1f, 1f, 0f));
        _smh.highlights.Override(new Vector4(1.14f, 1.02f, 0.86f, 0f));

        _vignette.intensity.Override(0.30f);
        _vignette.smoothness.Override(0.52f);
        _vignette.color.Override(EnvTheme.Hex("120E1A"));   // not black - it blends in

        _grain.intensity.Override(0.16f);                    // also hides banding
        _grain.response.Override(0.8f);
    }

    T Get<T>() where T : VolumeComponent
    {
        T found;
        if (Profile.TryGet(out found) && found != null) return found;

        // A profile that has lost an override to a bad save leaves a hole in the
        // list. TryGet misses it but Add still refuses, so clear the hole first.
        Profile.components.RemoveAll(c => c == null || c is T);
        return Profile.Add<T>(true);
    }

    /// <summary>
    /// Applies the look as it stands after <paramref name="level"/> steps of the walk.
    /// </summary>
    public void Apply(int level)
    {
        Level = Mathf.Clamp(level, 0, 10);
        int l = Level;

        // ---- ambient: flat and colourless until step 4 ------------------------
        RenderSettings.ambientMode = AmbientMode.Trilight;
        bool moodAmbient = l >= 4;
        RenderSettings.ambientSkyColor = moodAmbient ? MoodSky : FlatSky;
        RenderSettings.ambientEquatorColor = moodAmbient ? MoodEq : FlatEq;
        RenderSettings.ambientGroundColor = moodAmbient ? MoodGround : FlatGround;
        RenderSettings.ambientIntensity = moodAmbient ? 1.25f : 1.0f;
        RenderSettings.reflectionIntensity = moodAmbient ? 0.7f : 0.35f;

        // ---- fog: step 8 ------------------------------------------------------
        RenderSettings.fog = l >= 8;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = FogColour;
        RenderSettings.fogStartDistance = 22f;
        RenderSettings.fogEndDistance = 165f;

        EnsureOverrides();
        if (Profile == null || _tonemap == null) return;

        // ---- tonemapping: step 5 ------------------------------------------------
        _tonemap.active = true;
        _tonemap.mode.value = l >= 5 ? TonemappingMode.ACES : TonemappingMode.None;

        // ---- grading and lens effects: step 10 -----------------------------------
        bool graded = l >= 10;
        _bloom.active = graded;
        _white.active = graded;
        _smh.active = graded;
        _vignette.active = graded;
        _grain.active = graded;

        // Exposure is the one grading control that has to survive at every level -
        // without it, level 0 is simply too dark to look at.
        _colour.active = true;
        _colour.contrast.value = graded ? 14f : 0f;
        _colour.saturation.value = graded ? 4f : 0f;
        _colour.colorFilter.value = graded ? EnvTheme.Hex("FFF3E6") : Color.white;
        _colour.postExposure.value = l >= 5 ? 0.25f : 0.1f;
    }

    /// <summary>Sets the scene's baseline look, used once at build time.</summary>
    public static void ApplySceneDefaults()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = MoodSky;
        RenderSettings.ambientEquatorColor = MoodEq;
        RenderSettings.ambientGroundColor = MoodGround;
        RenderSettings.ambientIntensity = 1.25f;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = FogColour;
        RenderSettings.fogStartDistance = 22f;
        RenderSettings.fogEndDistance = 165f;

        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
        RenderSettings.customReflectionTexture = null;
        RenderSettings.reflectionIntensity = 0.7f;
        RenderSettings.skybox = null;
    }
}
