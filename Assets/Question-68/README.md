# Question 68 - the cost of post-processing

Open `Assets/Question-68/Question-68.unity` and press Play.

**1. What this project is set to** - the panel reads the live URP asset (render
scale, MSAA, HDR, shadow distance, depth texture) and the live Volume stack, and
shows which effects are actually active right now. Below it, the render scale
arithmetic: this screen's real resolution, the pixel count at each scale, and the
colour buffer size measured on a real RenderTexture created at that size.

**2. Priced, one by one** - colour grading, vignette, bloom, depth of field and
motion blur with what each costs on a phone and what to do about it. Then why the
expensive ones are expensive, and why SSAO is usually the wrong answer when
baked lighting would give the same depth for free.

**3. Tiers, volumes, and the answer** - three quality tiers as Volume Profiles
and URP Assets rather than if-statements, how the Volume system blends, and the
answer in the order that makes it land.

The percentages on the first tab are arithmetic on this screen's real
resolution; the buffer size is measured. Actual frame time depends on the GPU
and the scene.
