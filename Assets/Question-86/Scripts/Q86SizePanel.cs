using UnityEngine;

/// <summary>Section 3 - three different sizes, and the answer.</summary>
public class Q86SizePanel : LabPanel
{
    public override string TabName { get { return "Three different sizes"; } }

    protected override void Build()
    {
        BuildThree();
        BuildAnswer();
    }

    void BuildThree()
    {
        var card = LabUI.Card(Root, "T", "Keep these three apart, and say which one you mean", 0, 0, W, 428);
        LabUI.Box(card, "acc", LabTheme.Cyan).At(0, 0, W, 3);

        float cw = 380f;
        Size(card, 28, cw, LabTheme.Green, "Download size",
             "What the store shows. This is the number marketing cares about, and the one attached to the request in the question.\n\n" +
             "An AAB helps here on its own, because Play sends each device only the code and assets it needs.");
        Size(card, 28 + cw + 16f, cw, LabTheme.Amber, "Install size",
             "How much space it takes on the phone. Often about double the download, because what was compressed for transfer is unpacked to be used.\n\n" +
             "This is the number that gets your game deleted when storage runs low.");
        Size(card, 28 + (cw + 16f) * 2f, cw, LabTheme.Red, "Runtime memory",
             "RAM while playing. It has no direct relationship to the other two - a small build can still exceed the memory limit and be killed.\n\n" +
             "That is a different investigation entirely, and it is the memory question rather than this one.");

        LabUI.Label(card, "b",
            "<b>Saying these three apart is worth a surprising amount in an interview</b>, because most answers " +
            "treat build size as one number. The three are optimised differently, measured differently, and " +
            "complained about by different people.\n\n" +
            "It also protects you from an expensive mistake: shrinking the download by streaming everything can " +
            "leave install size and runtime memory exactly where they were.",
            LabTheme.Body, LabTheme.InkMid).At(28 + (cw + 16f) * 3f, LabUI.CardTop, W - 56 - (cw + 16f) * 3f, 300);
    }

    void Size(Transform card, float x, float cw, Color c, string name, string body)
    {
        var box = LabUI.Round(card, "S", LabTheme.Surface2, LabUI.CardRadius).At(x, LabUI.CardTop, cw, 300);
        LabUI.Box(box.transform, "acc", c).At(0, 0, cw, 3);
        LabUI.Label(box.transform, "n", name, 21, c, TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, cw - 48, 30);
        LabUI.Label(box.transform, "b", body, LabTheme.Body, LabTheme.InkMid).At(24, 64, cw - 48, 218);
    }

    void BuildAnswer()
    {
        var card = LabUI.Card(Root, "A", "The answer - and it starts by refusing to guess", 0, 452, W, 328);
        LabUI.Box(card, "acc", LabTheme.Green).At(0, 0, W, 3);

        LabUI.Label(card, "q",
            "\"<b>First I would not guess - I would open the build report in the Editor log</b>, which lists every " +
            "asset by size, largest first. Unity 6 has the same data in the Build Profiles analyzer. Most of the " +
            "time it turns out ten files are half the build.\n\n" +
            "Then my order is: <b>texture compression and max size</b> first, because that is where most of it is; " +
            "then audio - streaming music, Vorbis, mono effects; then emptying the <b>Resources folder</b>, because " +
            "everything in there ships whether it is used or not; then stripping to High and removing unused " +
            "packages.\n\n" +
            "After that I build an <b>AAB</b> so Play sends each device only its own part. And last - genuinely " +
            "last - I move content to <b>Addressables</b> on demand, because that brings a CDN, versioning and a " +
            "download-failure screen along with it.\"",
            19, LabTheme.Green).At(28, LabUI.CardTop, 1100, 250);

        var box = LabUI.Round(card, "K", LabTheme.Surface2, LabUI.CardRadius)
            .At(1160, LabUI.CardTop, W - 1188, 250);
        float kw = W - 1188;
        LabUI.Box(box.transform, "acc", LabTheme.Amber).At(0, 0, kw, 3);
        LabUI.Label(box.transform, "k", "THE CLASSROOM VERSION", LabTheme.Caption, LabTheme.InkDim,
                    TextAnchor.UpperLeft, FontStyle.Bold).At(24, 24, kw - 48, 18);
        LabUI.Label(box.transform, "b",
            "Packing a bag that is far too heavy.\n\n" +
            "First you fold the clothes properly - the same things, half the space.\n\n" +
            "Then you take out what you packed by accident.\n\n" +
            "Then the winter coat you will not need.\n\n" +
            "And only at the end do you decide to have some of it posted on later - because that has its own " +
            "arrangements to make.",
            LabTheme.Body, LabTheme.InkMid).At(24, 52, kw - 48, 186);
    }
}
