# Agent Instructions — FashionLite.iOS

## Project scope

This project is the iOS executable host for FashionLite. It owns iOS application startup, UIKit lifecycle integration, signing, bundle configuration, and iOS packaging. Shared game logic belongs in Core.

## Architecture

- Instantiate the shared `FashionLite.Core.MainGame` through the iOS application lifecycle.
- Keep UIKit and iOS-specific APIs in this project; do not introduce them into Core.
- Reference `FashionLite.Core` as the runtime dependency.
- Import `../FashionLite.Content/BuildContent.targets` for build-time content compilation. Do not add a runtime `ProjectReference` to `FashionLite.Content`.
- Use `MonoGamePlatform=iOS` for the builder invocation.
- Use the shared builder and its platform-aware packaging integration. Do not duplicate common processors in this project.

## Dependencies and target

- Target framework: `net11.0-ios`.
- Minimum supported iOS version: `15.0`.
- MonoGame package: `MonoGame.Framework.iOS` `3.8.7-preview.1`.
- Keep signing and bundle configuration here; do not move it into Core or Content.

## Content and packaging

- Generated content must be registered as iOS bundle resources by the shared targets.
- Preserve the expected `Content/` relative path so Core can load content consistently.
- Do not manually copy or commit generated content.
- Keep asset semantics consistent across platforms, especially skeletons, skin weights, inverse bind matrices, and animation clips.

## Validation

- Build on a supported macOS host with the matching .NET iOS workload and Xcode.
- Do not use the Debian solution filter as evidence that iOS builds successfully; iOS is intentionally excluded from Debian validation.
- Verify the resulting app bundle contains generated resources and that runtime loading succeeds.
- Do not commit, push, or modify unrelated files unless explicitly requested.
