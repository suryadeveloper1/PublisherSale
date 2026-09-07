using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// A real guard, a real wall with a real collider, and a real player walking
/// past. The three checks below are the ones being described - and the counters
/// are how often each of them actually did the rejecting.
/// </summary>
public class Q81Rig : MonoBehaviour
{
    public Transform Eye, Player;
    public Camera Cam;
    public RenderTexture RT;

    public float ViewRange = 15f;
    public float FovDegrees = 90f;
    public bool EveryFrame = true;

    public int RejectedByRange, RejectedByAngle, RaycastsRun, TimesSeen, ChecksRun;
    public bool CanSeeNow;
    public float Awareness;                       // 0 to 1, the version real games use
    public string LastReason = "-";

    static readonly Vector3 Origin = new Vector3(0f, -15000f, 0f);

    Transform _guard;
    Renderer _guardRenderer;
    float _angle, _nextCheck;
    bool _useRequest = true;

    public static Q81Rig Build()
    {
        var host = new GameObject("Q81 Vision Rig");
        host.transform.position = Origin;
        var rig = host.AddComponent<Q81Rig>();
        rig.BuildWorld();
        rig.BuildCamera();
        return rig;
    }

    static Shader PickShader()
    {
        var s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Sprites/Default");
        return s;
    }

    void BuildWorld()
    {
        var shader = PickShader();
        var groundMat = new Material(shader) { name = "Q81 Ground" };
        groundMat.color = new Color(0.28f, 0.32f, 0.42f);
        var wallMat = new Material(shader) { name = "Q81 Wall" };
        wallMat.color = new Color(0.55f, 0.42f, 0.30f);
        var guardMat = new Material(shader) { name = "Q81 Guard" };
        guardMat.color = new Color(0.35f, 0.72f, 1f);
        var playerMat = new Material(shader) { name = "Q81 Player" };
        playerMat.color = new Color(0.29f, 0.87f, 0.50f);

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.SetParent(transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.25f, 0f);
        floor.transform.localScale = new Vector3(40f, 0.5f, 30f);
        Object.Destroy(floor.GetComponent<Collider>());
        floor.GetComponent<Renderer>().sharedMaterial = groundMat;

        // The one thing in the scene that has a collider - so a hit means the wall.
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.SetParent(transform, false);
        wall.transform.localPosition = new Vector3(4.5f, 1.6f, 3f);
        wall.transform.localScale = new Vector3(1f, 3.2f, 9f);
        wall.GetComponent<Renderer>().sharedMaterial = wallMat;

        var guard = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        guard.name = "Guard";
        guard.transform.SetParent(transform, false);
        guard.transform.localPosition = new Vector3(-6f, 1f, 0f);
        Object.Destroy(guard.GetComponent<Collider>());          // the guard must not block its own ray
        _guardRenderer = guard.GetComponent<Renderer>();
        _guardRenderer.sharedMaterial = guardMat;
        _guard = guard.transform;

        // The eye, at head height and slightly forward. Never cast from the feet.
        var eye = new GameObject("Eye");
        eye.transform.SetParent(_guard, false);
        eye.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        Eye = eye.transform;

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.SetParent(transform, false);
        player.transform.localPosition = new Vector3(6f, 1f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        Player = player.transform;

    }

    void BuildCamera()
    {
        var go = new GameObject("Vision Camera");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 26f, -9f);
        go.transform.localRotation = Quaternion.Euler(66f, 0f, 0f);

        Cam = go.AddComponent<Camera>();
        Cam.fieldOfView = 50f;
        Cam.nearClipPlane = 0.3f;
        Cam.farClipPlane = 200f;
        Cam.clearFlags = CameraClearFlags.SolidColor;
        Cam.backgroundColor = new Color(0.05f, 0.07f, 0.11f, 1f);
        Cam.allowMSAA = false;
        Cam.enabled = false;

        RT = new RenderTexture(720, 400, 24, RenderTextureFormat.Default);
        RT.name = "Q81 View";
        RT.Create();
        Cam.targetTexture = RT;
    }

    /// <summary>The three checks, cheapest first. This is the answer to the question.</summary>
    public bool CanSee()
    {
        ChecksRun++;
        Vector3 to = Player.position - Eye.position;

        // 1 - distance. The cheapest thing there is, and sqrMagnitude skips the square root.
        if (to.sqrMagnitude > ViewRange * ViewRange)
        {
            RejectedByRange++;
            LastReason = "out of range";
            return false;
        }

        // 2 - angle. Still cheap.
        if (Vector3.Angle(Eye.forward, to) > FovDegrees * 0.5f)
        {
            RejectedByAngle++;
            LastReason = "outside the cone";
            return false;
        }

        // 3 - and only now the raycast, which is the expensive one.
        RaycastsRun++;
        RaycastHit hit;
        if (Physics.Raycast(Eye.position, to.normalized, out hit, to.magnitude) &&
            hit.transform != Player)
        {
            // Comparing the hit against the target matters: the player's own
            // collider is on the way to the player's centre.
            LastReason = "blocked by " + hit.transform.name;
            return false;
        }

        TimesSeen++;
        LastReason = "visible";
        return true;
    }

    public float RaycastsAvoidedPercent
    {
        get { return ChecksRun == 0 ? 0f : 100f * (ChecksRun - RaycastsRun) / ChecksRun; }
    }

    public void ResetCounters()
    {
        RejectedByRange = RejectedByAngle = RaycastsRun = TimesSeen = ChecksRun = 0;
    }

    void Update()
    {
        // The player walks a loop that takes it behind the wall and back.
        _angle += Time.deltaTime * 0.55f;
        Player.localPosition = new Vector3(2f + Mathf.Cos(_angle) * 8f, 1f, Mathf.Sin(_angle) * 7f);

        // The guard sweeps, so the cone check has something to do.
        _guard.localRotation = Quaternion.Euler(0f, Mathf.Sin(_angle * 0.7f) * 55f + 90f, 0f);

        if (EveryFrame || Time.time >= _nextCheck)
        {
            if (!EveryFrame) _nextCheck = Time.time + 0.2f;
            CanSeeNow = CanSee();
        }

        // The version real games use: a meter, not a switch.
        float rate = CanSeeNow ? 1.4f : -0.8f;
        Awareness = Mathf.Clamp01(Awareness + rate * Time.deltaTime);

        _guardRenderer.sharedMaterial.color = Color.Lerp(
            new Color(0.35f, 0.72f, 1f), new Color(0.98f, 0.44f, 0.52f), Awareness);
    }

    void LateUpdate()
    {
        RenderOnce();
    }

    void RenderOnce()
    {
        if (_useRequest)
        {
            var req = new UniversalRenderPipeline.SingleCameraRequest();
            if (RenderPipeline.SupportsRenderRequest(Cam, req))
            {
                req.destination = RT;
                RenderPipeline.SubmitRenderRequest(Cam, req);
                return;
            }
            _useRequest = false;
        }
        Cam.Render();
    }

    void OnDestroy()
    {
        if (RT == null) return;
        if (Cam != null) Cam.targetTexture = null;
        RT.Release();
        Destroy(RT);
        RT = null;
    }
}
