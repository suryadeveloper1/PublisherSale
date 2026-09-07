# Question 27 - the Animator

Open `Assets/Question-27/Question-27.unity` and press Play.

**1. It decides, not you** - a working state machine with the same shape as an
Animator. Set the Speed float, toggle the grounded bool, fire the Jump trigger -
and watch the machine move itself. Your code never plays a clip; that separation
is the answer to the question.

**2. Blend trees and layers** - the 1D blend is computed live, so dragging Speed
through 3.0 shows the two clip weights crossing rather than a state switching.
Below it, the layer weight slider, including what weight 0 looks like.

**3. Three bugs, one free win** - exit time, a stuck trigger, a layer weight left
at zero, and the `StringToHash` arithmetic on a slider.
