---
status: accepted
---
# Use URP, not the built-in render pipeline

Both custom fog shaders are Cg surface shaders for the built-in pipeline, which could mostly be kept. We chose URP anyway: it is Unity's default and the mobile-oriented pipeline, so tooling and docs target it. The cost is rewriting `FogShader` and `FractalFogShader` as Shader Graph and re-checking the look (fog, flat colors, particles). Switching pipelines later means redoing the materials and shaders again.

## Considered options

- Built-in pipeline: less shader work now, but it is the legacy path.
