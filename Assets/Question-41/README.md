# Question 41 - AI as a state machine

Open `Assets/Question-41/Question-41.unity` and press Play.

**1. Drive it yourself** - a real state machine with real `IState`
implementations. Toggle `canSee`, `inRange` and alive, and watch it move itself.
Then switch `Exit()` off and drive it round the loop a few times: the animator
bools accumulate until the enemy is running, attacking and walking at once. That
is the bug an if-else chain produces, on demand.

**2. The 400 lines, and after** - what the chain grows into, and the whole
machinery of the replacement, which is two lines.

**3. Exit, and what comes next** - why `Exit` is the answer worth leading with,
and when a state machine stops being enough.
