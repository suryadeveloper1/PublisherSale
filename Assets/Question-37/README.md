# Question 37 - the cost of a thousand Updates

Open `Assets/Question-37/Question-37.unity` and press Play.

**1. Measure all three** - the objects are real, the work inside them is
identical, and the frame time is measured. Switch between one Update each, a
manager ticking them, and a manager ticking a quarter of them per frame; record
each at the same object count and compare the bars. The panel states plainly that
a desktop editor is the most forgiving machine this test will ever run on.

**2. Why the call costs** - the native-to-managed crossing, and the whole Update
Manager pattern written out, including what it costs you to adopt.

**3. Time slicing, and when not to** - drag the object count and the slice factor
and read the ticks per frame, plus the honest case for not doing any of this at
fifty objects.
