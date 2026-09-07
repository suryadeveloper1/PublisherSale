using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The debugging list, run for real against this project. Every row is a live
/// reading, and the verdict is whatever the reading says.
/// </summary>
public static class Q73Check
{
    public enum Level { Good, Warn, Bad, Info }

    public struct Row
    {
        public string Name, Reading, Note;
        public Level Verdict;
    }

    public static Row[] Run()
    {
        return new[]
        {
            Baked(),
            InBuild(),
            Quality(),
            Ambient(),
            Space(),
            Fallback(),
        };
    }

    // 1 --------------------------------------------------------------------
    static Row Baked()
    {
        int maps = LightmapSettings.lightmaps.Length;
        bool probes = LightmapSettings.lightProbes != null && LightmapSettings.lightProbes.count > 0;

        return new Row
        {
            Name = "Is lighting actually baked into this scene?",
            Reading = maps + " lightmap" + (maps == 1 ? "" : "s") + ", " + (probes ? "probes present" : "no probes"),
            Verdict = maps > 0 ? Level.Good : Level.Bad,
            Note = maps > 0
                ? "Baked data is loaded, so what you see here is what a build would see."
                : "Nothing baked. This lab scene is UI only so that is expected here - but in a real scene it is " +
                  "the single most common cause of \"flat in the build\", and it is the first thing to check.",
        };
    }

    // 2 --------------------------------------------------------------------
    static Row InBuild()
    {
        string path = SceneManager.GetActiveScene().path;
        int n = SceneManager.sceneCountInBuildSettings;
        bool found = false;
        for (int i = 0; i < n; i++)
            if (SceneUtility.GetScenePathByBuildIndex(i) == path) { found = true; break; }

        return new Row
        {
            Name = "Is this scene in the build list?",
            Reading = found ? "yes, of " + n + " scenes" : "no - " + n + " scene" + (n == 1 ? "" : "s") + " in the list",
            Verdict = found ? Level.Good : Level.Warn,
            Note = found
                ? "Lighting data travels with the scene, so a scene that is in the list carries its bake with it."
                : "A scene added to the build after the last bake carries stale data - and a scene not in the list " +
                  "at all fails at LoadScene rather than looking wrong.",
        };
    }

    // 3 --------------------------------------------------------------------
    static Row Quality()
    {
        var names = QualitySettings.names;
        int i = QualitySettings.GetQualityLevel();
        string cur = i >= 0 && i < names.Length ? names[i] : "?";

        return new Row
        {
            Name = "Which quality level is running?",
            Reading = cur + "  (" + (i + 1) + " of " + names.Length + ")",
            Verdict = Level.Info,
            Note = "The editor usually runs on the top level and a build usually defaults to the middle one - and " +
                   "each level can carry a different URP Asset, different shadows and different post-processing. " +
                   "This is cause number two, and it is invisible until you look.",
        };
    }

    // 4 --------------------------------------------------------------------
    static Row Ambient()
    {
        string mode = RenderSettings.ambientMode.ToString();
        bool sky = RenderSettings.skybox != null;

        return new Row
        {
            Name = "Where is the ambient light coming from?",
            Reading = mode + (sky ? ",  skybox set" : ",  no skybox"),
            Verdict = Level.Info,
            Note = "Skybox ambient is computed from the sky, and without a bake it can resolve differently in a " +
                   "build than it does in the editor. A flat Color source is predictable, which is why a lot of " +
                   "mobile projects use one.",
        };
    }

    // 5 --------------------------------------------------------------------
    static Row Space()
    {
        bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;

        return new Row
        {
            Name = "Linear or Gamma?",
            Reading = QualitySettings.activeColorSpace.ToString(),
            Verdict = linear ? Level.Good : Level.Warn,
            Note = linear
                ? "Linear, which is what the lighting was authored against."
                : "Gamma. If the project was authored in Linear, everything will look washed out - and older mobile " +
                  "GPUs used to fall back to Gamma silently, which produced exactly this bug report.",
        };
    }

    // 6 --------------------------------------------------------------------
    static Row Fallback()
    {
        var mats = Resources.FindObjectsOfTypeAll<Material>();
        int broken = 0;
        string first = null;

        for (int i = 0; i < mats.Length; i++)
        {
            var s = mats[i].shader;
            if (s != null && !s.name.Contains("InternalErrorShader")) continue;
            broken++;
            if (first == null) first = mats[i].name;
        }

        return new Row
        {
            Name = "Any material on the error shader?",
            Reading = broken == 0 ? "none of " + mats.Length + " loaded materials"
                                  : broken + " of " + mats.Length + "  (" + first + ")",
            Verdict = broken == 0 ? Level.Good : Level.Bad,
            Note = broken == 0
                ? "Every loaded material has a shader. A stripped shader in a build shows up here, and in the Frame " +
                  "Debugger as a draw using something you did not write."
                : "A material has fallen back because its shader is missing or was stripped from the build. That is " +
                  "cause six, and the Frame Debugger will name the draw.",
        };
    }
}
