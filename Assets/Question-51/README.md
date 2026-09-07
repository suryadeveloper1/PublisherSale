# Question 51 - struct vs class

Open `Assets/Question-51/Question-51.unity` and press Play.

**1. Copy one of each** - a real struct and a real class, given the same three
lines. Press the button and read all four values: the struct's original is
untouched and the class's original changed too.

**2. The error everybody hits** - `transform.position.x = 5f` and why it will not
compile, then the same thing done to a real Transform both ways. The left button
does exactly what the illegal line would have done, and nothing moves.

**3. Boxing, and big structs** - both costs measured. 200,000 Vector3s boxed into
`object` against the same loop left as a struct, with the heap read either side;
then a 208-byte struct passed by value against `in`, timed.
