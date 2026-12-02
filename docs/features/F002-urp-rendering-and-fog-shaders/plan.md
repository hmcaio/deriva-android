# F002: plan

Spec: [spec.md](spec.md). Depends on F001.

## Tasks

1. Set color space to Gamma, matching 2014. Switching to Linear would need an ADR.
2. Rewrite both shaders for URP, same shader names and property names so materials keep their values. Compute the fog in the shader, as in 2014: URP's global fog offers the curve per scene, but not guaranteed per vertex. Prefer Shader Graph ([ADR 0002](../../adr/0002-urp-render-pipeline.md)); use HLSL if the graph cannot express it, and update the ADR.
3. Check the built-in particle and default materials. The legacy particle shaders render under URP, so they stay; convert one only if it breaks.
4. Check the halo: legacy `Halo` may not render under URP. If so, replace it or add a known gap.
5. Check lights (additive lights and per-object limits), trails and the tutorial trail material.
6. Mobile URP asset: HDR off, no post-processing, MSAA off or 2x. Remove the PC pipeline assets.

## Verification

Capture each scene from the same camera pose and compare with the spec table. The phone comparison happens with the first APK ([F005](../F005-android-input-and-lifecycle/plan.md)).
