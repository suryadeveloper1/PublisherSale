# Question 97 - remote players moving in jerks

Open `Assets/Question-97/Question-97.unity` and press Play.

**1. Four ways to show it** - one remote car and the same packets, rendered four
ways at once: the truth, the position set on arrival, the buffered and
interpolated version, and an extrapolated one. Raise the out-of-order percentage
and turn off `Drop packets that arrive late` to make it jump backwards on
demand.

The wire is simulated - latency, jitter and out-of-order delivery - but the
buffer, the interpolation and the sequence check are real code, and the counters
are what it actually did.

**2. Buffer, then read late** - the two methods that fix four of the five causes,
and two small mistakes with large effects: Lerping a rotation, and driving
position with MoveTowards.

**3. The clue, and the answer** - why "your car is smooth" removes most of the
search space, and the order to check things in.

On localhost none of this is visible, which is why the answer ends with a network
simulator at 150 ms and five per cent loss.
