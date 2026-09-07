# Question 77 - RPC, NetworkVariable and bandwidth

Open `Assets/Question-77/Question-77.unity` and press Play.

**1. Halve it, on a slider** - the bandwidth calculator. `Vector3` and
`Quaternion` sizes are read from the types themselves with `Marshal.SizeOf`, and
everything else is arithmetic on those. Move the player count and send rate, then
switch on quantised positions, yaw-only rotation and relevance filtering and
watch the percentage of the baseline fall.

**2. State, or event** - NetworkVariable against RPC on the axes that decide it,
including the one that settles every case: would somebody joining right now need
to know this?

**3. Reliable, and the answer** - which messages belong on which channel, the
symptom of sending everything reliably, and the number worth carrying around: a
full transform is about 28 bytes.

The calculator is payload arithmetic - a real transport adds its own header per
packet, and the panel says so.
