# Question 40 - three kinds of event

Open `Assets/Question-40/Question-40.unity` and press Play.

**1. All three, running** - a real C# event, a real `UnityEvent` and a real
ScriptableObject channel, each with a Raise button and a listener counter. The
timing comparison at the bottom is a genuine Stopwatch run over 200,000 invokes,
and the panel keeps the result in proportion.

**2. Which one, when** - what each buys and costs, and the decision in three
lines.

**3. The channel, and the leak** - the whole channel written out, and the static
event leak run for real: create a listener, destroy it, and watch the handler
count climb when `OnDisable` does not unsubscribe.
