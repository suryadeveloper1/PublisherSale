# Question 85 - safe area and aspect ratio

Open `Assets/Question-85/Question-85.unity` and press Play.

**1. Two problems, two fixes** - the panel reads this screen's real
`Screen.safeArea` and the real `CanvasScaler` settings in this scene, and works
out the Match slider with Unity's own log-space formula for four device sizes.

On the left is a mock device with a clearly-labelled simulated cutout, because a
desktop has no notch and the safe area here is the whole screen - which is
exactly why the bug is never seen in the editor. Press `Fit to the safe area` and
the button moves out from under it.

**2. Four symptoms, four causes** - the two problems and two more that travel
with them, and the fitter script that solves the notch for a whole game in
eighteen lines.

**3. Testing, and the answer** - the aspect ratios worth adding to the Game view,
why they will not catch the notch, and why the first sentence of the answer is
"those are two different problems".
