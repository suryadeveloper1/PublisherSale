# Question 84 - thermal throttling and frame rate

Open `Assets/Question-84/Question-84.unity` and press Play.

**1. Lock it, and watch** - a real frame-time graph over the last few seconds,
with `Application.targetFrameRate` and `QualitySettings.vSyncCount` on switches.
Set 30 and the measured frame time settles near 33 ms. Turn VSync on and the
frame rate buttons stop working - which is exactly the trap in the question.

Both settings are captured when the panel is built and restored when the scene
stops, so nothing is left changed in the project.

Underneath, what this machine says about itself: device, GPU, screen and refresh
rate, and battery level where the platform reports one.

**2. Where the heat comes from** - why a thirty-second test lies, the real
ordering of heat sources, why a steady 30 beats a wobbling 45, and the four fixes
in the order they pay.

**3. Testing, and the answer** - how to test for something that takes two minutes
to appear, and the answer that names it in the first sentence.

A desktop does not throttle, so the graph will not step down here - the panel
says so rather than implying otherwise.
