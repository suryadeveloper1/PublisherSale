# Question 96 - designing an inventory system

Open `Assets/Question-96/Question-96.unity` and press Play.

**1. The design, running** - the three-layer design is implemented and working:
`ItemDefinition` as the shared template, `ItemStack` as the instance, and
`Inventory` as a plain C# container with no MonoBehaviour anywhere.

Add items and watch the stacks fill. Add more than fits and watch `Add` hand back
the leftover instead of dropping it. Equip something and watch it move between
containers rather than gain a flag. The event log shows what the UI would
actually redraw - one slot index at a time, never the whole grid.

**2. Ask first, then draw** - the four questions worth thirty seconds before any
class exists, and the three layers with the mistake that lives between the first
two.

**3. Saving, and the answer** - the three save rules to decide on day one, the
two questions an interviewer will interrupt with, and the answer.

Everything on the first tab is the real implementation - the counters are what
the code actually did.
