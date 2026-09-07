using System.Collections.Generic;

/// <summary>
/// A very small test runner, so the panel can actually execute the cases rather
/// than describe them. In a project these would be NUnit [Test] methods; the
/// assertions here are the same assertions.
/// </summary>
public static class Q89Runner
{
    public struct Case
    {
        public string Name, Expected, Got;
        public bool Passed;
    }

    public static double LastMicroseconds;

    public static List<Case> RunAll()
    {
        var results = new List<Case>();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // ---- damage ----
        Check(results, "Armour reduces damage", "6", Q89Combat.Damage(10, 4).ToString());
        Check(results, "Damage never falls below one", "1", Q89Combat.Damage(10, 99).ToString());
        Check(results, "No armour, full damage", "10", Q89Combat.Damage(10, 0).ToString());

        // ---- health, as a set of cases ----
        Check(results, "Health clamps at zero", "0", Health(-5));
        Check(results, "Health clamps at max", "100", Health(150));
        Check(results, "Health takes an ordinary value", "42", Health(42));

        // ---- inventory ----
        var inv = new Q89Inventory();
        int leftover = inv.Add(7, 25);
        Check(results, "Twenty five items fill three stacks", "25", inv.CountOf(7).ToString());
        Check(results, "And nothing is left over", "0", leftover.ToString());

        var full = new Q89Inventory();
        int refused = full.Add(7, 45);
        Check(results, "A full bag refuses the rest", "15", refused.ToString());
        Check(results, "And holds exactly its capacity", "30", full.CountOf(7).ToString());

        // ---- determinism ----
        var a = Q89Generator.Room(1234, 8);
        var b = Q89Generator.Room(1234, 8);
        Check(results, "Same seed, same room", Join(a), Join(b));

        var c = Q89Generator.Room(9999, 8);
        Check(results, "Different seed, different room", "true", (Join(a) != Join(c)).ToString().ToLowerInvariant());

        sw.Stop();
        LastMicroseconds = sw.Elapsed.TotalMilliseconds * 1000d;
        return results;
    }

    static string Health(int set)
    {
        var h = new Q89Health(100);
        h.Set(set);
        return h.Current.ToString();
    }

    static string Join(int[] v)
    {
        return string.Join(",", v);
    }

    static void Check(List<Case> into, string name, string expected, string got)
    {
        into.Add(new Case { Name = name, Expected = expected, Got = got, Passed = expected == got });
    }

    public static int Failures(List<Case> cases)
    {
        int n = 0;
        for (int i = 0; i < cases.Count; i++) if (!cases[i].Passed) n++;
        return n;
    }
}
