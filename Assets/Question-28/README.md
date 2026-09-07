# Question 28 - root motion

Open `Assets/Question-28/Question-28.unity` and press Play.

**1. Who moves the character** - root motion on against off, and the slide
animated rather than described. Drag the speed the clip was authored for and the
speed the script moves at, and watch the two markers separate. The slide
percentage is the subtraction between them.

**2. The drift bug** - toggle root motion and the movement script independently.
With both on, the contributions add and the character travels roughly twice as
far as either intended. Underneath, `OnAnimatorMove` as the middle road.

**3. Choosing, by genre** - the same switch decided by what you are building, and
a five-minute exercise that makes foot sliding appear on demand.
