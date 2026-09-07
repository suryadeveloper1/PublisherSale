# Question 87 - debugging a crash you cannot reproduce

Open `Assets/Question-87/Question-87.unity` and press Play.

**1. What time-based looks like** - three real accumulations run at once: a
static list nothing removes from, event subscribers nothing unsubscribes, and
textures nothing destroys. The counters are read off them and the graph is the
real managed heap above where it started.

Press `Clean up properly` and every round removes what it added - the counters go
flat and the line stops climbing. That difference is the whole shape behind "it
crashes after about fifteen minutes".

The scene cleans up after itself when it stops, however it was left.

**2. Data first, guesses later** - the five steps, the logcat command, and the
habit that has to start before the crash: keeping the symbols for every release
build.

**3. The build stamp, and the answer** - a real build stamp generated from this
session (version, build GUID, platform, device, OS, GPU, memory), the five things
to ask QA for, and why this question is entirely about process.
