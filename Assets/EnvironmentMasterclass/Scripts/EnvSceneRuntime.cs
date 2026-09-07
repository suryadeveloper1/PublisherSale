using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Wakes up a gallery that was saved to disk.
///
/// The geometry, lights and Volume in the built scene are real objects you can
/// select and change. Two things cannot be saved with them - the camera's stop
/// list, which is plain C# rather than serialised fields, and the overlay, whose
/// rounded panels are generated as textures at run time. This puts both back.
/// </summary>
[DisallowMultipleComponent]
public class EnvSceneRuntime : MonoBehaviour
{
    [Tooltip("Which stop the camera opens on. 0 is the entrance gate.")]
    public int StartStop = 0;

    [Tooltip("Where the live demo starts. 10 is the finished scene.")]
    [Range(0, 10)] public int StartLevel = 10;

    [Tooltip("Turn off if you want the world without the on-screen text.")]
    public bool ShowOverlay = true;

    void Awake()
    {
        var hero = FindAnyObjectByType<EnvHeroStage>();
        var look = FindAnyObjectByType<EnvLook>();
        if (hero != null && look != null) hero.Look = look;

        var cam = Camera.main;
        if (cam == null)
        {
            var cams = FindObjectsByType<Camera>(FindObjectsInactive.Exclude);
            if (cams != null && cams.Length > 0) cam = cams[0];
        }
        if (cam == null)
        {
            Debug.LogWarning("[Environment Masterclass] No camera in the scene - "
                           + "the walkthrough needs one to drive.");
            return;
        }

        // The one setting people forget. Without it the Volume does nothing at all.
        var data = cam.GetComponent<UniversalAdditionalCameraData>();
        if (data != null && !data.renderPostProcessing)
        {
            data.renderPostProcessing = true;
            Debug.Log("[Environment Masterclass] Turned Post Processing on for the camera.");
        }

        var rig = cam.GetComponent<EnvRig>();
        if (rig == null) rig = cam.gameObject.AddComponent<EnvRig>();
        rig.Stops = EnvGallery.AllStops();
        rig.Hero = hero;

        if (ShowOverlay)
        {
            var hud = EnvHud.Build(transform, rig, hero);
            rig.Hud = hud;
        }

        if (hero != null) hero.SetLevel(StartLevel);
        rig.GoTo(Mathf.Clamp(StartStop, 0, rig.Stops.Count - 1), true);
    }
}
