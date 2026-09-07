using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// A real lit scene with a real shadow-casting light, rendered into a
/// RenderTexture so the panel can show it. The bias sliders drive the light's
/// own properties, so the artefacts on screen are the real ones.
/// </summary>
public class Q72Rig : MonoBehaviour
{
    public Camera Cam;
    public Light Sun;
    public RenderTexture RT;

    public int Width = 640, Height = 380;

    static readonly Vector3 Origin = new Vector3(0f, -9000f, 0f);
    bool _useRequest = true;
    float _spin;

    public static Q72Rig Build()
    {
        var host = new GameObject("Q72 Shadow Rig");
        host.transform.position = Origin;
        var rig = host.AddComponent<Q72Rig>();
        rig.BuildWorld();
        rig.BuildLight();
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
        var pale = new Material(shader) { name = "Q72 Ground" };
        pale.color = new Color(0.78f, 0.79f, 0.82f);
        var body = new Material(shader) { name = "Q72 Body" };
        body.color = new Color(0.35f, 0.55f, 0.85f);

        // A wide, almost flat floor - the surface acne shows up on first.
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.SetParent(transform, false);
        floor.transform.localPosition = new Vector3(0f, -0.25f, 0f);
        floor.transform.localScale = new Vector3(46f, 0.5f, 46f);
        floor.transform.localRotation = Quaternion.Euler(1.5f, 0f, 0.8f);
        Destroy(floor.GetComponent<Collider>());
        floor.GetComponent<Renderer>().sharedMaterial = pale;

        Prop(PrimitiveType.Sphere,  new Vector3(-3.4f, 1.6f, 0f),  Vector3.one * 3.2f, body);
        Prop(PrimitiveType.Capsule, new Vector3( 2.2f, 1.9f, 1.4f), Vector3.one * 1.9f, body);
        Prop(PrimitiveType.Cube,    new Vector3( 6.0f, 1.4f, -2f),  new Vector3(2.6f, 2.8f, 2.6f), body);
    }

    void Prop(PrimitiveType t, Vector3 pos, Vector3 scale, Material m)
    {
        var go = GameObject.CreatePrimitive(t);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().sharedMaterial = m;
    }

    void BuildLight()
    {
        var go = new GameObject("Sun");
        go.transform.SetParent(transform, false);
        go.transform.localRotation = Quaternion.Euler(16f, 38f, 0f);   // low, which is where acne lives

        Sun = go.AddComponent<Light>();
        Sun.type = LightType.Directional;
        Sun.intensity = 1.5f;
        Sun.color = new Color(1f, 0.97f, 0.9f);
        Sun.shadows = LightShadows.Hard;
        Sun.shadowStrength = 1f;

        // URP takes bias from the pipeline asset unless the light opts out.
        // Opting out is what lets these sliders mean anything.
        var data = go.AddComponent<UniversalAdditionalLightData>();
        data.usePipelineSettings = false;

        Sun.shadowBias = 0.05f;
        Sun.shadowNormalBias = 0.4f;
    }

    void BuildCamera()
    {
        var go = new GameObject("Shadow Camera");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 7.5f, -16f);
        go.transform.localRotation = Quaternion.Euler(16f, 0f, 0f);

        Cam = go.AddComponent<Camera>();
        Cam.fieldOfView = 48f;
        Cam.nearClipPlane = 0.3f;
        Cam.farClipPlane = 120f;
        Cam.clearFlags = CameraClearFlags.SolidColor;
        Cam.backgroundColor = new Color(0.05f, 0.07f, 0.11f, 1f);
        Cam.allowMSAA = false;
        Cam.enabled = false;

        RT = new RenderTexture(Width, Height, 24, RenderTextureFormat.Default);
        RT.name = "Q72 View";
        RT.Create();
        Cam.targetTexture = RT;
    }

    public void SetBias(float bias, float normalBias)
    {
        Sun.shadowBias = bias;
        Sun.shadowNormalBias = normalBias;
    }

    public void SetShadows(LightShadows s)
    {
        Sun.shadows = s;
    }

    void LateUpdate()
    {
        // A slow orbit, so the artefacts are seen from more than one angle.
        _spin += Time.deltaTime * 6f;
        Cam.transform.localPosition = Quaternion.Euler(0f, Mathf.Sin(_spin * Mathf.Deg2Rad) * 14f, 0f)
                                    * new Vector3(0f, 7.5f, -16f);
        Cam.transform.LookAt(transform.position + Vector3.up * 1.2f);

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
