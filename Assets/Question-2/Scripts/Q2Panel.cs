/// <summary>
/// Base for the Question-2 sections. Adds the frame probe shortcut that all of
/// them need; everything else comes from LabPanel.
/// </summary>
public abstract class Q2Panel : LabPanel
{
    protected Q2FrameProbe P { get { return Q2FrameProbe.I; } }
}
