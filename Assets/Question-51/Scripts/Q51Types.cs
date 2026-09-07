using UnityEngine;

/// <summary>A value type. The data lives wherever the variable lives.</summary>
[System.Serializable]
public struct Q51Point
{
    public int x, y;
    public Q51Point(int x, int y) { this.x = x; this.y = y; }
    public override string ToString() { return "(" + x + ", " + y + ")"; }
}

/// <summary>A reference type. The variable holds an address.</summary>
public class Q51Node
{
    public int x, y;
    public Q51Node(int x, int y) { this.x = x; this.y = y; }
    public override string ToString() { return "(" + x + ", " + y + ")"; }
}

/// <summary>Deliberately far too big to be a struct - 208 bytes of it.</summary>
public struct Q51Big
{
    public Vector4 a, b, c, d, e, f, g, h, i, j, k, l, m;

    public float Sum()
    {
        return a.x + b.x + c.x + d.x + e.x + f.x + g.x + h.x + i.x + j.x + k.x + l.x + m.x;
    }
}
