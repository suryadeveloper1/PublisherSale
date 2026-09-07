# Question 64 - Shader Graph, HLSL and variants

Open `Assets/Question-64/Question-64.unity` and press Play.

**1. The variant explosion** - drag the keyword count and watch the shader count
double each time. Then switch to `shader_feature` and set what fraction of
combinations any material actually uses. The build time and size figures are a
model and the panel says so; the doubling is the real part.

**2. Graph, or HLSL** - starting from the fact most people miss: Shader Graph
generates HLSL. So the choice is about who edits it and how it is reviewed -
and version control decides more real projects than performance does.

**3. Inside a URP shader** - Properties, SubShader, and the passes, including what
breaks when one is removed. Plus a dissolve in six lines.
