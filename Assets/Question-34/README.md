# Question 34 - where GC allocation comes from

Open `Assets/Question-34/Question-34.unity` and press Play.

**1. Measure it yourself** - ten patterns, each run ten thousand times, with the
managed heap read before and after. These are real measurements from this
machine, not estimates. Run `"Score: " + score`, then run `CompareTag`, and
compare the two numbers.

**2. Ten ordinary lines** - the list, why each one allocates, and what to write
instead.

**3. Structs, boxing, and the setting** - why a class allocates and a struct does
not, the boxing trap that undoes it, and Incremental GC: worth turning on, and
never the actual fix.
