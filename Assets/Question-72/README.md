# Question 72 - shadow acne, peter-panning and cascades

Open `Assets/Question-72/Question-72.unity` and press Play.

**1. Two ends of one slider** - a real lit scene with a real shadow-casting
directional light is rendered into a RenderTexture and shown in the panel. The
two sliders drive that light's own `shadowBias` and `shadowNormalBias`, so the
artefacts on screen are the real ones. Take depth bias to zero and stripes appear
across the floor; take it to the far end and the shadows come away from the
objects casting them.

The light opts out of URP's pipeline bias settings
(`UniversalAdditionalLightData.usePipelineSettings = false`), which is what lets
the sliders mean anything.

**2. Cascades, and their bill** - what a cascade is, why each one is its own
render pass, and the mobile recipe. Then the live URP asset's shadow distance,
cascade count, shadowmap resolution and soft-shadow flag - read, never written,
because writing them would edit a project asset from a running scene.

**3. The cheapest shadow** - blob shadows, where they are enough, where they are
not, and the answer in the order that shows you understand the mechanism.
