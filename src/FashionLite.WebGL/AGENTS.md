# Agent Instructions — FashionLite.WebGL

## Project scope

This project is the browser/WebAssembly executable host for FashionLite. It owns browser startup and WebGL2 integration. Shared game behavior belongs in Core.

## Architecture

- Start the shared `FashionLite.Core.MainGame` through `MonoGame.Runtime.Browser.WebGL2` and its browser game host.
- Keep browser/WASM-specific APIs and startup here; do not introduce them into Core.
- Reference `FashionLite.Core` as the runtime dependency.
- Do not add native Assimp/importer dependencies to this runtime.
- The current project does not import `FashionLite.Content/BuildContent.targets`. Do not add the import until a complete browser-WASM content build and runtime loading test has been demonstrated.
- The shared `BuildContent.targets` contains a WebGL2 output branch, but the existence of that branch alone is not proof that the full content pipeline is supported or operational for this project.
- If WebGL content compilation is enabled later, use the exact platform identifier expected by the target (`WebGL2`) and validate static web asset output, publish output, and browser loading.

## Dependencies and target

- Target framework: `net11.0`.
- Runtime identifier: `browser-wasm`.
- MonoGame packages are pinned to `3.8.7-preview.1`.
- Keep browser-compatible dependencies only. Avoid P/Invoke, native libraries, filesystem assumptions, and APIs unavailable in WebAssembly.

## Asset/runtime constraints

- Core owns shared GLB/animation runtime behavior.
- Browser runtime must consume browser-compatible generated content; do not attempt to load native Assimp or host-only importer binaries.
- Preserve skeleton, skinning, inverse bind matrices, and animation data across browser and native targets.
- Do not introduce duplicate asset sources or automatic copying outside the established asset workflow.

## Validation

- Build with the WebAssembly workload and validate the published `wwwroot` output.
- Run the application in a browser and verify content fetch/load behavior.
- A successful .NET compilation does not prove browser asset loading, graphics compatibility, or runtime support.
- Do not commit, push, or modify unrelated files unless explicitly requested.
