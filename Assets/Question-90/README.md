# Question 90 - writing testable game code

Open `Assets/Question-90/Question-90.unity` and press Play.

**1. A rule you can ask** - the extracted `JumpRule` is called live for a whole
truth table of grounded, stamina and cost combinations - with no GameObject, no
Play mode and no frame. In the 300-line version, checking one of those rows means
loading a scene.

Underneath, the three globals that have to be handed in instead of reached for:
input behind an interface, time as a parameter (a three-second cooldown advanced
by five seconds, in one line, with no waiting), and a seeded generator that
produces the same sequence twice so a test can assert on it.

**2. Glue, not brain** - the two versions of the same behaviour side by side, and
the four things to take out.

**3. Without a rewrite** - the one line that contains the whole answer, why the
migration happens piece by piece, and why naming this as a design problem rather
than a testing problem changes the entire answer.
