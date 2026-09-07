# Question 92 - debugging tools and method

Open `Assets/Question-92/Question-92.unity` and press Play.

**1. The tools, used** - three of them run from the panel for real.
`Debug.Log` with a context object writes a clickable console entry.
`Debug.LogError` followed by `Debug.Break()` genuinely pauses the editor on that
frame. And `Measure what 100 logs cost` times a hundred real `Debug.Log` calls
against the same hundred strings built without logging, with the managed bytes
alongside - so the claim that logging is not free arrives as two numbers.

`Debug.DrawLine` is running the whole time: a real raycast at a real collider,
drawn green or red. Look in the Scene view with Gizmos on and it is there.

**2. The method** - reproduce, halve, change one thing, ask where else. The tools
find the easy bugs; this finds the ones that happen every fiftieth frame.

**3. What logging costs** - why the stack trace is the expensive half, the two
settings, and why `[Conditional("UNITY_EDITOR")]` is stronger than an
if-statement.

The Break button pauses the editor - press Play again to continue.
