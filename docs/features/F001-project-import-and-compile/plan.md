# F001: plan

Spec: [spec.md](spec.md). Source: `~/Projects/DerivaGitHub/Unity` (read only).

## Tasks

One commit each.

1. Copy `Assets/` with `.meta` files, skipping `Thumbs.db`.
2. Copy tags and layers from the 2014 `TagManager.asset`, and the layer collision matrix from `DynamicsManager.asset`.
3. Settings: company, product, application id, Active Input Handling = old ([ADR 0004](../../adr/0004-keep-legacy-input-manager.md)), landscape, build scene list.
4. Delete template leftovers: `SampleScene`, `TutorialInfo/`, `Readme.asset`, the input actions asset, and packages nothing uses.
5. Compile fixes, in order: delete WP8 and Facebook blocks; component shortcuts to cached `GetComponent`; `SceneManager`; `ScreenCapture`; legacy GUI types.
6. Check the load sequence in `GameMaster.LoadScene`: it loads `LoadingCubes`, then loads the stage additively. In current Unity the additive scene is not the active one, so set it active once loaded and confirm nothing from the stage lands in the loading scene.
7. Add the `p/csharp` pack to the Semgrep hook once `.cs` files are tracked.

## Verification

`unity run . --log-file <log> -- -executeMethod ProjectCheck.Run`, then read the `[check]` lines: missing scripts, meshes and materials per scene and prefab, and whether the Android scripts compile. Then play `Scene0` to `Scene1` in the Editor.

## Spike result

2026-12-02, Unity 6000.3.29f1, throwaway copy: **passed**, no staged upgrade needed.

- All three scenes load. GameObject, MeshFilter, MeshCollider, Rigidbody, ConstantForce and script counts match the 2014 YAML (`Scene1`: 954 objects, 810 mesh colliders).
- First compile pass: 4 `CS0619` errors (`GUIText`, `GUITexture` in `GameMaster.cs`, `PreProSound.cs`). Expect more once these are fixed, since the compiler stops early.
- Both custom shaders fail with `redefinition of 'unity_FogColor'` (F002).
- `GUITexture` and `GUIText` components are dropped on load. Their 2014 placement stays readable in the old repo's scene YAML.
- 69 objects without a mesh: G1 and G2 in [known gaps](../../known-gaps.md).

## Result

2026-12-02.

- No compile errors in the Editor; Android player scripts compile.
- Scenes miss no script or material; missing meshes are G1 and G2 only.
- A scripted Play mode run, teleporting the Nave into each trigger, went through start scene, loading, `Scene1`, both activators, Portal and reload.
- Played by hand by the author in the Editor: movement, loading, stage, mouse steering and Portal reload work.
- Everything with the two custom shaders renders white: they fail to compile, so Unity uses their `Diffuse` fallback (F002).
- Deleted besides the Windows Phone blocks: `StaticInterop` (its only content) and `PreProSound` (offline tool, in no scene, wrote only on Windows Phone). `Assets/t.bytes`, its output, is now unused.
- Legacy GUI draws nothing until F003. The fade and the Tutorial circle's touch area still work.
- Layer 5 is Unity's built-in `UI`, so the 2014 layer 17 is renamed `LegacyUI`.
