# Question 52 - GC spikes and memory leaks

Open `Assets/Question-52/Question-52.unity` and press Play.

**1. Watch the heap** - `GC.GetTotalMemory` sampled every frame and drawn as 150
frames of history. Turn the allocation on and the sawtooth appears within a couple
of seconds: every climb is garbage accumulating, every straight drop is a
collection. Note that the low point does not return to where it started.

**2. Prove it, then fix it** - the three places to look, in order, and why a GC
spike and a memory leak are different problems with different fixes.

**3. Three leaks, two numbers** - the event, the static list and the surviving
manager; then 0 B per gameplay frame, the 150-250 MB phone ceiling, and why
`GC.Collect()` mid-gameplay makes things worse.
