# FashionLite.Core

## Purpose

`FashionLite.Core` is the shared, platform-neutral game runtime for FashionLite. It contains `FashionLite.Core.MainGame`, which is instantiated by the platform-specific executable projects.

This is a runtime library, not the content build tool.

## Target framework and engine

| Component | Version / setting |
|---|---|
| Target framework | `net11.0` |
| MonoGame | `3.8.7-preview.1` |
| MonoGame package | `MonoGame.Framework.Native` (`PrivateAssets=All`) |

## NuGet packages

| Package | Version | Purpose |
|---|---:|---|
| `MonoGame.Framework.Native` | `3.8.7-preview.1` | Shared MonoGame framework/native build assets; private to this project |
| `SharpGLTF.Core` | `1.0.7` | glTF/GLB document and schema-level access |
| `SharpGLTF.Runtime` | `1.0.7` | Runtime-oriented glTF functionality |

Versions above reflect the current `FashionLite.Core.csproj`. Keep this table synchronized with the project file when dependencies change.

## Responsibilities

- Own shared game runtime behavior and `MainGame`.
- Load and consume platform-built content through MonoGame runtime APIs.
- Implement shared character, skeleton, skinning, animation, and clothing runtime behavior.
- Keep the runtime independent of executable startup and content-pipeline implementation details.

## Asset conventions

- GLB (glTF 2.0 binary) is the target format for generated character, clothing, skeleton, and animation assets.
- FBX remains an authoring/source format and is processed offline through the repository's asset workflow.
- Clothing is represented as independently replaceable skinned meshes compatible with the canonical character skeleton.
- Replacing an outfit must preserve the active skeleton and animation-player state.
- Source assets and Blender automation are maintained under the repository-level `assets/` workflow. The agreed handoff of selected assets into `FashionLite.Core/Content/` is manual; do not introduce automatic copying or duplicate generated files without an explicit decision.

## Build-time separation

`FashionLite.Content` owns content compilation and custom pipeline processors. It must not become a runtime dependency of this project. Platform executables invoke the content build through the imported `BuildContent.targets` file.

The current builder target reads its source tree from `src/FashionLite.Content/Assets`, while the established asset workflow also describes a manual handoff into this project's `Content/` directory. Reconcile this path contract explicitly before implementing or changing asset discovery; do not silently copy or duplicate content.

## Platform boundaries

This project targets `net11.0` and is shared by DesktopGL, Android, iOS, and WebGL. Avoid direct dependencies on platform application lifecycle APIs or platform-specific graphics/windowing code.

## Current state

The current `MainGame` is the shared MonoGame game entry point. Character loading, full skeletal animation, skinning, and outfit replacement remain implementation work; do not document them as complete until implemented and validated.
