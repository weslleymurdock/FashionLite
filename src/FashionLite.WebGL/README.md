# FashionLite.WebGL

## Purpose

WebGL is FashionLite's browser/WebAssembly executable. It hosts the shared `FashionLite.Core.MainGame` through MonoGame's browser WebGL2 runtime.

## Target framework and engine

| Component | Version / setting |
|---|---|
| Target framework | `net11.0` |
| Runtime identifier | `browser-wasm` |
| MonoGame | `3.8.7-preview.1` |
| Framework package | `MonoGame.Framework.Native` `3.8.7-preview.1` |
| Browser runtime package | `MonoGame.Runtime.Browser.WebGL2` `3.8.7-preview.1` |

## NuGet packages

| Package | Version | Purpose |
|---|---:|---|
| `MonoGame.Framework.Native` | `3.8.7-preview.1` | MonoGame framework/native build assets |
| `MonoGame.Runtime.Browser.WebGL2` | `3.8.7-preview.1` | Browser WebGL2 host/runtime |

The project references `FashionLite.Core` for the shared game implementation.

## Content Builder status

The project currently does not import `../FashionLite.Content/BuildContent.targets`. The shared targets file does contain a WebGL2-specific output branch that directs generated content into `wwwroot` and integrates it with Static Web Assets.

Do not treat that target branch as proof of complete WebGL pipeline support. Enabling it requires an explicit platform configuration and an end-to-end build/publish/browser test. If enabled, the platform identifier expected by the current targets is `WebGL2`.

## Browser constraints

- Do not add AssimpNetter or other native host importer binaries to this runtime.
- Keep runtime dependencies compatible with `browser-wasm`.
- Avoid native P/Invoke and host filesystem assumptions.
- Validate generated assets are published as static web assets and can be fetched by the browser.
- Shared character and animation data must preserve the same semantics as DesktopGL, Android, and iOS.

## Current state

The project uses `FashionLite.Core.MainGame` and the MonoGame Browser WebGL2 runtime. Content Builder integration remains unenabled pending end-to-end validation.
