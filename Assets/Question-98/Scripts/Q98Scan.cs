using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// The first thing worth knowing about a project you have just joined: how big
/// the files are. This walks the C# in this one and reports the shape of it.
/// </summary>
public static class Q98Scan
{
    public class Entry
    {
        public string Name;
        public int Lines;
    }

    public class Result
    {
        public readonly List<Entry> Biggest = new List<Entry>();
        public int Files, Lines, Over300, Over600;
        public bool Capped;
        public int Median;
    }

    const int MaxFiles = 1200;

    public static Result Run()
    {
        var r = new Result();
        string[] files;
        try { files = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories); }
        catch (IOException) { return r; }

        var all = new List<Entry>();
        for (int i = 0; i < files.Length; i++)
        {
            if (r.Files >= MaxFiles) { r.Capped = true; break; }

            int n;
            try { n = File.ReadAllLines(files[i]).Length; }
            catch (IOException) { continue; }

            r.Files++;
            r.Lines += n;
            if (n > 300) r.Over300++;
            if (n > 600) r.Over600++;
            all.Add(new Entry { Name = Path.GetFileName(files[i]), Lines = n });
        }

        all.Sort((a, b) => b.Lines.CompareTo(a.Lines));
        for (int i = 0; i < all.Count && i < 8; i++) r.Biggest.Add(all[i]);
        if (all.Count > 0) r.Median = all[all.Count / 2].Lines;
        return r;
    }
}
