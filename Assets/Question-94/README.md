# Question 94 - one day of performance triage

Open `Assets/Question-94/Question-94.unity` and press Play.

**1. Hour by hour** - the day laid out, with the reason for each block. The first
hour is measuring, and it is the one everybody wants to skip.

Underneath, the budget you are actually working against, measured here: this
scene's frame time, what that is in frames per second, which of the two budgets
it meets, and how much spare there would be at 30.

**2. CPU or GPU** - the five-minute test that decides the whole day without
opening the Profiler, and the two lists, in order, for whichever side you land
on.

**3. Rules, and the note** - the four rules for a day with a deadline at the end
of it, and the three lines to write down afterwards. The third line - what you
did not do - is the one that matters most.

The frame time is this machine's and this scene's, which is a UI scene - it is
there to make the budget arithmetic concrete, not to represent a game.
