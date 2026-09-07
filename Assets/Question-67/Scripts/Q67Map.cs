using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// A real second camera rendering a real little world into a real RenderTexture.
/// Everything the panel shows about it is read back off these objects.
/// </summary>
public class Q67Map : MonoBehaviour
{
    public Camera Cam;
    public RenderTexture RT;
    public Transform Player;

    public int  Size  = 256;
    public int  Every = 1;                 // render on every Nth frame
    public bool MarkersOnly;               // narrow the culling mask

    public double LastMs;                  // CPU time of the last Render() call
    public int    RendersPerSecond;

    const int MarkerLayer = 4;             // "Water" - a built-in layer, borrowed as a marker layer
    static readonly Vector3 Origin = new Vector3(0f, -3000f, 0f);

    readonly List<Renderer> _all = new List<Renderer>();
    readonly System.Diagnostics.Stopwatch _sw = new System.Diagnostics.Stopwatch();

    int _frame, _countThisSecond;
    float _secondMark, _angle;
    bool _useRequest = true;

    public static Q67Map Build()
    {
        var host = new GameObject("Q67 Minimap Rig");
        host.transform.position = Origin;
        var map = host.AddComponent<Q67Map>();
        map.BuildWorld();
        map.BuildCamera();
        map.Resize(map.Size);
        return map;
    }

    void BuildWorld()
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        var city   = new Material(shader) { name = "Q67 City"   };
        var marker = new Material(shader) { name = "Q67 Marker" };
        city.color   = new Color(0.32f, 0.38f, 0.50f);
        marker.color = new Color(0.29f, 0.87f, 0.50f);

        // A block of "buildings" - the part a minimap does not need to draw.
        for (int x = -4; x <= 4; x++)
        for (int z = -4; z <= 4; z++)
        {
            if (x == 0 && z == 0) continue;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Building";
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(x * 2.4f, 0f, z * 2.4f);
            go.transform.localScale = new Vector3(1.6f, 1f + Mathf.Abs(x + z) * 0.4f, 1.6f);
            Destroy(go.GetComponent<Collider>());
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = city;
            _all.Add(r);
        }

        // Four markers plus the player - the part it does.
        for (int i = 0; i < 4; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Marker";
            go.layer = MarkerLayer;
            go.transform.SetParent(transform, false);
            float a = i * Mathf.PI * 0.5f;
            go.transform.localPosition = new Vector3(Mathf.Cos(a) * 8f, 2f, Mathf.Sin(a) * 8f);
            go.transform.localScale = Vector3.one * 1.4f;
            Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = marker;
            _all.Add(go.GetComponent<Renderer>());
        }

        var p = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name = "Player";
        p.layer = MarkerLayer;
        p.transform.SetParent(transform, false);
        p.transform.localScale = Vector3.one * 1.2f;
        Destroy(p.GetComponent<Collider>());
        p.GetComponent<Renderer>().sharedMaterial = marker;
        _all.Add(p.GetComponent<Renderer>());
        Player = p.transform;
    }

    void BuildCamera()
    {
        var go = new GameObject("Minimap Camera");
        go.transform.SetParent(transform, false);
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        Cam = go.AddComponent<Camera>();
        Cam.orthographic = true;
        Cam.orthographicSize = 13f;
        Cam.nearClipPlane = 0.3f;
        Cam.farClipPlane = 120f;
        Cam.clearFlags = CameraClearFlags.SolidColor;
        Cam.backgroundColor = new Color(0.05f, 0.07f, 0.11f, 1f);
        Cam.allowHDR = false;
        Cam.allowMSAA = false;
        Cam.enabled = false;                 // we drive it by hand, so we can time it
    }

    public void Resize(int size)
    {
        Size = size;
        if (RT != null) { Cam.targetTexture = null; RT.Release(); Destroy(RT); }

        RT = new RenderTexture(size, size, 16, RenderTextureFormat.Default);
        RT.name = "Q67 Minimap " + size;
        RT.filterMode = FilterMode.Bilinear;
        RT.Create();
        Cam.targetTexture = RT;
    }

    /// <summary>How many renderers this camera's culling mask lets through - a real count.</summary>
    public int VisibleRenderers()
    {
        int n = 0;
        for (int i = 0; i < _all.Count; i++)
            if ((Cam.cullingMask & (1 << _all[i].gameObject.layer)) != 0) n++;
        return n;
    }

    public long MemoryBytes()
    {
        return RT == null ? 0L : UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(RT);
    }

    void LateUpdate()
    {
        Cam.cullingMask = MarkersOnly ? (1 << MarkerLayer) : ~0;

        // The player moves first; the camera follows in LateUpdate, or the map
        // is always one frame behind.
        _angle += Time.deltaTime * 0.7f;
        Player.localPosition = new Vector3(Mathf.Cos(_angle) * 6f, 1f, Mathf.Sin(_angle) * 6f);

        Vector3 p = Player.position;
        Cam.transform.position = new Vector3(p.x, Origin.y + 40f, p.z);

        _frame++;
        if (Every > 1 && _frame % Every != 0) return;

        _sw.Restart();
        RenderOnce();
        _sw.Stop();
        LastMs = _sw.Elapsed.TotalMilliseconds;

        _countThisSecond++;
        if (Time.unscaledTime - _secondMark >= 1f)
        {
            RendersPerSecond = _countThisSecond;
            _countThisSecond = 0;
            _secondMark = Time.unscaledTime;
        }
    }

    /// <summary>
    /// URP renders a camera on demand through a render request; Camera.Render is
    /// the built-in pipeline's way, kept as the fallback.
    /// </summary>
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
