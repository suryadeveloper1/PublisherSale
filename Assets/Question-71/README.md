# Question 71 - realtime, mixed and baked light

Open `Assets/Question-71/Question-71.unity` and press Play.

**1. What this project does** - the panel walks this project's own `.unity`
files on disk and reports every light it finds: which scene, what type, whether
it is Realtime, Mixed or Baked, and what shadows it casts. Alongside it, the
runtime reads: lightmaps currently loaded, light probes present, ambient mode,
shadow quality, shadow distance and cascade count. The Question-* lab scenes are
skipped and counted separately, because they are UI only.

**2. Three modes** - realtime, baked and mixed side by side with what each
costs and what each does for things that move. Then the three modes inside
Mixed, and why naming Shadowmask is worth more than it looks.

**3. What probes do instead** - a lightmap only lands on Static meshes, so
anything that moves needs another answer. Light probes, reflection probes, the
bake bill, and the seven-minute experiment that makes the whole idea stick.

The scan is capped at 24 non-lab scenes and says so when it stops early.
