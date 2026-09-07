# Question 48 - Mono, IL2CPP and stripping

Open `Assets/Question-48/Question-48.unity` and press Play.

**1. Two backends** - the two pipelines side by side, a live read of which backend
is running this, and a real reflection call that constructs a type by name. It
works here, because the Editor is Mono and nothing has been stripped - which is
exactly why the bug only ever appears in a build.

**2. Why it crashes in a build** - code stripping and the AOT limit, and the two
ways to tell the stripper it is wrong.

**3. What teams actually do** - Mono every day, a full IL2CPP release build on a
device every week, and the three places build size hides.
