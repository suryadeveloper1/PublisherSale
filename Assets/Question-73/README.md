# Question 73 - the lighting debug list

Open `Assets/Question-73/Question-73.unity` and press Play.

**1. Run the list, here** - the six checks are not described, they are run.
Lightmaps loaded in this scene, whether this scene is in the build list, which
quality level is active out of how many, the ambient source, the active colour
space, and whether any loaded material has fallen back to the internal error
shader. Each row shows the live reading and what it means.

**2. Six causes, in order** - what to look at and what you are looking for, why
the shader check is last, and the tonemapping trap that catches people at both
ends.

**3. The ten-second tools** - the Scene view's Draw Mode dropdown (Baked
Lightmap, Overdraw, Global Illumination), the Frame Debugger, and the five-minute
experiment that answers this question for life.

Row one reads zero lightmaps in this lab scene, because the lab scenes are UI
only - the panel says so rather than pretending otherwise.
