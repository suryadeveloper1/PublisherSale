using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// An ordinary config component, written the way it should be. Validate() is
/// what OnValidate calls - so the panel can run exactly the same checks.
/// </summary>
public class Q58EnemyConfig : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Metres per second. The player moves at 5.")]
    [Range(0.5f, 12f)]
    public float speed = 3f;

    [Min(1)]
    public int hp = 30;

    [Header("Death")]
    [SerializeField] GameObject deathVfx;

    [Range(0f, 40f)]
    public float viewRange = 8f;

    public readonly List<string> Problems = new List<string>();

    /// <summary>Runs in the editor whenever a value changes or the prefab loads.</summary>
    void OnValidate() { Validate(); }

    /// <summary>The checks themselves, so they can be run from anywhere.</summary>
    public void Validate()
    {
        Problems.Clear();

        if (speed <= 0.5f)
            Problems.Add("speed is at the minimum - this enemy will barely move");
        if (speed > 5f)
            Problems.Add("speed is above the player's 5 - the player can never escape it");
        if (hp < 1)
            Problems.Add("hp below 1 means it dies before it spawns");
        if (deathVfx == null)
            Problems.Add("deathVfx is not set - nothing will happen when it dies");
        if (viewRange < speed)
            Problems.Add("viewRange is shorter than speed - it will lose the player every frame");
        if (viewRange > 30f)
            Problems.Add("viewRange over 30 will pull in enemies from other rooms");
    }

    public bool HasVfx { get { return deathVfx != null; } }

    public void SetVfx(GameObject go) { deathVfx = go; Validate(); }

    /// <summary>Two lines, and a designer never has to read a number again.</summary>
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewRange);
    }
}
