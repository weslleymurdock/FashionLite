# Agent Instructions — FashionLite.Content

## Project scope

This project is the shared, build-time MonoGame Content Builder application. It owns content compilation orchestration and custom C# content processors/importers. It is not part of the shipped game runtime.

## Integration model

- Platform executables import `BuildContent.targets`; they do not add a runtime `ProjectReference` to this project.
- The imported targets build and invoke this project for the executable's selected `MonoGamePlatform`.
- The shared builder is invoked independently for each target platform. Keep platform-specific behavior explicit and deterministic.
- Do not move `MainGame`, gameplay logic, runtime asset loading, or platform application startup into this project.
- Do not create separate duplicated builder projects for each TFM unless a concrete MonoGame limitation requires it and the architecture is explicitly revised.

## Pipeline implementation rules

- Implement the builder entry point and pipeline configuration in C# using the APIs available in MonoGame `3.8.7-preview.1`. Verify exact APIs against the installed package/reference assemblies; do not invent namespaces, processor attributes, command-line switches, or extension points.
- Keep importers/processors small, focused, and deterministic. Separate parsing, validation, transformation, and platform output concerns.
- Use the selected `MonoGamePlatform` as the source of platform-specific decisions. Never infer the target platform from the host operating system.
- Ensure generated content is isolated per executable and per configuration/intermediate output. Do not share compiled XNB/native outputs across platforms.
- Preserve the data required by FashionLite's runtime: node hierarchy, skeleton/joint identity, skin weights, inverse bind matrices, animation clips, samplers, channels, and mesh/material relationships.
- Do not flatten or discard skeleton/animation information merely to make an asset pass through a generic model processor.
- GLB is the target input/interchange format for generated game assets. FBX is an authoring/source format handled by the offline Blender workflow unless a documented pipeline requirement says otherwise.
- Validate imported GLBs and report unsupported features clearly. Fail the build for invalid required data rather than silently producing incomplete character assets.

## Asset source contract

- Repository-level `assets/` is the authoring/source workflow; Blender scripts and original FBX files remain there.
- The established manual asset handoff into `FashionLite.Core/Content/` must not be automated or duplicated without explicit approval.
- The current `BuildContent.targets` uses `$(MSBuildThisFileDirectory)Assets` as its input directory. The relationship between that directory and the established Core content handoff is not yet fully reconciled. Do not silently change source paths, copy files, or create competing asset roots; document and resolve the contract before implementing asset discovery.

## Dependency rules

- `MonoGame.Framework.Content.Pipeline` is pinned to `3.8.7-preview.1`.
- `MonoGame.Framework.Native` is pinned to `3.8.7-preview.1` with `PrivateAssets=All`.
- Current pipeline tool packages and versions are documented in this project's README. Keep them synchronized with the csproj.
- `SharpGLTF.Core` is used for glTF/GLB access in the build tool. `SharpGLTF.Runtime` belongs to the shared runtime project.
- `AssimpNetter` and `MonoGame.Library.Assimp` involve native importer/tooling components. Keep them build-time only; do not leak native runtime dependencies into Core or WebAssembly.
- `YamlDotNet` is a direct dependency at the version recorded in the csproj to keep the selected YAML dependency version explicit and address the vulnerability warning observed during restore.
- Do not add another package when an existing package already supplies the required capability. Verify package compatibility with .NET 11 and the host OS.

## MSBuild target rules

- Preserve the existing `BuildContent.targets` contract unless a change is required and validated.
- The target currently restores/builds the builder, invokes it with source/output/intermediate paths, and wires generated files into DesktopGL, Android, iOS, and WebGL2-specific item flows.
- The target currently contains WebGL2 output handling, but `FashionLite.WebGL.csproj` does not currently import it. Do not change that project's integration without a deliberate, tested decision.
- Ensure Android assets and iOS bundle resources are registered using the appropriate MSBuild item types.
- Ensure publish output includes generated content for supported targets.
- Never write generated platform content into the source asset tree.

## Validation

- Validate the builder project independently first.
- Validate each executable target separately, passing the intended `MonoGamePlatform`.
- Run Debian validation with `FashionLite.Debian.slnf`; do not attempt the iOS workload on Debian.
- Verify generated output paths and packaging for each platform. A successful builder compilation alone does not prove the assets are packaged or loadable.
- Do not commit, push, or modify unrelated files unless explicitly requested.
