using UnityEngine;

/// <summary>Section 2 - the wrapper, which is the actual answer to this question.</summary>
public class Q62WrapperPanel : LabPanel
{
    public override string TabName { get { return "Wrap the SDK"; } }

    protected override void Build()
    {
        BuildProblem();
        BuildWrapper();
    }

    void BuildProblem()
    {
        var card = LabUI.Card(Root, "P", "What an Asset Store plugin actually costs", 0, 0, W, 300);
        LabUI.Box(card, "acc", LabTheme.Red).At(0, 0, W, 3);

        LabUI.Label(card, "big",
            "It arrives in <b>Assets/</b>, puts its folders wherever it likes, and ends up woven through your own " +
            "scripts.",
            22, LabTheme.Ink).At(28, LabUI.CardTop, 820, 74);

        LabUI.Label(card, "b",
            "Updating it means deleting the old folder and importing the new one - so any line you changed inside " +
            "it is gone. And because there is no version number anywhere, nobody can tell which version the project " +
            "is even on.\n\n" +
            "<b>So the rule is: never edit a plugin's code.</b>  If you must, keep the change in a separate file " +
            "and write down that it exists - because the next person to update that plugin will not know.",
            LabTheme.Body, LabTheme.InkMid).At(28, LabUI.CardTop + 84f, 820, 150);

        var box = LabUI.Round(card, "M", LabTheme.Amber.A(0.10f), LabUI.CardRadius).At(880, LabUI.CardTop, W - 908, 160);
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, W - 908, 3);
        LabUI.Label(box.transform, "k", "AND THIS IS WHY UPGRADES STALL", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, W - 956, 18);
        LabUI.Label(box.transform, "b",
            "Twenty plugins means twenty separate compatibility questions, and each one has to be answered by " +
            "somebody before the Unity version can move. That is not a technical problem - it is twenty " +
            "conversations, and it is why projects get stuck on old versions.",
            LabTheme.Small, LabTheme.InkMid).At(24, 50, W - 956, 100);

        LabUI.Label(card, "f",
            "The single most useful habit: keep third-party code out of Assets where you can, and behind an " +
            "interface where you cannot.",
            LabTheme.Small, LabTheme.InkDim).At(880, 240, W - 936, 44);
    }

    void BuildWrapper()
    {
        var card = LabUI.Card(Root, "W", "One day of work, and a year of not caring which SDK it is", 0, 324, W, 456);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "code",
            "<color=#4ADE80>// This is all the rest of the game ever sees</color>\n" +
            "public interface IAdService\n" +
            "{\n" +
            "    bool IsReady { get; }\n" +
            "    void ShowRewarded(Action<bool> onFinished);\n" +
            "}\n" +
            "\n" +
            "<color=#97A6BE>// The vendor's name appears in exactly one file</color>\n" +
            "public class VendorAdService : IAdService\n" +
            "{\n" +
            "    public bool IsReady => Vendor.Ads.IsLoaded(\"rewarded\");\n" +
            "    public void ShowRewarded(Action<bool> cb) => Vendor.Ads.Show(\"rewarded\", cb);\n" +
            "}\n" +
            "\n" +
            "<color=#5EEAD4>// And a fake, so tests and the editor need no SDK at all</color>\n" +
            "public class FakeAdService : IAdService\n" +
            "{\n" +
            "    public bool IsReady => true;\n" +
            "    public void ShowRewarded(Action<bool> cb) => cb(true);\n" +
            "}",
            16, LabTheme.InkMid).At(28, LabUI.CardTop, 880, 330);

        LabUI.Label(card, "b",
            "<b>Three things this buys, and only one of them is about changing SDK</b>\n\n" +
            "<b>Swapping vendor becomes one file.</b>  Sixty call sites do not have to be found and edited, and the " +
            "compiler will tell you if you missed something in the one file that matters.\n\n" +
            "<b>Tests become possible.</b>  FakeAdService returns instantly and always succeeds, so the reward flow " +
            "can be tested without a network, an account, or an ad actually playing.\n\n" +
            "<b>The editor stops breaking.</b>  Most ad and IAP SDKs do nothing useful in the editor and some of " +
            "them throw. With a fake behind the interface, everybody's editor keeps working.\n\n" +
            "Same shape for analytics, IAP, notifications, crash reporting - anything vendor-shaped.",
            LabTheme.Body, LabTheme.InkMid).At(940, LabUI.CardTop, W - 996, 330);
    }
}
