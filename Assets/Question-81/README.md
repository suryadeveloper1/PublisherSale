# Question 81 - vision cones and detection

Open `Assets/Question-81/Question-81.unity` and press Play.

**1. Cheapest check first** - a real guard sweeps, a real player walks a loop
that takes them behind a real wall with a real collider, and the three checks run
for real. The counters are how often each check did the rejecting, and
`raycasts avoided` is the actual proportion of checks where the expensive one
never ran.

The awareness meter underneath is the version real games use: not a switch, a
number filling from zero to one.

**2. The method, written out** - the code, why the ordering is the answer, what
happens at 200 guards, and the step past the question.

**3. Four cases, one answer** - which of the three checks catches each of the
four positions, and the answer with the three small details in it.

The raycast compares the hit transform against the target, because the player's
own collider is on the way to the player's centre.
