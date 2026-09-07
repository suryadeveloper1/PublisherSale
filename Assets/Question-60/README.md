# Question 60 - domain reload and statics

Open `Assets/Question-60/Question-60.unity` and press Play.

**1. What survives** - the statics are real; the button stands in for pressing
Play again, and the card says so. Press *Enter play again (no reload)* three
times, then raise the event once: the handler runs three times, from one event.
Then do the same with the green button, which resets first.

**2. Reset them yourself** - `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`,
and the reframing: fast play mode revealed a state-ownership problem that was
already there.

**3. Where statics hide** - five places, only one of which looks static, and the
rule underneath all of them.
