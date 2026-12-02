# F002: URP rendering and fog shaders

## What and why

The three scenes look as they did in 2014: flat colors fading into a periwinkle fog, with color that moves with the music.

## The 2014 look

| Item | Value |
|---|---|
| Fog color | (0.506, 0.506, 0.843), all scenes |
| Fog density | 0.025 |
| Fog curve | exponential, `1 / e^(distance × density)`, per vertex. The scenes say exp2, but the shaders ignore that and compute plain exponential |
| Ambient light | (0.596, 0.596, 0.596) |
| Skybox | none |
| `FogShader` | `_ObjectColor`, lit (Lambert), then fogged |
| `FractalFogShader` | `_FractalColor`, unlit, then fogged |
| Color space | Gamma |

## In scope

- URP replacements for both shaders, keeping the shader property names, which scripts set at runtime.
- Materials, particles, trails, the halo and lights in all three scenes.
- Mobile URP asset settings.

## Out of scope

- New effects, post-processing, new art. The missing rocks (G1).

## Acceptance criteria

- No shader errors and no pink or unsupported material.
- Fog color, density and curve match the table.
- Fractals and Big Fractals change color with the music; Loading cubes change color as loading advances.
- Side-by-side check by the author passes. There is no 2014 reference image yet (G4).
