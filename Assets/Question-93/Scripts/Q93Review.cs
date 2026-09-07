using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// The review checklist, run over this project's own C# files. This is a text
/// scan rather than a compiler, so it is a reviewer's first pass rather than a
/// verdict - which is roughly what a human reviewer's first pass is too.
/// </summary>
public static class Q93Review
{
    public class Finding
    {
        public string Rule, File, Line, Text;
        public Color Tint;
    }

    public class Result
    {
        public readonly List<Finding> Findings = new List<Finding>();
        public readonly Dictionary<string, int> Counts = new Dictionary<string, int>();
        public int Files, Lines;
        public bool Capped;
    }

    const int MaxFiles = 600;

    public static Result Run()
    {
        var r = new Result();
        string[] files;
        try { files = Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories); }
        catch (IOException) { return r; }

        for (int i = 0; i < files.Length; i++)
        {
            if (r.Files >= MaxFiles) { r.Capped = true; break; }
            try { Scan(files[i], r); }
            catch (IOException) { continue; }
            r.Files++;
        }
        return r;
    }

    static void Scan(string path, Result r)
    {
        string[] lines = File.ReadAllLines(path);
        string name = Path.GetFileName(path);
        r.Lines += lines.Length;

        bool inUpdate = false;
        int depth = 0;
        bool sawOnEnableSubscribe = false, sawOnDisableUnsubscribe = false;
        bool inOnEnable = false, inOnDisable = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string ln = lines[i];
            string trimmed = ln.Trim();

            if (trimmed.StartsWith("//")) continue;

            // Crude method tracking - enough for a first pass.
            if (!inUpdate && (Has(ln, "void Update()") || Has(ln, "void LateUpdate()") || Has(ln, "void FixedUpdate()")))
            {
                inUpdate = true; depth = 0;
            }
            if (Has(ln, "void OnEnable()")) inOnEnable = true;
            if (Has(ln, "void OnDisable()")) inOnDisable = true;

            depth += Count(ln, '{') - Count(ln, '}');
            if (inUpdate && depth <= 0 && ln.Contains("}")) inUpdate = false;
            if (inOnEnable && depth <= 0 && ln.Contains("}")) inOnEnable = false;
            if (inOnDisable && depth <= 0 && ln.Contains("}")) inOnDisable = false;

            if (inOnEnable && ln.Contains("+=")) sawOnEnableSubscribe = true;
            if (inOnDisable && ln.Contains("-=")) sawOnDisableUnsubscribe = true;

            if (!inUpdate) continue;

            if (Has(ln, "GetComponent<")) Add(r, "GetComponent in Update", name, i + 1, trimmed, LabTheme.Red);
            else if (Has(ln, "FindObjectsByType") || Has(ln, "FindAnyObjectByType") || Has(ln, "GameObject.Find"))
                Add(r, "A Find call in Update", name, i + 1, trimmed, LabTheme.Red);
            else if (Has(ln, "new ") && !Has(ln, "new Vector") && !Has(ln, "new Color") && !Has(ln, "new Quaternion"))
                Add(r, "Allocation in Update", name, i + 1, trimmed, LabTheme.Amber);
        }

        if (sawOnEnableSubscribe && !sawOnDisableUnsubscribe)
            Add(r, "Subscribed in OnEnable, never unsubscribed", name, 0, "OnEnable has +=, OnDisable has no -=", LabTheme.Red);
    }

    static bool Has(string line, string what)
    {
        return line.IndexOf(what, System.StringComparison.Ordinal) >= 0;
    }

    static int Count(string s, char c)
    {
        int n = 0;
        for (int i = 0; i < s.Length; i++) if (s[i] == c) n++;
        return n;
    }

    static void Add(Result r, string rule, string file, int line, string text, Color tint)
    {
        int had;
        r.Counts.TryGetValue(rule, out had);
        r.Counts[rule] = had + 1;

        if (r.Findings.Count >= 10) return;
        r.Findings.Add(new Finding
        {
            Rule = rule,
            File = file,
            Line = line > 0 ? line.ToString() : "-",
            Text = text.Length > 78 ? text.Substring(0, 75) + "..." : text,
            Tint = tint,
        });
    }
}
