# F001: project import and compile

## What and why

The 2014 assets and scripts live inside this Unity 6.3 project and compile, so F002-F006 start from a clean console. Nothing needs to look right yet.

## In scope

- `Unity/Assets` from `hmcaio/DerivaGitHub`, with `.meta` files so GUID references survive.
- The 2014 tags, layers (same indices) and layer collision matrix. Triggers depend on all three.
- Compile fixes for removed APIs. Windows Phone and Facebook code paths are deleted.
- Project identity and settings: company and product `Deriva`, id `com.br.hmcaio`, old Input Manager, landscape.
- Removal of URP template leftovers.

## Out of scope

- Shaders and look (F002), replacing legacy GUI (F003), performance (F004), Android behavior (F005), screenshots (F006).
- Fixing 2014 bugs ([known gaps](../../known-gaps.md)).

Legacy GUI code that cannot compile is disabled with a `TODO(F003)` marker, not redesigned here.

## Acceptance criteria

- Zero compile errors in a batch-mode open.
- `Scene0`, `Scene1` and `LoadingCubes` open with no missing script or material, and no missing mesh beyond G1 and G2 in [known gaps](../../known-gaps.md).
- The three scenes are in the build scene list, in the 2014 order.
- Pressing Play in `Scene0` reaches `Scene1` through the loading scene with mouse and keyboard.
- No `UNITY_WP8` or `FACEBOOK_INTEGRATION` code remains.
