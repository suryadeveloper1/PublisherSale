# Question 24 - transparency, overdraw and sorting

Open `Assets/Question-24/Question-24.unity` and press Play.

**1. Why it costs more** - opaque front-to-back with early-Z against transparent
back-to-front with none. The overdraw view underneath is real: the layers are
genuinely stacked translucent quads, so the picture brightens exactly the way the
Scene view's Overdraw mode does. Drag the layer count and the coverage and read
how many screens of shading one screen of picture costs.

**2. Three kinds of see-through** - Alpha Blend, Alpha Clip and Additive, and why
they are priced completely differently. Includes the follow-up question about
turning depth write on.

**3. Taking back the order** - render queue, Sorting Group, or stop being
transparent - plus why the cost of a particle system is its screen area rather
than its particle count.
