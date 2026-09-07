# Question 29 - animation events

Open `Assets/Question-29/Question-29.unity` and press Play.

**1. Why a timer drifts** - a hard-coded `WaitForSeconds(0.4f)` against the frame
the blade actually lands. Drag the clip length, the animator speed multiplier, or
where in the clip the hit happens, and read the error in milliseconds. Every one
of those three is something that changes without anyone telling the programmer.

**2. The event lives in the clip** - the three steps to add one, and the method it
calls, including why the overlap check belongs in the same place and why it uses
the NonAlloc form.

**3. Two traps, and one more tool** - renaming the method, putting it on the wrong
GameObject, and `StateMachineBehaviour` for spans of time rather than moments.
