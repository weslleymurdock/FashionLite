# FashionLite.Android

## Purpose

Android is the Android application executable for FashionLite. It hosts the shared `FashionLite.Core.MainGame` and owns Android application lifecycle and packaging.

## Target framework and engine

| Component | Version / setting |
|---|---|
| Target framework | `net11.0-android` |
| Minimum Android API | `28.0` |
| MonoGame | `3.8.7-preview.1` |
| Framework package | `MonoGame.Framework.Android` `3.8.7-preview.1` |

## NuGet packages

| Package | Version | Purpose |
|---|---:|---|
| `MonoGame.Framework.Android` | `3.8.7-preview.1` | Android game runtime |

The shared runtime is referenced through `FashionLite.Core.csproj`. The legacy `MonoGame.Content.Builder.Task` package is intentionally absent.

## Content Builder integration

The project imports:

```xml
<Import Project="../FashionLite.Content/BuildContent.targets" />
```

The builder platform selector must be `MonoGamePlatform=Android`. The shared target registers generated content as Android assets under the expected `Content/` path.

Do not add a runtime project reference to `FashionLite.Content`; the builder is invoked by MSBuild at build time.

## Project references

- `FashionLite.Core`: shared game runtime and `MainGame`.

## Packaging requirements

- Generated content must be included in the APK/AAB through the target's Android asset integration.
- Do not manually duplicate generated files or commit platform build outputs.
- Verify actual package contents and runtime `ContentManager` loading; successful compilation alone is insufficient.
- Character meshes, skeletons, skin weights, inverse bind matrices, and animation semantics must remain consistent with other targets.

## Current configuration notes

The project imports the shared targets. Verify that `MonoGamePlatform` is explicitly set to `Android` before using platform-specific content compilation. Confirm the Android workload is installed before attempting a local build.
