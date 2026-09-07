# Question 80 - FSM, behaviour trees and utility AI

Open `Assets/Question-80/Question-80.unity` and press Play.

**1. Three brains, one situation** - a real state machine, a real behaviour tree
and a real utility scorer all read the same blackboard. Move health and distance,
switch visibility and ammunition, and watch the three of them reach their own
conclusions. The utility bars are the actual scores its functions returned.

**2. Why 14 states hurts** - the transition counts are worked out on the page
(n x n-1), so 3 states is 6 pairs and 14 is 182. That arithmetic is the whole
explanation for why every new behaviour breaks two old ones.

**3. The part that matters most** - the blackboard, the practical route from an
FSM that has outgrown itself, and why the best AI is usually the simplest.

All three decision-makers are real implementations, not descriptions - the FSM
counts the transitions it has actually taken.
