using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The whole scene, built from code.
///
/// Put this on one empty GameObject and press Play, or use
/// Tools > Environment Masterclass > Build Scene to write the same thing out as a
/// real, editable scene you can select things in.
///
/// Nothing here touches your URP Asset, your Quality settings or your Project
/// Settings. The entrance gate reads them and reports; it never writes.
/// </summary>
[DisallowMultipleComponent]
public class EnvMasterclass : MonoBehaviour
{
    [Tooltip("Where the live demo at the end of the hall starts. 10 is the finished scene.")]
    [Range(0, 10)] public int StartLevel = 10;

    [Tooltip("Which stop the camera opens on. 0 is the entrance.")]
    public int StartStop = 0;

    public EnvRig Rig;
    public EnvHud Hud;
    public EnvHeroStage Hero;
    public EnvLook Look;

    void Awake()
    {
        BuildInto(transform, this, true);
    }

    /// <summary>
    /// Builds the gallery under <paramref name="root"/>.
    /// <paramref name="withCamera"/> is false when the caller already has a camera
    /// it wants to keep, which is the case for the editor build.
    /// </summary>
    public static void BuildInto(Transform root, EnvMasterclass owner, bool withCamera)
    {
        EnvLook.ApplySceneDefaults();

        EnvHeroStage hero;
        var stops = EnvGallery.Build(root, out hero);
        var look = EnvLook.Build(root);
        hero.Look = look;

        // ---- camera --------------------------------------------------------
        var cam = FindOrMakeCamera(root, withCamera);
        var rig = cam.GetComponent<EnvRig>();
        if (rig == null) rig = cam.gameObject.AddComponent<EnvRig>();
        rig.Stops = stops;
        rig.Hero = hero;

        // ---- overlay --------------------------------------------------------
        var hud = EnvHud.Build(root, rig, hero);
        rig.Hud = hud;

        int level = owner != null ? owner.StartLevel : 10;
        int stop = owner != null ? Mathf.Clamp(owner.StartStop, 0, stops.Count - 1) : 0;

        hero.SetLevel(level);
        rig.GoTo(stop, true);

        if (owner != null)
        {
            owner.Rig = rig;
            owner.Hud = hud;
            owner.Hero = hero;
            owner.Look = look;
        }
    }

    static Camera FindOrMakeCamera(Transform root, bool allowCreate)
    {
        var cam = Camera.main;
        if (cam == null)
        {
            var any = Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude);
            if (any != null && any.Length > 0) cam = any[0];
        }

        if (cam == null)
        {
            if (!allowCreate) return null;
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }

        // Chapter 32's values: eye height, a cinematic field of view, and post
        // processing switched on - which is the setting people forget.
        cam.fieldOfView = 55f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 320f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = EnvTheme.Hex("07090E");

        var data = cam.GetComponent<UniversalAdditionalCameraData>();
        if (data == null) data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = AntialiasingQuality.High;
        data.renderShadows = true;

        return cam;
    }
}
