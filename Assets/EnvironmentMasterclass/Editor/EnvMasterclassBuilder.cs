using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Writes the gallery out as a real scene file.
///
/// The play-mode version builds itself in Awake, which is fine for watching but
/// useless for teaching - you cannot select a light and show its Inspector if the
/// light does not exist until you press Play. This produces the same scene as
/// actual objects: every light, every material and the Volume are all there to be
/// clicked on, changed and talked about.
///
/// It never touches the scene you already have open. The gallery is built into a
/// second scene loaded additively, saved, and then closed again.
/// </summary>
public static class EnvMasterclassBuilder
{
    public const string Folder = "Assets/EnvironmentMasterclass";
    public const string ScenePath = Folder + "/Scenes/Environment Masterclass.unity";
    const string MaterialFolder = Folder + "/Generated";
    const string AutoBuiltKey = "EnvMasterclass.AutoBuilt";

    // =====================================================================
    [MenuItem("Tools/Environment Masterclass/Build Scene", false, 0)]
    public static void BuildMenu()
    {
        if (File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog(
                "Rebuild the Environment Masterclass scene?",
                "This replaces:\n\n" + ScenePath + "\n\nAny changes you made inside that "
                + "scene will be lost. Your other open scenes are not touched.",
                "Rebuild", "Cancel"))
        {
            return;
        }

        string path = Build();
        if (path == null) return;

        AssetDatabase.Refresh();
        var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
        if (asset != null) EditorGUIUtility.PingObject(asset);
        Debug.Log("[Environment Masterclass] Built " + path
                + "  -  open it and press Play, or just look around in the Scene view.");
    }

    [MenuItem("Tools/Environment Masterclass/Open Scene", false, 1)]
    public static void OpenMenu()
    {
        if (!File.Exists(ScenePath))
        {
            if (!EditorUtility.DisplayDialog("Not built yet",
                    "The scene has not been built. Build it now?", "Build", "Cancel")) return;
            if (Build() == null) return;
            AssetDatabase.Refresh();
        }

        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    [MenuItem("Tools/Environment Masterclass/Open the Handbook (PDF)", false, 20)]
    public static void OpenBook()
    {
        const string pdf = "Assets/PDF/Unity Environment Design - Complete Handbook (English).pdf";
        if (File.Exists(pdf)) Application.OpenURL("file:///" + Path.GetFullPath(pdf));
        else EditorUtility.DisplayDialog("Not found",
            "Expected the handbook at:\n\n" + pdf, "OK");
    }

    // =====================================================================
    /// <summary>
    /// Builds the scene once, the first time this project compiles with the
    /// gallery in it. Only when the scene file is genuinely absent, never in play
    /// mode, and never over the top of an existing build.
    /// </summary>
    [InitializeOnLoadMethod]
    static void AutoBuildOnce()
    {
        if (SessionState.GetBool(AutoBuiltKey, false)) return;
        SessionState.SetBool(AutoBuiltKey, true);
        if (File.Exists(ScenePath)) return;

        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (File.Exists(ScenePath)) return;

            string path = Build();
            if (path == null) return;
            AssetDatabase.Refresh();
            Debug.Log("[Environment Masterclass] First run - built " + path
                    + "\nOpen it from Tools > Environment Masterclass > Open Scene.");
        };
    }

    // =====================================================================
    /// <summary>Returns the scene path, or null if it could not be built.</summary>
    public static string Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[Environment Masterclass] Cannot build while in play mode.");
            return null;
        }

        EnsureFolder(Folder + "/Scenes");
        EnsureFolder(MaterialFolder);

        // Unity refuses to load a scene additively while an unsaved untitled scene
        // is open, so work out up front which of the three cases we are in.
        var previousActive = SceneManager.GetActiveScene();
        bool untitled = string.IsNullOrEmpty(previousActive.path);
        bool takeOver = untitled && (!previousActive.isDirty || Application.isBatchMode);

        if (untitled && !takeOver)
        {
            Debug.LogWarning("[Environment Masterclass] Save the scene you have open first, "
                           + "then run Tools > Environment Masterclass > Build Scene.\n"
                           + "Unity will not load a second scene alongside an unsaved untitled one, "
                           + "and this build refuses to discard your work to get around that.");
            return null;
        }

        var pending = new List<KeyValuePair<Object, string>>();
        Scene target = default(Scene);
        bool additive = false;
        bool switched = false;

        try
        {
            EnvTheme.ClearCache();
            EnvTheme.OnAssetCreated = (obj, key) =>
                pending.Add(new KeyValuePair<Object, string>(obj, key));

            if (takeOver)
            {
                // The open scene is untitled and holds nothing worth protecting.
                target = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
            else
            {
                // A second scene, loaded alongside whatever is already open.
                target = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                additive = true;

                // RenderSettings and the lighting settings belong to the *active*
                // scene, so the new one has to be active while it is filled in. It is
                // put back before anything else can happen.
                SceneManager.SetActiveScene(target);
                switched = true;
            }

            var root = new GameObject("Environment Masterclass");
            root.transform.position = Vector3.zero;

            EnvHeroStage hero;
            EnvGallery.Build(root.transform, out hero);
            var look = EnvLook.Build(root.transform);
            hero.Look = look;
            hero.SetLevel(10);

            BuildCamera(root.transform);

            var runtime = root.AddComponent<EnvSceneRuntime>();
            runtime.StartStop = 0;
            runtime.StartLevel = 10;
            runtime.ShowOverlay = true;

            MarkStaticGeometry(root.transform);

            // Colour the gate lamps now, so the saved scene shows this project's
            // real state in the Scene view without anyone pressing Play.
            var health = root.GetComponentInChildren<EnvHealth>(true);
            if (health != null) health.Refresh();
        }
        catch (System.Exception e)
        {
            Debug.LogError("[Environment Masterclass] Build failed: " + e);
            if (switched && previousActive.IsValid()) SceneManager.SetActiveScene(previousActive);
            if (additive && target.IsValid()) EditorSceneManager.CloseScene(target, true);
            return null;
        }
        finally
        {
            EnvTheme.OnAssetCreated = null;
        }

        // ---- persist the generated materials and the Volume Profile ------------
        SaveGenerated(pending);

        bool saved = EditorSceneManager.SaveScene(target, ScenePath);

        // ---- put the editor back the way it was --------------------------------
        if (additive)
        {
            if (switched && previousActive.IsValid()) SceneManager.SetActiveScene(previousActive);
            EditorSceneManager.CloseScene(target, true);
        }

        return saved ? ScenePath : null;
    }

    static void BuildCamera(Transform root)
    {
        // Built explicitly rather than found, so a build can never adopt the camera
        // out of the scene the user happens to have open.
        var go = new GameObject("Main Camera");
        go.transform.SetParent(root, false);
        go.tag = "MainCamera";

        var cam = go.AddComponent<Camera>();
        go.AddComponent<AudioListener>();
        cam.fieldOfView = 55f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 320f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = EnvTheme.Hex("07090E");

        var data = go.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
        data.renderPostProcessing = true;
        data.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = UnityEngine.Rendering.Universal.AntialiasingQuality.High;

        var stop = EnvGallery.StopFor(0);
        go.transform.SetPositionAndRotation(
            stop.CamPos, Quaternion.LookRotation((stop.LookAt - stop.CamPos).normalized, Vector3.up));
    }

    /// <summary>
    /// Marks the hall and plinths as Static, so the scene is ready to bake if you
    /// want to try it. Nothing that is toggled at run time is included - a lightmap
    /// only ever knows about things that never move.
    /// </summary>
    static void MarkStaticGeometry(Transform root)
    {
        const StaticEditorFlags flags = StaticEditorFlags.ContributeGI
                                      | StaticEditorFlags.OccluderStatic
                                      | StaticEditorFlags.OccludeeStatic
                                      | StaticEditorFlags.BatchingStatic;

        var hall = root.Find("---HALL---");
        if (hall == null) return;

        foreach (var mr in hall.GetComponentsInChildren<MeshRenderer>(true))
        {
            // The window and the ceiling strips are emissive; leaving them out of
            // the bake would throw away the one thing they are there to demonstrate.
            GameObjectUtility.SetStaticEditorFlags(mr.gameObject, flags);
        }
    }

    static void SaveGenerated(List<KeyValuePair<Object, string>> pending)
    {
        if (pending.Count == 0) return;

        AssetDatabase.StartAssetEditing();
        try
        {
            var used = new HashSet<string>();
            foreach (var kv in pending)
            {
                if (kv.Key == null) continue;
                if (!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(kv.Key))) continue;

                string name = Sanitise(kv.Value);
                string candidate = name;
                int n = 2;
                while (!used.Add(candidate)) candidate = name + "_" + n++;

                string ext = kv.Key is Material ? ".mat" : ".asset";
                AssetDatabase.CreateAsset(kv.Key, MaterialFolder + "/" + candidate + ext);

                // A VolumeProfile's overrides are separate ScriptableObjects. Saving
                // the profile on its own leaves them behind as orphans, and the
                // reopened scene gets a profile full of holes - so they go in with it.
                var profile = kv.Key as UnityEngine.Rendering.VolumeProfile;
                if (profile == null) continue;
                foreach (var comp in profile.components)
                {
                    if (comp == null) continue;
                    comp.hideFlags = HideFlags.HideInHierarchy;
                    AssetDatabase.AddObjectToAsset(comp, profile);
                }
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        AssetDatabase.SaveAssets();
    }

    static string Sanitise(string s)
    {
        var chars = s.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
            if (!char.IsLetterOrDigit(chars[i]) && chars[i] != '_' && chars[i] != '-') chars[i] = '_';
        return new string(chars);
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string leaf = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }
}
