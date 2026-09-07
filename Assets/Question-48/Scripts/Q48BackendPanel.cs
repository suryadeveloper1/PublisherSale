using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Section 1 - the two backends, and a live read of which one this build is
/// using, plus a real reflection call to make the AOT point concrete.
/// </summary>
public class Q48BackendPanel : LabPanel
{
    public override string TabName { get { return "Two backends"; } }

    Text _backend, _reflect, _verdict;

    protected override void Build()
    {
        BuildCompare();
        BuildLive();
    }

    void BuildCompare()
    {
        var card = LabUI.Card(Root, "C", "One translates on the device. The other translated months ago.", 0, 0, W, 452);

        float cw = (W - 56f - 24f) / 2f;

        var a = LabUI.Round(card, "A", LabTheme.Blue.A(0.10f), LabUI.CardRadius).At(28, LabUI.CardTop, cw, 300);
        LabUI.Box(a.transform, "acc", LabTheme.Blue).At(0, 0, cw, 3);
        LabUI.Label(a.transform, "n", "Mono  -  JIT", 22, LabTheme.Blue,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(a.transform, "f", "C#   ->   IL bytecode   ->   compiled on the device, as it runs",
                    17, LabTheme.Ink).At(24, 58, cw - 48, 30);
        Points(a.transform, cw, LabTheme.Blue, new[] {
            "Fast to build - two minutes, so iteration stays quick",
            "Slower at runtime",
            "Reflection and runtime code generation both work fully",
            "The DLL can be read straight out of the build",
            "Not allowed on iOS, and not an option for WebGL or consoles" });

        var b = LabUI.Round(card, "B", LabTheme.Green.A(0.10f), LabUI.CardRadius).At(28 + cw + 24f, LabUI.CardTop, cw, 300);
        LabUI.Box(b.transform, "acc", LabTheme.Green).At(0, 0, cw, 3);
        LabUI.Label(b.transform, "n", "IL2CPP  -  AOT", 22, LabTheme.Green,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 22, cw - 48, 30);
        LabUI.Label(b.transform, "f", "C#   ->   IL   ->   C++   ->   a native binary, before it ships",
                    17, LabTheme.Ink).At(24, 58, cw - 48, 30);
        Points(b.transform, cw, LabTheme.Green, new[] {
            "Slow to build - ten to thirty minutes is normal",
            "Often 20 to 40% faster at runtime",
            "Required for iOS, WebGL, consoles and 64-bit Android",
            "Very hard to reverse-engineer - it is native code",
            "Cannot create code at runtime, and that is where the trouble starts" });

        LabUI.Label(card, "f",
            "<b>The whole of this question comes from that last line.</b>  IL2CPP compiles everything ahead of " +
            "time, so anything the compiler could not see at build time does not exist at runtime - and neither the " +
            "Editor nor a Mono build will ever tell you.",
            LabTheme.Body, LabTheme.InkMid).At(28, 396, W - 56, 46);
    }

    void Points(Transform parent, float cw, Color c, string[] rows)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            float y = 104f + i * 38f;
            LabUI.Box(parent, "d", c).At(24, y + 6, 3, 18);
            LabUI.Label(parent, "r", rows[i], LabTheme.Small, LabTheme.InkMid).At(38, y, cw - 66, 34);
        }
    }

    void BuildLive()
    {
        var card = LabUI.Card(Root, "L", "And what is running this, right now", 0, 476, W, 304);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        LabUI.Label(card, "bk", "SCRIPTING BACKEND", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(28, LabUI.CardTop, 400, 18);
        _backend = LabUI.Label(card, "b", "", 44, LabTheme.Cyan, TextAnchor.UpperLeft, FontStyle.Bold)
            .At(28, LabUI.CardTop + 22f, 400, 60);

        LabUI.Chip(card, "Create a type by name, at runtime", 28, LabUI.CardTop + 96f, 360, 46, LabTheme.Blue, TryReflect).AsAction();
        _reflect = LabUI.Label(card, "r", "(press it)", 19, LabTheme.InkDim).At(28, LabUI.CardTop + 152f, 700, 60);

        _verdict = LabUI.Label(card, "v",
            "<b>Why that button matters.</b>\n\n" +
            "It asks the runtime to find a type by its name and construct one - which is exactly what a JSON " +
            "deserialiser or a plugin system does. Here in the Editor it works, because the Editor is Mono and " +
            "nothing has been stripped.\n\n" +
            "In an IL2CPP build with stripping on, that same call can fail - because nothing in the compiled code " +
            "ever named that type directly, so the stripper concluded it was unused and removed it.",
            LabTheme.Body, LabTheme.InkMid).At(780, LabUI.CardTop, W - 836, 230);

        Refresh();
    }

    void TryReflect()
    {
        try
        {
            var t = Type.GetType("Q48Stripped");
            if (t == null)
            {
                _reflect.text = "Type.GetType returned null - the type could not be found by name.";
                _reflect.color = LabTheme.Red;
                return;
            }
            var obj = Activator.CreateInstance(t) as Q48Stripped;
            _reflect.text = "Found it and constructed one. id = " + (obj != null ? obj.id : "?") +
                            "\nThis is a real reflection call, and in the Editor it always works.";
            _reflect.color = LabTheme.Green;
        }
        catch (Exception e)
        {
            _reflect.text = e.GetType().Name + ": " + e.Message;
            _reflect.color = LabTheme.Red;
        }
    }

    void Refresh()
    {
        string backend;
#if ENABLE_IL2CPP
        backend = "IL2CPP";
#elif ENABLE_MONO
        backend = "Mono";
#else
        backend = "unknown";
#endif
        _backend.text = backend;
        _backend.color = backend == "IL2CPP" ? LabTheme.Green : LabTheme.Blue;
    }
}

/// <summary>
/// A type that only ever gets used by name. Nothing calls it directly, which is
/// precisely what makes it a stripping candidate.
/// </summary>
public class Q48Stripped
{
    public string id = "quest_01";
    public int reward = 250;
}
