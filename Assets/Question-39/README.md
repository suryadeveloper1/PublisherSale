# Question 39 - Singleton

Open `Assets/Question-39/Question-39.unity` and press Play.

**1. Written properly** - the code, and then the same singleton running. Spawn a
second AudioManager and watch the guard refuse it. Turn the guard off and watch
the count climb. Turn off the OnDestroy null-out, destroy the current one, and
watch `Instance` become a fake null rather than an empty one - which is exactly
the state the editor leaves you in between play sessions when domain reload is
disabled.

**2. What it costs you** - hidden dependencies, hard testing, order fights, and
the practical rule: can you name a future where there are two, or none?

**3. Three alternatives** - an Inspector reference, a ScriptableObject, or a
bootstrap that injects. Plus the follow-up question about static classes.
