using System.Collections.Generic;
using UnityEngine;

/// <summary>Question 79 - NavMeshAgent, Rigidbody, and who owns the transform.</summary>
public class Q79Lab : LabScene
{
    protected override string Title    { get { return "Two owners, one transform"; } }
    protected override string Subtitle { get { return "Why a NavMeshAgent ignores knockback, why it fights a Rigidbody, and the checklist for an enemy that will not move at all"; } }
    protected override Color Accent    { get { return LabTheme.Cyan; } }
    protected override float[] TabWidths { get { return new[] { 290f, 240f, 290f }; } }

    Q79AgentPanel _agent;

    protected override void AddPanels(List<LabPanel> panels)
    {
        _agent = new Q79AgentPanel();
        panels.Add(_agent);
        panels.Add(new Q79StuckPanel());
        panels.Add(new Q79AreaPanel());
    }

    // The runtime navmesh data is registered globally - take it with us.
    protected override void OnLabDisable()
    {
        if (_agent != null) _agent.Teardown();
    }
}
