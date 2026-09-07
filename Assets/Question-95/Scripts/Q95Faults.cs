using UnityEngine;

/// <summary>
/// The script under review, and the nine faults in it - each tied to the line it
/// is on, so the panel can point at them rather than describe them.
/// </summary>
public static class Q95Faults
{
    public enum Kind { Crash, Perf, Design }

    public struct Fault
    {
        public int Line;                       // 1-based, into Source
        public Kind Kind;
        public string Name, Why, Fix;
    }

    public static readonly string[] Source =
    {
        "public class EnemySpawner : MonoBehaviour",
        "{",
        "    public GameObject enemyPrefab;",
        "    public float spawnDelay = 2f;",
        "    private List<GameObject> spawned = new List<GameObject>();",
        "    private float timer;",
        "",
        "    void Start()",
        "    {",
        "        GameEvents.OnWaveStart += HandleWave;",
        "    }",
        "",
        "    void Update()",
        "    {",
        "        GameObject player = GameObject.Find(\"Player\");",
        "        if (player == null) return;",
        "",
        "        foreach (GameObject e in spawned)",
        "        {",
        "            float dist = Vector3.Distance(e.transform.position, player.transform.position);",
        "            if (dist < 1.5f)",
        "            {",
        "                e.GetComponent<Enemy>().Attack();",
        "                Destroy(e);",
        "            }",
        "        }",
        "",
        "        timer += Time.deltaTime;",
        "        if (timer > spawnDelay)",
        "        {",
        "            timer = 0;",
        "            var go = Instantiate(enemyPrefab, transform.position, Quaternion.identity);",
        "            go.GetComponent<Renderer>().material.color = Color.red;",
        "            spawned.Add(go);",
        "            Debug.Log(\"Spawned enemy at \" + transform.position);",
        "        }",
        "    }",
        "",
        "    void OnTriggerEnter(Collider other)",
        "    {",
        "        if (other.gameObject.tag == \"Player\")",
        "            GameEvents.OnWaveStart();",
        "    }",
        "}",
    };

    public static readonly Fault[] All =
    {
        new Fault
        {
            Line = 24, Kind = Kind.Crash, Name = "Destroyed, but still in the list",
            Why = "Destroy(e) removes the object and leaves it in spawned. Next frame e.transform throws MissingReferenceException.",
            Fix = "Remove it from the list too - and walk the list backwards with a for loop, because you cannot modify a collection while foreach is iterating it either.",
        },
        new Fault
        {
            Line = 42, Kind = Kind.Crash, Name = "An event invoked without a null check",
            Why = "If nothing has subscribed, OnWaveStart is null and this is a NullReferenceException.",
            Fix = "OnWaveStart?.Invoke() - and the same pattern everywhere an event is raised.",
        },
        new Fault
        {
            Line = 10, Kind = Kind.Crash, Name = "Subscribed, never unsubscribed",
            Why = "The subscription outlives the object. The event keeps a reference to a destroyed MonoBehaviour, which is both a leak and a crash waiting to happen.",
            Fix = "Subscribe in OnEnable and unsubscribe in OnDisable, as a pair. Anything else eventually goes wrong.",
        },
        new Fault
        {
            Line = 15, Kind = Kind.Perf, Name = "GameObject.Find every frame",
            Why = "It scans the whole scene by name, sixty times a second - and it breaks silently the day somebody renames the object.",
            Fix = "Wire the reference in the Inspector, or find it once in Start.",
        },
        new Fault
        {
            Line = 23, Kind = Kind.Perf, Name = "GetComponent inside the loop",
            Why = "Every enemy, every frame, for a component that never changes.",
            Fix = "Cache it at spawn - the list should be List<Enemy>, not List<GameObject>.",
        },
        new Fault
        {
            Line = 20, Kind = Kind.Perf, Name = "Vector3.Distance for a comparison",
            Why = "A square root on every enemy on every frame, thrown away immediately by a comparison that never needed it.",
            Fix = "(a - b).sqrMagnitude < 1.5f * 1.5f.",
        },
        new Fault
        {
            Line = 33, Kind = Kind.Perf, Name = "Touching .material",
            Why = "Every enemy gets its own copy of the material - which leaks, and breaks batching at the same time.",
            Fix = "A MaterialPropertyBlock, and GPU instancing on the shared material.",
        },
        new Fault
        {
            Line = 35, Kind = Kind.Perf, Name = "A log with a string and a boxed struct",
            Why = "A string allocation, a boxed Vector3 and a stack trace, on every spawn - in release builds too.",
            Fix = "Remove it, or route it through a helper marked [Conditional(\"UNITY_EDITOR\")].",
        },
        new Fault
        {
            Line = 41, Kind = Kind.Design, Name = ".tag instead of CompareTag",
            Why = "Reading .tag allocates a managed string every call.",
            Fix = "other.CompareTag(\"Player\") - it compares on the engine side and allocates nothing.",
        },
    };

    public static int CountOf(Kind k)
    {
        int n = 0;
        for (int i = 0; i < All.Length; i++) if (All[i].Kind == k) n++;
        return n;
    }

    public static Color Tint(Kind k)
    {
        return k == Kind.Crash ? LabTheme.Red : k == Kind.Perf ? LabTheme.Amber : LabTheme.Blue;
    }
}
