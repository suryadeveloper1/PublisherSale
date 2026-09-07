# Question 93 - code review in a Unity project

Open `Assets/Question-93/Question-93.unity` and press Play.

**1. Run the checklist** - the review rules are run over this project's own C#
files: `GetComponent` and `Find` calls inside `Update`, allocations in `Update`,
and a `+=` in `OnEnable` with no matching `-=` in `OnDisable`. The findings are
real, with file and line.

It is a text scan and it says so - it cannot tell a cached `GetComponent` from a
fresh one, which is roughly the position a human reviewer is in on a first read.

**2. How to say it** - four rules, the same comment written twice, and the three
things that remove half the comments before anybody opens a pull request.

**3. Did you run it?** - why half the work in a Unity project is not in the diff,
what to do about a YAML scene diff, and why this question tends to be asked
before a promotion.

The scan is capped at 600 files and lists the first ten findings.
