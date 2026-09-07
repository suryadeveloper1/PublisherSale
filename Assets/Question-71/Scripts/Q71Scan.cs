using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Reads this project's own scene files off disk and reports how each light in
/// them is actually set. Nothing here is invented - it is the YAML Unity wrote.
/// </summary>
public static class Q71Scan
{
    public class LightRow
    {
        public string Scene;
        public string Type;       // Directional, Point, Spot, Area
        public string Bake;       // Realtime, Baked, Mixed
        public string Shadows;    // None, Hard, Soft
        public Color Tint;
    }

    public class Result
    {
        public readonly List<LightRow> Lights = new List<LightRow>();
        public int ScenesRead, LabScenes, Baked;
        public bool Capped;
        public string Note = "";
    }

    const int MaxScenes = 24;

    public static Result Run()
    {
        var r = new Result();
        string root = Application.dataPath;

        string[] files;
        try { files = Directory.GetFiles(root, "*.unity", SearchOption.AllDirectories); }
        catch (IOException e) { r.Note = "Could not read the project folder: " + e.Message; return r; }

        for (int i = 0; i < files.Length; i++)
        {
            string name = Path.GetFileNameWithoutExtension(files[i]);
            if (name.StartsWith("Question-")) { r.LabScenes++; continue; }

            if (r.ScenesRead >= MaxScenes) { r.Capped = true; break; }

            try { ReadScene(files[i], name, r); }
            catch (IOException) { continue; }
            r.ScenesRead++;
        }
        return r;
    }

    static void ReadScene(string path, string sceneName, Result r)
    {
        string[] lines = File.ReadAllLines(path);
        bool inLight = false;
        bool inShadows = false;
        string type = "?", bake = "?", shadows = "None";

        for (int i = 0; i < lines.Length; i++)
        {
            string ln = lines[i];

            if (ln.StartsWith("  m_EnableBakedLightmaps: 1")) r.Baked++;

            if (ln.StartsWith("--- !u!") || (ln.Length > 0 && ln[0] != ' ' && ln.EndsWith(":")))
            {
                if (inLight) Flush(r, sceneName, type, bake, shadows);
                inLight = ln.StartsWith("Light:");
                inShadows = false;
                type = "?"; bake = "?"; shadows = "None";
                continue;
            }

            if (!inLight) continue;

            if (ln.StartsWith("  m_Shadows:")) { inShadows = true; continue; }
            if (ln.StartsWith("  m_Type: "))   { type = LightType(Num(ln)); inShadows = false; continue; }
            if (inShadows && ln.StartsWith("    m_Type: ")) { shadows = ShadowType(Num(ln)); inShadows = false; continue; }
            if (ln.StartsWith("  m_Lightmapping: ")) { bake = BakeType(Num(ln)); continue; }
            if (ln.StartsWith("  ") && !ln.StartsWith("    ")) inShadows = false;
        }
        if (inLight) Flush(r, sceneName, type, bake, shadows);
    }

    static void Flush(Result r, string scene, string type, string bake, string shadows)
    {
        if (type == "?") return;
        r.Lights.Add(new LightRow
        {
            Scene = scene,
            Type = type,
            Bake = bake,
            Shadows = shadows,
            Tint = bake == "Baked" ? LabTheme.Green : bake == "Mixed" ? LabTheme.Amber : LabTheme.Red,
        });
    }

    static int Num(string line)
    {
        int c = line.LastIndexOf(' ');
        int v;
        return int.TryParse(line.Substring(c + 1).Trim(), out v) ? v : -1;
    }

    static string LightType(int n)
    {
        return n == 0 ? "Spot" : n == 1 ? "Directional" : n == 2 ? "Point" : n == 3 ? "Area" : "Light";
    }

    static string ShadowType(int n)
    {
        return n == 0 ? "None" : n == 1 ? "Hard" : "Soft";
    }

    // LightmapBakeType: Mixed = 1, Baked = 2, Realtime = 4
    static string BakeType(int n)
    {
        return n == 1 ? "Mixed" : n == 2 ? "Baked" : n == 4 ? "Realtime" : "?";
    }
}
