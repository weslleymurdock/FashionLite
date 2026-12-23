# FashionLite.DesktopGL

## Purpose

DesktopGL is the desktop executable host. Its entry point creates and runs `FashionLite.Core.MainGame`. Shared gameplay and rendering behavior remain in Core.

## Target framework and engine

| Component | Version / setting |
|---|---|
| Target framework | `net11.0` |
| MonoGame | `3.8.7-preview.1` |
| Framework package | `MonoGame.Framework.DesktopGL` `3.8.7-preview.1` |
| Shared runtime | `FashionLite.Core` project reference |

## NuGet packages

| Package | Version | Purpose |
|---|---:|---|
| `MonoGame.Framework.DesktopGL` | `3.8.7-preview.1` | DesktopGL game runtime |

The project currently does not reference `MonoGame.Content.Builder.Task`; the legacy MGCB task is intentionally not used.

## Content Builder integration

The project imports:

```xml
<Import Project="../FashionLite.Content/BuildContent.targets" />
```

This invokes the shared `FashionLite.Content` builder during the build. The intended platform selector is `MonoGamePlatform=DesktopGL`. The builder emits content specifically for this target's output and intermediate directories.

Do not add a `ProjectReference` to the builder. It is a build-time executable invoked by the imported targets, not a runtime library.

## Project references

- `FashionLite.Core`: shared game runtime and `MainGame`.

## Runtime content

The game loads content from its `Content` root. Keep generated files out of source control and ensure output layout matches the paths requested by Core's `ContentManager`.

## Current configuration notes

The current project file imports the shared targets. Verify that the platform property is explicitly set to `DesktopGL` before relying on platform-specific content compilation. The builder entry point and end-to-end content build must also be validated before treating the pipeline as complete.
