using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>A plain serializable class. No MonoBehaviour, no engine types.</summary>
[Serializable]
public class Q44SaveData
{
    public int version = 1;              // always. It is free now and priceless later.
    public int level = 3;
    public int coins = 1240;
    public float playTimeSeconds = 4211f;
    public List<string> unlockedItems = new List<string>();
    public Q44Vec position = new Q44Vec();
}

/// <summary>Saving a Vector3 directly works, but this is clearer to version later.</summary>
[Serializable]
public class Q44Vec
{
    public float x, y, z;
    public void Set(Vector3 v) { x = v.x; y = v.y; z = v.z; }
    public Vector3 Get() { return new Vector3(x, y, z); }
}

/// <summary>Everything JsonUtility quietly drops, in one place.</summary>
[Serializable]
public class Q44Awkward
{
    public int thisSurvives = 7;

    // A property, not a field. The serializer only looks at fields.
    public int ThisDoesNot { get { return 42; } }

    // A Dictionary. Unity's serializer has no rule for it.
    public Dictionary<string, int> AlsoDropped = new Dictionary<string, int>();

    // A field with no [SerializeField] and no public - also skipped.
    int _private = 99;

    public int PrivateValue { get { return _private; } }
}
