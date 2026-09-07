using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - this project's real manifest, read off disk, and whether the lock
/// file is there.
/// </summary>
public class Q62ManifestPanel : LabPanel
{
    public override string TabName { get { return "Read the manifest"; } }

    Transform _rows;
    Text _summary, _lock, _verdict;

    protected override void Build()
    {
        BuildLive();
        BuildSources();
        Read();
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "What this project actually depends on", 0, 0, W, 452);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);
        _summary = LabUI.CardNote(card, "");

        LabUI.Chip(card, "Read Packages/manifest.json", 28, LabUI.CardTop, 320, 46, LabTheme.Blue, Read).AsAction();
        _lock = LabUI.Label(card, "lk", "", 18, LabTheme.InkMid).At(364, LabUI.CardTop + 12f, 700, 26);

        LabUI.Hairline(card, 28, LabUI.CardTop + 62f, 1000);
        LabUI.Label(card, "h1", "PACKAGE",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop + 74f, 560, 18);
        LabUI.Label(card, "h2", "VERSION",  LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(608, LabUI.CardTop + 74f, 400, 18);

        _rows = LabUI.NewRect(card, "Rows").At(28, LabUI.CardTop + 100f, 1000, 250);

        _verdict = LabUI.Label(card, "v", "", LabTheme.Body, LabTheme.InkMid)
            .At(1068, LabUI.CardTop + 74f, W - 1124, 280);
    }

    void BuildSources()
    {
        var card = LabUI.Card(Root, "S", "Three places a dependency can come from, and only one of them is pinned by default", 0, 476, W, 304);

        LabUI.Label(card, "h1", "SOURCE",   LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(28,  LabUI.CardTop, 320, 18);
        LabUI.Label(card, "h2", "LIVES IN", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(368, LabUI.CardTop, 400, 18);
        LabUI.Label(card, "h3", "HOW THE VERSION IS PINNED", LabTheme.Caption, LabTheme.InkDim, TextAnchor.UpperLeft, FontStyle.Bold).At(788, LabUI.CardTop, W - 844, 18);
        LabUI.Hairline(card, 28, 94, W - 56);

        Row(card, 108, LabTheme.Green, "Unity Registry (UPM)",
            "Packages/ - outside your code entirely",
            "manifest.json plus packages-lock.json. Commit both, or two developers are on different versions without knowing.");
        Row(card, 172, LabTheme.Amber, "A Git URL",
            "Packages/",
            "Only if you add #v1.4.2 to the URL. Without a tag you get whatever is on that branch today, which can break a build overnight.");
        Row(card, 236, LabTheme.Red, "The Asset Store",
            "Assets/ - in among your own code",
            "Nothing at all. Which is exactly why this one causes the most trouble.");
    }

    void Row(Transform card, float y, Color c, string src, string where, string pin)
    {
        LabUI.Box(card, "d", c).At(28, y + 2, 3, 44);
        LabUI.Label(card, "s", src,   18, c,               TextAnchor.UpperLeft, FontStyle.Bold).At(46,  y, 320, 26);
        LabUI.Label(card, "w", where, 16, LabTheme.Ink,    TextAnchor.UpperLeft).At(368, y, 400, 46);
        LabUI.Label(card, "p", pin,   16, LabTheme.InkMid, TextAnchor.UpperLeft).At(788, y, W - 844, 46);
    }

    void Read()
    {
        string dir = Path.Combine(Application.dataPath, "..", "Packages");
        string manifest = Path.Combine(dir, "manifest.json");
        string lockFile = Path.Combine(dir, "packages-lock.json");

        var names = new List<string>();
        var versions = new List<string>();

        try
        {
            string text = File.ReadAllText(manifest);
            foreach (Match m in Regex.Matches(text, "\"(com\\.[^\"]+)\"\\s*:\\s*\"([^\"]+)\""))
            {
                names.Add(m.Groups[1].Value);
                versions.Add(m.Groups[2].Value);
            }
            _summary.text = names.Count + " packages in the manifest";
        }
        catch (System.Exception e)
        {
            _summary.text = "could not read the manifest: " + e.GetType().Name;
        }

        bool hasLock = File.Exists(lockFile);
        _lock.text = hasLock
            ? LabTheme.Tag(LabTheme.Green) + "packages-lock.json is present</color>  -  check it is committed, not ignored"
            : LabTheme.Tag(LabTheme.Red) + "packages-lock.json is missing</color>  -  versions are not pinned across the team";

        BeginPool();
        int shown = Mathf.Min(names.Count, 11);
        for (int i = 0; i < shown; i++)
        {
            var n = PoolText(_rows);
            n.text = names[i]; n.fontSize = 16; n.color = LabTheme.Ink;
            n.alignment = TextAnchor.MiddleLeft; n.fontStyle = FontStyle.Normal;
            n.At(0, i * 22f, 580, 20);

            bool git = versions[i].StartsWith("http") || versions[i].StartsWith("git");
            bool tagged = git && versions[i].Contains("#");

            var v = PoolText(_rows);
            v.text = versions[i].Length > 46 ? versions[i].Substring(0, 46) + "..." : versions[i];
            v.fontSize = 16;
            v.color = !git ? LabTheme.Green : tagged ? LabTheme.Amber : LabTheme.Red;
            v.alignment = TextAnchor.MiddleLeft; v.fontStyle = FontStyle.Normal;
            v.At(580, i * 22f, 420, 20);
        }
        if (names.Count > shown)
        {
            var more = PoolText(_rows);
            more.text = "... and " + (names.Count - shown) + " more";
            more.fontSize = 16; more.color = LabTheme.InkDim;
            more.alignment = TextAnchor.MiddleLeft; more.fontStyle = FontStyle.Normal;
            more.At(0, shown * 22f, 580, 20);
        }
        EndPool();

        _verdict.text =
            "<b>Every one of those has an exact version number</b>, which is what makes a UPM package easy to " +
            "reason about: it is outside your code, it is pinned, and removing it removes all of it.\n\n" +
            (hasLock
                ? "The lock file is here too. It records the resolved version of every package and its " +
                  "dependencies, so everybody on the team gets an identical set. It has to be committed - if it is " +
                  "in .gitignore, two developers can be on different versions of the same package and neither will " +
                  "know until something behaves differently on one machine."
                : "There is no lock file, which means resolution can differ between machines and between days.") +
            "\n\n<b>Worth checking on your own project right now:</b> open the manifest, then the lock file, then " +
            "check whether git is actually tracking the second one.";
    }
}
