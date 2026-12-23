# Agent Instructions — FashionLite.Android

## Project scope

This project is the Android executable host for FashionLite. It owns Android application startup, lifecycle, manifest/application identity, Android packaging, and Android-specific integration. Shared game logic belongs in Core.

## Architecture

- Instantiate the shared `FashionLite.Core.MainGame` through the Android-compatible MonoGame lifecycle.
- Keep Android APIs and lifecycle integration here; do not leak them into Core.
- Reference `FashionLite.Core` as the runtime dependency.
- Import `../FashionLite.Content/BuildContent.targets` for build-time content compilation. Do not add a runtime `ProjectReference` to `FashionLite.Content`.
- Use `MonoGamePlatform=Android` for the builder invocation.
- Let the shared builder own importers/processors. Add platform-specific behavior only where Android packaging or format constraints require it.

## Dependencies and target

- Target framework: `net11.0-android`.
- Minimum supported Android platform version: `28.0`.
- MonoGame package: `MonoGame.Framework.Android` `3.8.7-preview.1`.
- Do not reintroduce `MonoGame.Content.Builder.Task` or the legacy MGCB pipeline.

## Content and packaging

- Generated content must be registered as Android assets by the shared targets and packaged under the expected `Content/` path.
- Do not copy generated content manually into the Android project or commit build outputs.
- Validate that content is present in the APK/AAB and can be loaded by Core at runtime.
- Preserve character skeleton, skinning, and animation data identically to other platforms; platform output differences must not change asset semantics.

## Validation

- Validate with the Android workload and an Android build/publish.
- On Debian, use the Debian solution filter for the projects it includes; do not assume Android workload availability merely because DesktopGL builds.
- Do not commit, push, or modify unrelated files unless explicitly requested.
