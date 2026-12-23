# FashionLite.Content

## Purpose

`FashionLite.Content` is FashionLite's shared MonoGame Content Builder application. It runs at build time and owns C# content pipeline configuration and custom importers/processors. It is not referenced by the game's runtime projects as a normal library.

Platform executable projects integrate it by importing `BuildContent.targets`. The builder is invoked for each executable's target platform, producing platform-specific output.

## Target framework and engine

| Component | Version / setting |
|---|---|
| Target framework | `net11.0` |
| MonoGame | `3.8.7-preview.1` |
| Content Pipeline package | `MonoGame.Framework.Content.Pipeline` `3.8.7-preview.1` |
| Native build package | `MonoGame.Framework.Native` `3.8.7-preview.1` (`PrivateAssets=All`) |

## NuGet packages

The versions below reflect the current `FashionLite.Content.csproj`.

| Package | Version | Role |
|---|---:|---|
| `MonoGame.Framework.Content.Pipeline` | `3.8.7-preview.1` | MonoGame content pipeline APIs |
| `MonoGame.Framework.Native` | `3.8.7-preview.1` | Native build support; private to this project |
| `MonoGame.Library.FreeType` | `2.13.2.*` | MonoGame native/tool dependency |
| `MonoGame.Library.MojoShader` | `1.0.0.*` | Shader tool dependency |
| `MonoGame.Tool.Basisu` | `2.0.2.*` | Texture processing tool |
| `MonoGame.Tool.Crunch` | `1.0.4.*` | Texture compression tool |
| `MonoGame.Tool.Dxc` | `1.9.2607.*` | DirectX shader compiler tool |
| `MonoGame.Tool.FFmpeg` | `7.0.0.*` | Media processing tool |
| `MonoGame.Tool.FFprobe` | `7.0.0.*` | Media inspection tool |
| `AssimpNetter` | `6.0.5.0` | Managed Assimp binding; native/build assets excluded by the current reference |
| `MonoGame.Library.Assimp` | `6.0.5.*` | MonoGame Assimp native/tool library |
| `SharpGLTF.Core` | `1.0.7` | glTF/GLB document access |
| `YamlDotNet` | `18.1.2` | YAML serialization/parsing; explicit version selected to address the restore vulnerability warning |

Wildcard package versions are intentionally shown as declared in the project file; they are not a claim about the exact resolved patch version. Check the lock/restore output for the concrete resolved version.

## Build integration

- `BuildContent.targets` is imported by DesktopGL, Android, and iOS projects.
- The targets build this project and invoke its generated executable with the selected platform, source directory, output directory, and intermediate directory.
- Platform outputs must remain isolated. Never reuse compiled content produced for a different platform.
- The targets contain Android asset registration, iOS bundle-resource registration, publish handling, and a WebGL2-specific output branch.
- Although WebGL2 handling exists in the targets, `FashionLite.WebGL.csproj` currently does not import the targets. Treat WebGL integration as pending an explicit end-to-end validation decision.

## Asset pipeline conventions

- GLB (glTF 2.0 binary) is the target format for character, clothing, skeleton, and animation assets.
- FBX remains a source/authoring format and is handled by the offline Blender workflow unless a specific importer requirement is approved.
- Preserve node hierarchy, joints, skin weights, inverse bind matrices, animation clips/samplers/channels, and material/mesh relationships.
- Do not assume that a generic MonoGame model processor preserves all required skeletal data.
- Keep Blender automation and original source files under the repository-level `assets/` workflow.
- Do not automatically copy assets into `FashionLite.Core/Content/`; the established handoff is manual.
- The current targets read input from `src/FashionLite.Content/Assets`. This path must be reconciled with the established source asset and Core content handoff before implementing asset discovery. Do not create duplicate source-of-truth directories.

## Current implementation status

The project file and `BuildContent.targets` exist. The builder entry-point source was not present at the time this README was authored. Do not assume the command invoked by the targets is operational until the C# entry point is implemented and a complete platform build verifies the pipeline.
