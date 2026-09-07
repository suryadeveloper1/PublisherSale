using UnityEngine;

/// <summary>
/// One stop on the pipeline walk: what you do, what you set it to, and why it
/// has to happen at this point and not later.
/// </summary>
public class EnvStep
{
    public int Index;                 // 1..10
    public string Name;               // short label, shown on the plinth
    public string Headline;           // one sentence, shown large in the HUD
    public string[] Do;               // the actual actions, in order
    public string[] Settings;         // "Field = value" lines, straight from the book
    public string Why;                // why this step sits here in the order
    public string Chapters;           // where to read more
    public Color Accent;
}

/// <summary>
/// The ten steps, in the one order that works. This is the daily working order
/// from the handbook's cheat sheet: shape, then light, then surface, then
/// atmosphere, and post-processing last.
/// </summary>
public static class EnvContent
{
    public const string Title = "Environment Masterclass";
    public const string Subtitle =
        "The ten steps of a beautiful Unity scene - walk them in order";

    public static readonly EnvStep[] Steps = BuildSteps();

    static EnvStep[] BuildSteps()
    {
        var s = new[]
        {
            new EnvStep
            {
                Index = 1, Name = "BLOCKOUT",
                Headline = "Build the whole scene from plain grey boxes first.",
                Do = new[]
                {
                    "Block out walls, floor and openings with cubes only",
                    "Keep 1 unit = 1 metre - door 2.1, room 3.0, person 1.8",
                    "Group the hierarchy: ---LIGHTING---, ---ENVIRONMENT---, Props",
                    "No textures, no colour, no lights yet",
                },
                Settings = new[] { "Scale: 1 unit = 1 metre", "Snap: V = vertex, Ctrl = grid" },
                Why = "Fixing a mistake here takes two minutes. Fixing it after you have "
                    + "textured and lit everything takes two days.",
                Chapters = "Chapter 4",
            },

            new EnvStep
            {
                Index = 2, Name = "CAMERA",
                Headline = "Choose the shot before you build for it.",
                Do = new[]
                {
                    "Put the camera at 1.6-1.7 m - human eye height",
                    "Set FOV, then find an angle worth keeping",
                    "Place the subject on a thirds line, not dead centre",
                    "Check there is a foreground layer to give depth",
                },
                Settings = new[]
                {
                    "Height = 1.65 m", "FOV = 45-55 (cinematic)",
                    "Post Processing = ON", "Near Clip = 0.1",
                },
                Why = "Every later decision is made for a frame. Fix the frame first and "
                    + "you stop detailing corners nobody will ever see.",
                Chapters = "Chapter 32",
            },

            new EnvStep
            {
                Index = 3, Name = "SKY + SUN",
                Headline = "The sky is not a backdrop. It is your first light source.",
                Do = new[]
                {
                    "Set an HDRI or procedural skybox in Lighting > Environment",
                    "Add one Directional Light and slant it - never straight down",
                    "Match the light's rotation to the sun in the HDRI",
                    "Pick the colour in kelvin, not with the colour picker",
                },
                Settings = new[]
                {
                    "Mode = Mixed", "Temperature = 3000 K (evening)",
                    "Intensity = 1.2", "Rotation X = 12-50", "Shadows = Soft",
                },
                Why = "Shape only becomes visible when light arrives from a direction. "
                    + "This single step does more than everything after it.",
                Chapters = "Chapters 6, 7, 9, 14",
            },

            new EnvStep
            {
                Index = 4, Name = "AMBIENT",
                Headline = "Decide what colour your shadows are.",
                Do = new[]
                {
                    "Lighting > Environment > Source = Skybox",
                    "Bring Intensity down until the scene stops looking washed out",
                    "Keep the fill cool while the key stays warm",
                    "Check that nothing is pure, dead black",
                },
                Settings = new[]
                {
                    "Env. Source = Skybox", "Intensity = 0.6 outdoors",
                    "0.3-0.6 indoors", "0.05-0.2 at night",
                },
                Why = "Warm key against cool fill is the oldest trick there is. It creates "
                    + "depth for free, because warm advances and cool recedes.",
                Chapters = "Chapters 9, 15",
            },

            new EnvStep
            {
                Index = 5, Name = "TONEMAPPING",
                Headline = "Teach the screen how to show light brighter than white.",
                Do = new[]
                {
                    "Add a Global Volume and create a new Profile",
                    "Add Override > Tonemapping - do this before anything else",
                    "Confirm HDR is ticked in the URP Asset",
                    "Use Post Exposure to set brightness, never the lights",
                },
                Settings = new[]
                {
                    "Tonemapping = ACES (realistic)", "or Neutral (stylised)",
                    "URP Asset > HDR = ON", "Post Exposure = to taste",
                },
                Why = "Without it, every bright thing clips to a flat white blob and the "
                    + "colour inside it is destroyed. Bloom needs HDR to exist at all.",
                Chapters = "Chapters 3, 20, 21",
            },

            new EnvStep
            {
                Index = 6, Name = "MATERIALS",
                Headline = "Metallic is a yes or no. Smoothness tells the story.",
                Do = new[]
                {
                    "Set Metallic to 0 or 1 - never anything between",
                    "Vary Smoothness across the scene; it reads as age and weather",
                    "Set Texture Type = Normal Map on every normal map",
                    "Match texel density with Tiling - check it with a checker texture",
                },
                Settings = new[]
                {
                    "Metal = 1, everything else = 0",
                    "Cloth 0.05 / dry wood 0.2 / leather 0.35",
                    "polished 0.55 / wet road 0.75 / glass 0.9+",
                },
                Why = "Light and material are partners. The best lighting in the world "
                    + "still looks like plastic on a badly set up surface.",
                Chapters = "Chapters 17, 18",
            },

            new EnvStep
            {
                Index = 7, Name = "BAKE",
                Headline = "Let light bounce, and let moving things feel it.",
                Do = new[]
                {
                    "Mark everything that never moves as Static > Contribute GI",
                    "Generate Lightmap UVs on every imported model",
                    "Add an Adaptive Probe Volume covering the playable area",
                    "Test bake cheap, then bake final once you are happy",
                },
                Settings = new[]
                {
                    "Lighting Mode = Shadowmask", "Test: Resolution 10, Bounces 2",
                    "Final: Resolution 40, Indirect 512", "+ a Reflection Probe per room",
                },
                Why = "Bounce light carries the colour of what it hit. That colour bleed "
                    + "is the single biggest difference between a render and a photograph.",
                Chapters = "Chapters 8, 10, 11",
            },

            new EnvStep
            {
                Index = 8, Name = "FOG + AIR",
                Headline = "Give the air something to be made of.",
                Do = new[]
                {
                    "Turn fog on and set its colour to the horizon, not grey",
                    "Bring the End distance down until depth appears",
                    "Add slow, sparse dust particles - they reveal the light shafts",
                    "Confirm Depth Texture is on, or fog will not run at all",
                },
                Settings = new[]
                {
                    "Fog Mode = Linear", "Start = 15, End = 90",
                    "Colour = matched to the sky", "Dust: Rate 20, Gravity 0, tiny alpha",
                },
                Why = "Fog is how the eye measures distance. It also lets you cut the far "
                    + "clip plane - so the scene gets deeper and faster at the same time.",
                Chapters = "Chapters 16, 30",
            },

            new EnvStep
            {
                Index = 9, Name = "DETAIL",
                Headline = "Nothing clean looks real. Dress the set.",
                Do = new[]
                {
                    "Grow grass in corners and against walls, not in open ground",
                    "Add crack and damp decals to break texture repetition",
                    "Cluster props at edges; give every one a different rotation",
                    "Add a Wind Zone so something is always moving",
                },
                Settings = new[]
                {
                    "Work large to small", "Alpha Clipping, never Transparent",
                    "Decal edges always soft", "Wind: Main 0.5, Turbulence 0.5",
                },
                Why = "Detail is what says this place was used by somebody. It is also "
                    + "what breaks up a tiled texture the eye has started to notice.",
                Chapters = "Chapters 28, 31",
            },

            new EnvStep
            {
                Index = 10, Name = "GRADING",
                Headline = "Now, and only now, the makeup.",
                Do = new[]
                {
                    "Bloom last, and keep the threshold near 1",
                    "Cool the shadows, warm the highlights",
                    "Add a vignette - and do not leave it black",
                    "Push each effect until it looks good, then halve it",
                },
                Settings = new[]
                {
                    "Bloom: Threshold 1.0, Intensity 0.3",
                    "Contrast +15, Saturation +5",
                    "Shadows blue / Highlights orange",
                    "Vignette 0.28 deep brown, Film Grain 0.15",
                },
                Why = "Post-processing is makeup. It makes a good thing better; it cannot "
                    + "rescue a bad one. That is exactly why it is step ten and not step one.",
                Chapters = "Chapters 22, 23, 24",
            },
        };

        for (int i = 0; i < s.Length; i++) s[i].Accent = EnvTheme.Accent(s[i].Index);
        return s;
    }

    /// <summary>
    /// Shown on the entrance arch, before step 1. These are read from the real
    /// project at runtime, so the gate tells you the truth about your own setup.
    /// </summary>
    public static readonly string[] SetupChecks =
    {
        "Colour Space\nLinear",
        "URP Asset\nHDR",
        "URP Asset\nDepth Texture",
        "Camera\nPost Processing",
        "Rendering Path\nForward+",
    };
}
