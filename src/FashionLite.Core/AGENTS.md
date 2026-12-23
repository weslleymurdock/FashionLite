# Agent Instructions — FashionLite.Core

## Project scope

This project owns the shared game runtime and the `FashionLite.Core.MainGame` implementation. Platform executables instantiate `MainGame`; this project must remain independent of platform entry points and build-time content tooling.

## Architectural rules

- Keep runtime game logic, rendering, asset loading, character systems, animation, and shared gameplay code here.
- Keep platform startup, lifecycle, windowing, packaging, and platform-specific APIs in the corresponding executable project.
- Do not add a project reference to `FashionLite.Content`. The content builder is a build-time tool, not a runtime dependency.
- Do not place platform-specific Content Builder processors or platform build orchestration in this project.
- Shared source assets are maintained under the repository-level `assets/` workflow. The established manual asset handoff into this project is intentional; do not add automatic copying or duplicate generated assets without an explicit architectural decision.
- The runtime consumes compiled content from the executable's output through MonoGame's `ContentManager`. Do not assume that source FBX/GLB files are directly loadable by `ContentManager`.
- GLB (glTF 2.0 binary) is the target interchange/runtime asset format for characters, clothing meshes, skeletons, and animation data. FBX files remain source/authoring inputs.
- Character clothing must be compatible with the canonical character skeleton. Replacing clothing must not replace the skeleton or reset the active animation player.
- Implement or extend runtime skeleton, skinning, inverse bind matrix, animation clip/sampler/channel, and animation-player behavior here when shared by all platforms.
- Do not assume MonoGame's built-in model abstraction fully implements the required skinned-mesh and animation behavior. Verify preservation of joints, weights, inverse bind matrices, and animation data before relying on an importer.

## Dependencies

- `MonoGame.Framework.Native` is pinned to `3.8.7-preview.1` and has `PrivateAssets=All`.
- `SharpGLTF.Core` and `SharpGLTF.Runtime` are pinned to `1.0.7`.
- Keep content-authoring/toolkit dependencies out of this runtime project unless a demonstrated runtime requirement justifies them.
- Do not add Assimp or native importer dependencies to the shared runtime without a documented cross-platform need. In particular, avoid native importer dependencies in browser/WASM runtime code.

## Coding and change rules

- Preserve the project's `net11.0` target.
- Prefer small, cohesive types and clear separation between platform-neutral runtime behavior and platform adapters.
- Keep public APIs platform-neutral. Use abstractions when platform-specific behavior is genuinely required.
- Add tests or reproducible validation for non-trivial parsing, animation, skinning, and asset-loading behavior when test infrastructure is introduced.
- Do not commit, push, or modify unrelated project files unless explicitly requested.

## Validation

- Build this project directly when validating runtime-only changes.
- For solution-level validation on Debian, use `FashionLite.Debian.slnf`; the canonical solution also contains the iOS project, which requires the Apple workload.
- Report any missing content/runtime integration explicitly. Do not claim a source GLB is runtime-ready merely because it parses successfully.
