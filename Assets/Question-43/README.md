# Question 43 - decoupling systems

Open `Assets/Question-43/Question-43.unity` and press Play.

**1. Add a listener, live** - a real ScriptableObject channel with four real
listeners. Collect a coin and all four react. Then press *Add another listener*
and collect again: the new system starts hearing coins immediately, and the coin
script has been edited zero times.

**2. The two shapes** - the coin knowing everybody against the coin knowing one
thing, drawn, with the complete code for both sides. Neither file contains the
other's name.

**3. And do not overdo it** - the failure mode on the other side, where Find All
References returns nothing because nothing references anything, and the line to
draw: an event between systems, a method call inside one.
