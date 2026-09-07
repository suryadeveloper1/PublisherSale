using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// A real navmesh, built at runtime from real geometry, with a real
/// NavMeshAgent walking on it - and a real Rigidbody available to fight it.
/// </summary>
public class Q79Rig : MonoBehaviour
{
    public NavMeshAgent Agent;
    public Rigidbody Body;
    public Transform Target;
    public Camera Cam;
    public RenderTexture RT;

    public bool EveryFrame;                       // SetDestination on every Update
    public bool Dynamic;                          // let the Rigidbody fight the agent
    public bool Knocking;
    public int CallsPerSecond;
    public bool NavMeshReady;

    static readonly Vector3 Origin = new Vector3(0f, -12000f, 0f);

    NavMeshDataInstance _navData;
    readonly List<NavMeshBuildSource> _sources = new List<NavMeshBuildSource>();
    Vector3 _lastSent;
    float _nextSend, _secondMark, _angle;
    int _callsThisSecond;
    bool _useRequest = true;

    public static Q79Rig Build()
    {
        var host = new GameObject("Q79 Nav Rig");
        host.transform.position = Origin;
        var rig = host.AddComponent<Q79Rig>();
        rig.BuildWorld();
        rig.BakeNavMesh();
        rig.BuildActors();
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
        var ground = new Material(shader) { name = "Q79 Ground" };
        ground.color = new Color(0.30f, 0.34f, 0.44f);
        var wall = new Material(shader) { name = "Q79 Wall" };
        wall.color = new Color(0.55f, 0.42f, 0.30f);

        Slab(new Vector3(0f, -0.25f, 0f), new Vector3(28f, 0.5f, 20f), ground);
        Slab(new Vector3(-4f, 1.25f, 2f), new Vector3(1.2f, 3f, 11f), wall);
        Slab(new Vector3( 6f, 1.25f, -3f), new Vector3(1.2f, 3f, 10f), wall);
    }

    void Slab(Vector3 pos, Vector3 size, Material m)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().sharedMaterial = m;

        // Everything the navmesh should be built from, as a box source.
        var src = new NavMeshBuildSource();
        src.shape = NavMeshBuildSourceShape.Box;
        src.size = size;
        src.transform = Matrix4x4.TRS(transform.position + pos, Quaternion.identity, Vector3.one);
        src.area = 0;
        _sources.Add(src);
    }

    /// <summary>The bake, at runtime, from those sources.</summary>
    void BakeNavMesh()
    {
        var settings = NavMesh.GetSettingsByIndex(0);
        settings.agentRadius = 0.45f;
        settings.agentHeight = 2f;
        settings.agentClimb = 0.4f;
        settings.agentSlope = 45f;

        var bounds = new Bounds(Vector3.zero, new Vector3(36f, 12f, 28f));
        var data = NavMeshBuilder.BuildNavMeshData(settings, _sources, bounds, Origin, Quaternion.identity);
        if (data == null) return;

        _navData = NavMesh.AddNavMeshData(data);
        NavMeshReady = _navData.valid;
    }

    void BuildActors()
    {
        var shader = PickShader();

        var enemyMat = new Material(shader) { name = "Q79 Enemy" };
        enemyMat.color = new Color(0.98f, 0.44f, 0.52f);
        var playerMat = new Material(shader) { name = "Q79 Player" };
        playerMat.color = new Color(0.29f, 0.87f, 0.50f);

        var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Enemy";
        enemy.transform.SetParent(transform, false);
        enemy.transform.localPosition = new Vector3(-9f, 1f, -6f);
        enemy.GetComponent<Renderer>().sharedMaterial = enemyMat;
        Destroy(enemy.GetComponent<Collider>());
        enemy.AddComponent<CapsuleCollider>();

        Body = enemy.AddComponent<Rigidbody>();
        Body.isKinematic = true;                      // the sane default: present, not driving
        Body.useGravity = false;
        Body.constraints = RigidbodyConstraints.FreezeRotation;

        Agent = enemy.AddComponent<NavMeshAgent>();
        Agent.speed = 4.5f;
        Agent.angularSpeed = 720f;
        Agent.acceleration = 20f;
        Agent.radius = 0.45f;
        Agent.height = 2f;
        Agent.stoppingDistance = 1.4f;

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.SetParent(transform, false);
        player.transform.localPosition = new Vector3(9f, 1f, 5f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        Destroy(player.GetComponent<Collider>());
        Target = player.transform;
    }

    void BuildCamera()
    {
        var go = new GameObject("Nav Camera");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 21f, -17f);
        go.transform.localRotation = Quaternion.Euler(50f, 0f, 0f);

        Cam = go.AddComponent<Camera>();
        Cam.fieldOfView = 52f;
        Cam.nearClipPlane = 0.3f;
        Cam.farClipPlane = 200f;
        Cam.clearFlags = CameraClearFlags.SolidColor;
        Cam.backgroundColor = new Color(0.05f, 0.07f, 0.11f, 1f);
        Cam.allowMSAA = false;
        Cam.enabled = false;

        RT = new RenderTexture(720, 400, 24, RenderTextureFormat.Default);
        RT.name = "Q79 View";
        RT.Create();
        Cam.targetTexture = RT;
    }

    void Update()
    {
        // The player wanders, so there is always something to chase.
        _angle += Time.deltaTime * 0.5f;
        Target.localPosition = new Vector3(Mathf.Cos(_angle) * 9f, 1f, Mathf.Sin(_angle * 1.3f) * 6f);

        Body.isKinematic = !Dynamic && !Knocking;

        if (!Knocking && Agent.enabled && Agent.isOnNavMesh)
        {
            // Every frame, or throttled - which is the whole point of the toggle.
            if (EveryFrame)
            {
                Agent.SetDestination(Target.position);
                _callsThisSecond++;
            }
            else if (Time.time >= _nextSend &&
                     (Target.position - _lastSent).sqrMagnitude > 1f)
            {
                Agent.SetDestination(Target.position);
                _lastSent = Target.position;
                _nextSend = Time.time + 0.3f;
                _callsThisSecond++;
            }
        }

        if (Time.unscaledTime - _secondMark >= 1f)
        {
            CallsPerSecond = _callsThisSecond;
            _callsThisSecond = 0;
            _secondMark = Time.unscaledTime;
        }
    }

    void LateUpdate()
    {
        RenderOnce();
    }

    /// <summary>The knockback, done the way that actually works.</summary>
    public void Knockback()
    {
        if (Knocking) return;
        StartCoroutine(KnockRoutine());
    }

    IEnumerator KnockRoutine()
    {
        Knocking = true;

        Agent.enabled = false;                                  // 1 - let go of the wheel
        Body.isKinematic = false;
        Body.useGravity = true;

        Vector3 away = (Agent.transform.position - Target.position).normalized + Vector3.up * 0.4f;
        Body.AddForce(away * 9f, ForceMode.Impulse);

        yield return new WaitForSeconds(0.5f);
        yield return new WaitUntil(() => Body.linearVelocity.sqrMagnitude < 0.05f);

        Body.isKinematic = true;
        Body.useGravity = false;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(Agent.transform.position, out hit, 4f, NavMesh.AllAreas))
        {
            Agent.enabled = true;
            Agent.Warp(hit.position);                           // 2 - back onto the mesh, properly
        }
        else
        {
            Agent.enabled = true;
        }

        Knocking = false;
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
        if (_navData.valid) _navData.Remove();
        if (RT == null) return;
        if (Cam != null) Cam.targetTexture = null;
        RT.Release();
        Destroy(RT);
        RT = null;
    }
}
