# Question 88 - native plugins and platform code

Open `Assets/Question-88/Question-88.unity` and press Play.

**1. One interface, three answers** - the interface-and-fake pattern, running.
Switch between the Fake, the Unity-only implementation and the Android and iOS
shapes, and watch the same four calls return different things while nothing else
changes. The card note shows which implementation the `#if` actually compiled in
this build.

Underneath, what Unity already provides read from this machine:
`SystemInfo.batteryLevel`, `batteryStatus`, `supportsVibration`, the platform,
and the two APIs that remove the need for a plugin entirely. On a desktop the
battery reads -1, which the panel shows rather than hides.

**2. What a plugin actually is** - the file, the folder and the call for each
platform, and the nine-line switch in one file.

**3. Threads, permissions, answer** - the UI-thread and main-thread trap, the
permission refusal nobody designs for, and why the design half of this answer
matters more than the plugin half.

The Android and iOS classes here are shapes, not working plugins - they exist to
show where the boundary goes, and they say so.
