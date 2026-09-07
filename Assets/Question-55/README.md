# Question 55 - native memory and assets

Open `Assets/Question-55/Question-55.unity` and press Play.

**1. Where it actually is** - total allocated, managed heap and everything else,
read live from the Profiler API. Then create five real 1024x1024 textures and
watch which number moves: the managed heap barely twitches and the native figure
jumps by 20 MB. Destroy them and unload, and it comes back.

**2. How to free it** - the four unload routes and what each one actually frees,
plus the belief that causes most of the confusion: destroying a GameObject does
not free its textures.

**3. The answer is settings** - Max Size, compression and Read/Write, with the
arithmetic live. The verdict panel names whichever lever is still worth the most.
