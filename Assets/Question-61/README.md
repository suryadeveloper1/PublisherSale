# Question 61 - .meta files, GUIDs and missing scripts

Open `Assets/Question-61/Question-61.unity` and press Play.

**1. Why it breaks** - the chain, and the three ways the .meta goes wrong:
gitignored, moved from Explorer, or a merge that took the wrong side.

**2. Resolve a GUID** - the recovery technique, working. It builds a GUID map from
every `*.cs.meta` in this project, reads the GUIDs this scene's file asks for, and
resolves each one. That is exactly what you do by hand when prefabs show Missing -
and it works in the Editor, since it reads the Assets folder.

**3. Prevention** - four habits, and three other things the same GUID explains.
