# Question 75 - prediction and reconciliation

Open `Assets/Question-75/Question-75.unity` and press Play.

**1. Watch it reconcile** - a real prediction loop runs on a fixed 50 Hz tick:
inputs are stored in a ring buffer with their tick number, the client simulates
immediately, and when the server's answer arrives the client compares it with the
position it remembered for that tick and replays everything since. The latency
and packet loss are on sliders; the corrections and re-simulated ticks are counts
of what the algorithm actually did.

The transport is simulated - messages sit in a queue until enough ticks have
passed - but the prediction, the history and the re-simulation are the real
thing.

Turn prediction off and the green marker collapses onto the amber one: a full
round trip behind every input.

**2. The loop, and its limits** - the two methods that contain the whole
technique, how much history to keep, what may be predicted and what never may,
and why predicting Unity's physics is hard.

**3. Rubber-banding, and the answer** - why corrections must be smoothed rather
than snapped, why prediction is not cheating, and the answer in the order that
makes it land.
