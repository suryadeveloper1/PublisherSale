# Question 20 - Draw calls and batching

Open `Assets/Question-20/Question-20.unity` and press Play.

**1. Draw and SetPass** - six objects. Click one to give it its own material and
watch both counters climb. Same objects, same pixels, six times the talking.

**2. Four techniques** - static batching, dynamic batching, GPU instancing and
the SRP Batcher, plus the twist people get wrong: the SRP Batcher does not reduce
draw calls at all.

**3. What breaks it** - the two lists, MaterialPropertyBlock instead of a material
instance, and the Frame Debugger.
