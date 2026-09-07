using UnityEngine;

/// <summary>Section 3 - the real reason this question is asked, and the answer.</summary>
public class Q91RiskPanel : LabPanel
{
    public override string TabName { get { return "The risk, and the answer"; } }

    protected override void Build()
    {
        BuildRisk();
        BuildAnswer();
    }

    void BuildRisk()
    {
        var card = LabUI.Card(Root, "R", "One person making every build is a risk, not an inconvenience", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "They take a week off and the release stops. Their machine has one setting different and the bug exists " +
            "only in their builds.",
            24, LabTheme.Ink).At(28, LabUI.CardTop, 1020, 66);

        LabUI.Label(card, "b",
            "<b>This question measures seniority more than knowledge.</b>  A junior answer is \"making a build is " +
            "not hard\" - which is true and beside the point. Somebody who has worked on a team knows that the " +
            "problem is the dependency, not the difficulty.\n\n" +
            "<b>And half a day is not the cost either.</b>  The cost is that nobody dares build often, so problems " +
            "are found in batches, late, when they are expensive - and each build is a small event rather than " +
            "something that happens by itself on every push.\n\n" +
            "So the answer is not \"make the build faster\". It is <b>make the build not need a person</b>, and the " +
            "speed follows from the caching step anyway.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 76f, 1020, 240);

        var box = LabUI.Round(card, "P", LabTheme.Amber.A(0.10f), LabUI.CardRadius)
            .At(1080, LabUI.CardTop, W - 1108, 300);
        float bw = W - 1108;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, bw, 3);
        LabUI.Label(box.transform, "k", "TWO THINGS THAT CATCH EVERY TEAM", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, bw - 48, 18);
        LabUI.Label(box.transform, "b",
            "<b>The licence.</b>  Unity has to be activated on the CI machine, and this is where every team gets " +
            "stuck the first time. It is a documented step, and it is not optional.\n\n" +
            "<b>The keystore and the certificates.</b>  An Android keystore or an iOS provisioning profile must " +
            "never go into git - they belong in the CI system's encrypted secrets.\n\n" +
            "Mentioning both unprompted is a small thing that says you have set this up rather than used it.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, bw - 48, 236);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer, in the order the steps actually happen", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>First I would take the build off somebody's laptop and put it in code</b> - a static method that " +
            "calls BuildPipeline.BuildPlayer and exits with code 1 if it fails, so a failure is visible to whatever " +
            "is running it.\n\n" +
            "Then run it from the command line in batch mode, so any machine can make a build. Then move it to CI so " +
            "it happens on every push, and <b>run the Edit Mode tests there too</b>, so broken code is caught before " +
            "the merge rather than after.\n\n" +
            "For build time I cache the Library folder or run a Unity Accelerator - that usually takes forty-five " +
            "minutes down to about ten. And I would not stop at making the build: <b>version and commit hash " +
            "embedded, symbols archived, and the build delivered to QA automatically</b>. Keystores and certificates " +
            "live in CI secrets, never in git.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Blue).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "AND IF THEY ASK WHERE TO START", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Step one, on its own, is worth doing on a Friday afternoon.\n\n" +
            "A build script with no CI behind it already means the settings are written down, reviewable, and the " +
            "same for everybody - which removes most of the \"it only breaks in his builds\" class of problem " +
            "before any infrastructure exists.\n\n" +
            "Then the rest can arrive whenever there is time.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
