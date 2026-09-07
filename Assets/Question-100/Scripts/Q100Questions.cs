using UnityEngine;

/// <summary>The questions worth asking, and what their answers tell you.</summary>
public static class Q100Questions
{
    public struct Ask
    {
        public string Question, Tells, Good, Worrying;
        public Color Tint;
    }

    public static readonly Ask[] All =
    {
        new Ask
        {
            Question = "What is the process from making a build to QA getting it? Is there CI?",
            Tells = "How much of your week will go on things that should be automatic.",
            Good = "\"Every push builds, and QA gets it on an internal track automatically.\"",
            Worrying = "\"Raj makes the builds.\"  You now know what your first month looks like.",
            Tint = LabTheme.Blue,
        },
        new Ask
        {
            Question = "Does the team do code review? How big does a pull request usually get?",
            Tells = "Whether the codebase is maintained on purpose or by accident.",
            Good = "\"Everything is reviewed, and we keep PRs small - a few hundred lines.\"",
            Worrying = "\"We review when there is time.\"  There is never time.",
            Tint = LabTheme.Green,
        },
        new Ask
        {
            Question = "What is the biggest technical pain in the project right now?",
            Tells = "Whether they are honest with you before you have signed anything.",
            Good = "A specific answer with a specific plan, or a specific answer with none.",
            Worrying = "\"Nothing really.\"  Every three-year-old project has something.",
            Tint = LabTheme.Amber,
        },
        new Ask
        {
            Question = "In this role, what should you have got from me in the first three months?",
            Tells = "Whether anybody has thought about what they are actually hiring for.",
            Good = "A concrete outcome - a system shipped, a problem gone.",
            Worrying = "A vague answer means the role is not defined, and you will define it yourself.",
            Tint = LabTheme.Violet,
        },
        new Ask
        {
            Question = "How is the work split between programmers and designers?",
            Tells = "How much of your day will be building tools, and whether that is valued.",
            Good = "Designers author content through tools; programmers build the tools.",
            Worrying = "\"Programmers do most of it.\"  You will be a content pipeline.",
            Tint = LabTheme.Cyan,
        },
        new Ask
        {
            Question = "What is the target device, and what is performance like on it today?",
            Tells = "Whether they measure, and whether the number is known to everybody.",
            Good = "A device name and a number, without having to look it up.",
            Worrying = "\"It runs fine on my machine.\"  You have just found your first job.",
            Tint = LabTheme.Red,
        },
    };
}
