using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// A build report of sorts, done the only way a running scene can: by walking
/// this project's own Assets folder. Source sizes, not built sizes - which the
/// panel says plainly - but the ordering is the same, and the ordering is the
/// point.
/// </summary>
public static class Q86Scan
{
    public class Entry
    {
        public string Path;
        public string Kind;
        public long Bytes;
        public bool InResources;
    }

    public class Result
    {
        public readonly List<Entry> Biggest = new List<Entry>();
        public readonly Dictionary<string, long> ByKind = new Dictionary<string, long>();
        public long Total, ResourcesBytes;
        public int Files, ResourcesFiles;
        public bool Capped;
        public string Note = "";
    }

    const int MaxFiles = 20000;

    public static Result Run()
    {
        var r = new Result();
        string root = Application.dataPath;

        var all = new List<Entry>();
        try { Walk(root, all, r); }
        catch (IOException e) { r.Note = "Stopped early: " + e.Message; }

        all.Sort((a, b) => b.Bytes.CompareTo(a.Bytes));
        for (int i = 0; i < all.Count && i < 12; i++) r.Biggest.Add(all[i]);
        return r;
    }

    static void Walk(string dir, List<Entry> all, Result r)
    {
        string[] files;
        try { files = Directory.GetFiles(dir); }
        catch (IOException) { return; }

        bool inResources = dir.Replace('\\', '/').Contains("/Resources");

        for (int i = 0; i < files.Length; i++)
        {
            if (r.Files >= MaxFiles) { r.Capped = true; return; }

            string ext = Path.GetExtension(files[i]).ToLowerInvariant();
            if (ext == ".meta") continue;

            long len;
            try { len = new FileInfo(files[i]).Length; }
            catch (IOException) { continue; }

            string kind = Kind(ext);
            r.Files++;
            r.Total += len;
            if (inResources) { r.ResourcesBytes += len; r.ResourcesFiles++; }

            long had;
            r.ByKind.TryGetValue(kind, out had);
            r.ByKind[kind] = had + len;

            all.Add(new Entry
            {
                Path = Short(files[i]),
                Kind = kind,
                Bytes = len,
                InResources = inResources,
            });
        }

        string[] dirs;
        try { dirs = Directory.GetDirectories(dir); }
        catch (IOException) { return; }
        for (int i = 0; i < dirs.Length; i++)
        {
            if (r.Capped) return;
            Walk(dirs[i], all, r);
        }
    }

    static string Kind(string ext)
    {
        switch (ext)
        {
            case ".png": case ".jpg": case ".jpeg": case ".tga": case ".psd":
            case ".exr": case ".tif": case ".tiff": case ".bmp":
                return "Textures";
            case ".wav": case ".mp3": case ".ogg": case ".aiff": case ".aif":
                return "Audio";
            case ".fbx": case ".obj": case ".blend": case ".dae":
                return "Models";
            case ".anim": case ".controller": case ".mask":
                return "Animation";
            case ".shader": case ".shadergraph": case ".compute": case ".cginc": case ".hlsl":
                return "Shaders";
            case ".cs": case ".asmdef":
                return "Scripts";
            case ".mat": case ".asset": case ".prefab": case ".unity":
                return "Assets and scenes";
            default:
                return "Everything else";
        }
    }

    static string Short(string full)
    {
        string p = full.Replace('\\', '/');
        int at = p.IndexOf("/Assets/");
        return at >= 0 ? p.Substring(at + 1) : Path.GetFileName(p);
    }

    public static string Pretty(long b)
    {
        if (b >= 1024L * 1024L * 1024L) return (b / (1024f * 1024f * 1024f)).ToString("0.00") + " GB";
        if (b >= 1024L * 1024L) return (b / (1024f * 1024f)).ToString("0.0") + " MB";
        if (b >= 1024L) return (b / 1024f).ToString("0") + " KB";
        return b + " B";
    }
}
