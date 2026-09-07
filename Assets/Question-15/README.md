# Question 15 - Tunnelling

Open `Assets/Question-15/Question-15.unity` and press Play.

**1. Watch it happen** - the dots are where the engine actually looked. Drag the
speed slider until they straddle the wall instead of landing inside it, and the
bullet starts going through. Switch to Continuous and it stops regardless.

**2. The raycast bullet** - no Rigidbody at all. The pale band is the segment
being raycast each frame, so nothing can slip between two frames.

**3. Say it and test it** - the interview answer, the arithmetic to quote, and a
five-minute repro.
