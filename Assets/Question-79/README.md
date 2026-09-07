# Question 79 - NavMesh and agents

Open `Assets/Question-79/Question-79.unity` and press Play.

**1. Two owners, one transform** - a navmesh is built at runtime from real
geometry with `NavMeshBuilder.BuildNavMeshData`, and a real `NavMeshAgent` walks
on it while chasing a moving target. The panel reads `isOnNavMesh`, `pathStatus`
and the agent's velocity straight off the agent.

Switch the Rigidbody to dynamic and watch the two of them fight for the
transform. Press `Knock it back` and watch the handover done properly: agent
disabled, force applied, then `NavMesh.SamplePosition` and `agent.Warp` to get
back on the mesh.

The `SetDestination every frame` switch shows the real call count per second -
about sixty against about three, for behaviour you cannot tell apart.

**2. It will not move** - the five reasons, and how to tell them apart in a
minute, with the knockback coroutine written out.

**3. Areas, cost, and the answer** - NavMesh area costs and `areaMask`, why
`SetDestination` should be throttled, and the answer that leads with the
mechanism rather than the symptom.
