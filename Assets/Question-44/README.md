# Question 44 - save systems

Open `Assets/Question-44/Question-44.unity` and press Play.

**1. Write a real file** - this one genuinely writes to
`Application.persistentDataPath`, using the temp-file-then-replace pattern. Change
the data, save, load it back, and read the JSON that is actually on disk. The path
is printed so you can go and open it.

**2. Four places, one right** - PlayerPrefs, a JSON file, binary, and cloud - and
why only `persistentDataPath` is writable everywhere and survives an update.

**3. What JsonUtility drops** - press the button and watch three of four members
vanish from the output, with no error. Then the version field, and why it cannot
be added after launch.
