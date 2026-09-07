using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - a real save. It writes an actual file to persistentDataPath,
/// reads it back, and shows you the path and the JSON.
/// </summary>
public class Q44WritePanel : LabPanel
{
    public override string TabName { get { return "Write a real file"; } }

    Q44SaveData _data = new Q44SaveData();
    string _path;
    Text _pathLabel, _json, _status, _loaded;

    protected override void Build()
    {
        _path = Path.Combine(Application.persistentDataPath, "q44_save.json");

        BuildSteps();
        BuildLive();
        Refresh();
    }

    void BuildSteps()
    {
        var card = LabUI.Card(Root, "S", "Three steps, and that is the whole system", 0, 0, W, 268);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        float cw = (W - 56f - 24f) / 3f;
        Step(card, 28,                  cw, LabTheme.Blue,  "1", "Gather it into a plain class",
             "[Serializable] class SaveData - no MonoBehaviour, no engine references, and a version number.");
        Step(card, 28 + cw + 12f,       cw, LabTheme.Amber, "2", "Turn it into JSON",
             "JsonUtility.ToJson(data, true). The true is pretty-printing, which pays for itself the first time you debug a save.");
        Step(card, 28 + (cw + 12f) * 2, cw, LabTheme.Green, "3", "Write it, carefully",
             "To Application.persistentDataPath - and via a temp file, so a crash mid-write cannot destroy the old save.");
    }

    void Step(Transform card, float x, float cw, Color c, string num, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 156);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", num, 26, c.A(0.45f), TextAnchor.UpperLeft, FontStyle.Bold).At(22, 18, 30, 34);
        LabUI.Label(box.transform, "h", name, 19, c, TextAnchor.UpperLeft, FontStyle.Bold).At(54, 22, cw - 76, 28);
        LabUI.Label(box.transform, "b", body, LabTheme.Small, LabTheme.InkMid).At(22, 62, cw - 44, 84);
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "And this actually writes to disk", 0, 292, W, 488);

        LabUI.Chip(card, "Change the data",   28,  LabUI.CardTop, 210, 46, LabTheme.Blue,  Mutate).AsAction();
        LabUI.Chip(card, "Save",              254, LabUI.CardTop, 140, 46, LabTheme.Green, Save).AsAction();
        LabUI.Chip(card, "Load it back",      410, LabUI.CardTop, 190, 46, LabTheme.Amber, Load).AsAction();
        LabUI.Chip(card, "Delete the file",   616, LabUI.CardTop, 190, 46, LabTheme.Red,   DeleteFile).AsAction();

        LabUI.Label(card, "pk", "Application.persistentDataPath", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 62f, 900, 18);
        _pathLabel = LabUI.Label(card, "p", "", 15, LabTheme.Cyan).At(28, LabUI.CardTop + 84f, 900, 44);

        LabUI.Label(card, "jk", "WHAT IS ON DISK", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop + 138f, 900, 18);
        var box = LabUI.Round(card, "J", LabTheme.Surface2, LabUI.CardRadius).At(28, LabUI.CardTop + 160f, 900, 220);
        _json = LabUI.Label(box.transform, "j", "", 16, LabTheme.Ink).At(20, 16, 860, 190);

        _status = LabUI.Label(card, "st", "", LabTheme.Body, LabTheme.InkMid)
            .At(28, LabUI.CardTop + 390f, 900, 40);

        LabUI.Label(card, "code",
            "public static void Save(SaveData d)\n" +
            "{\n" +
            "    string path = Path.Combine(Application.persistentDataPath, \"save.json\");\n" +
            "    File.WriteAllText(path + \".tmp\", JsonUtility.ToJson(d, true));\n" +
            "    <color=#4ADE80>File.Replace(path + \".tmp\", path, null);   // atomic swap</color>\n" +
            "}",
            16, LabTheme.InkMid).At(968, LabUI.CardTop + 62f, W - 1024, 150);

        LabUI.Label(card, "why",
            "<b>Why the temp file matters</b>\n\n" +
            "WriteAllText straight onto the save opens it, empties it, and then writes. If the battery dies or the " +
            "player force-closes the app in that window, the save is gone - not corrupted, <b>gone</b>, because the " +
            "old contents were destroyed before the new ones existed.\n\n" +
            "Writing to a temp file and then replacing means the real file is only ever swapped, never emptied. It " +
            "is two extra characters of thought and it is the difference between a bug report and a refund request.",
            LabTheme.Body, LabTheme.InkMid).At(968, LabUI.CardTop + 224f, W - 1024, 200);

        _loaded = LabUI.Label(card, "lo", "", LabTheme.Body, LabTheme.InkMid)
            .At(968, LabUI.CardTop + 432f, W - 1024, 40);
    }

    void Mutate()
    {
        _data.level++;
        _data.coins += UnityEngine.Random.Range(10, 400);
        _data.playTimeSeconds += UnityEngine.Random.Range(60f, 900f);
        _data.position.Set(new Vector3(UnityEngine.Random.Range(-50f, 50f), 0f, UnityEngine.Random.Range(-50f, 50f)));
        if (_data.unlockedItems.Count < 6) _data.unlockedItems.Add("item_" + (_data.unlockedItems.Count + 1));
        _loaded.text = "In memory now: level " + _data.level + ", " + _data.coins + " coins. Not saved yet.";
        Refresh();
    }

    void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(_data, true);
            string tmp = _path + ".tmp";
            File.WriteAllText(tmp, json);

            if (File.Exists(_path)) File.Replace(tmp, _path, null);
            else                    File.Move(tmp, _path);

            _status.text = LabTheme.Tag(LabTheme.Green) + "<b>Written.</b></color>  " +
                           new FileInfo(_path).Length + " bytes on disk. Open the folder and look at it.";
        }
        catch (Exception e)
        {
            _status.text = LabTheme.Tag(LabTheme.Red) + "<b>Failed:</b></color> " + e.Message;
        }
        Refresh();
    }

    void Load()
    {
        try
        {
            if (!File.Exists(_path))
            {
                _status.text = LabTheme.Tag(LabTheme.Amber) + "<b>No file yet.</b></color>  Press Save first.";
                return;
            }
            _data = JsonUtility.FromJson<Q44SaveData>(File.ReadAllText(_path));
            _loaded.text = "Loaded back: level " + _data.level + ", " + _data.coins + " coins, " +
                           _data.unlockedItems.Count + " items, save version " + _data.version + ".";
            _status.text = LabTheme.Tag(LabTheme.Green) + "<b>Read back and parsed.</b></color>";
        }
        catch (Exception e)
        {
            _status.text = LabTheme.Tag(LabTheme.Red) + "<b>Failed:</b></color> " + e.Message;
        }
        Refresh();
    }

    void DeleteFile()
    {
        try
        {
            if (File.Exists(_path)) File.Delete(_path);
            _status.text = "Deleted. This is also what \"no save yet\" looks like on a fresh install.";
        }
        catch (Exception e)
        {
            _status.text = LabTheme.Tag(LabTheme.Red) + "<b>Failed:</b></color> " + e.Message;
        }
        Refresh();
    }

    void Refresh()
    {
        _pathLabel.text = _path;
        try
        {
            _json.text = File.Exists(_path) ? File.ReadAllText(_path) : "(no file yet - press Save)";
        }
        catch (Exception e)
        {
            _json.text = "(could not read: " + e.Message + ")";
        }
    }
}
