# FashionLite.iOS

## Purpose

iOS is the iOS application executable for FashionLite. It hosts `FashionLite.Core.MainGame` and owns UIKit application lifecycle, code signing, and app-bundle packaging.

## Target framework and engine

| Component | Version / setting |
|---|---|
| Target framework | `net11.0-ios` |
| Minimum iOS version | `15.0` |
| MonoGame | `3.8.7-preview.1` |
| Framework package | `MonoGame.Framework.iOS` `3.8.7-preview.1` |

## NuGet packages

| Package | Version | Purpose |
|---|---:|---|
| `MonoGame.Framework.iOS` | `3.8.7-preview.1` | iOS game runtime |

The shared runtime is referenced through `FashionLite.Core.csproj`. The legacy `MonoGame.Content.Builder.Task` package is intentionally absent.

## Content Builder integration

The project imports:

```xml
<Import Project="../FashionLite.Content/BuildContent.targets" />
```

The builder platform selector must be `MonoGamePlatform=iOS`. The shared target registers generated files as iOS bundle resources under the expected `Content/` path.

Do not add a runtime project reference to `FashionLite.Content`; it is a build-time executable invoked by MSBuild.

## Project references

- `FashionLite.Core`: shared game runtime and `MainGame`.

## Packaging and validation

- Generated content must be included in the application bundle as bundle resources.
- Validate the app bundle and runtime content loading, not just compilation.
- Build on macOS with the required .NET iOS workload and Xcode.
- Debian validation excludes this project because the iOS workload is unavailable there.
- Do not commit generated build artifacts.
