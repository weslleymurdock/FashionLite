# Agent Instructions --- FashionLite Assets

These instructions apply to all content under `assets/`. Read
`assets/README.md` before inspecting, creating, modifying, or generating
3D assets.

## Scope and instruction precedence

1.  Read the repository-root `AGENTS.md`.
2.  Read this file (`assets/AGENTS.md`) and `assets/README.md`.
3.  When working on a character, read
    `assets/Chars/<Character>/character.json` and inspect the actual FBX
    files before assuming object, armature, or Action names.
4.  When integrating assets into an executable, also read the
    `AGENTS.md` beside that executable project's `.csproj` and its
    Content Pipeline README, if present.
5.  More specific executable-project instructions supplement these rules
    for MGCB integration; they do not override source preservation and
    asset-generation rules.

## Repository language and culture

-   Use **en-US** as the primary language/culture for repository
    documentation, source code, identifiers, comments, scripts,
    manifests, logs, and technical reports.
-   `pt-BR` is the primary/default language for the **game UI only**.
    This localization requirement does not apply to repository
    documentation or coding.
-   Keep technical names and generated metadata stable and in English.
    Do not translate technical documentation into Portuguese unless
    explicitly requested.

## Goal

Maintain a reusable Blender/Python pipeline that converts each
character's FBX sources into one consolidated multi-animation GLB, plus
independent clothing assets compatible with that character's canonical
skeleton.

## Mandatory rules

-   Never edit, overwrite, rename, or delete original FBX sources.
-   Never put temporary files or generated results inside
    `assets/Chars/<Character>/`, except the character manifest and
    character-specific source configuration/documentation.
-   Reusable scripts belong under `assets/Chars/pipeline/`.
-   Generated output belongs under
    `assets/Generated/Characters/<Character>/`.
-   Do not hardcode Sophie-specific names in generic scripts.
-   Discover characters from directories and manifests; do not maintain
    a hardcoded character list.
-   Never infer animation identity solely from filename, Action name, or
    the default Mixamo Action name `mixamo.com`.
-   Require unique logical IDs for clips and variants. Duplicates must
    produce explicit errors, never silent overwrites.
-   Preserve the base model, materials, UVs, hierarchy, and scale unless
    a transformation is documented and validated.
-   Do not assume that skinned FBX files for the same character have
    identical skeletons, bind poses, orientations, or scales.
-   Compare bone names and hierarchy, reference transforms, bind pose,
    weights, and axis conventions. Retarget only when required and
    record the operation.
-   Do not merge animation-source geometry into the base model. Import
    the Actions and discard redundant meshes only after confirming
    animation data was transferred.
-   Do not remove bones unless their irrelevance to deformation,
    animation, and attachments is demonstrated.
-   Do not reduce weights, alter topology, or simplify materials without
    measurable criteria and a report.
-   Generate validation reports and record errors per character/clip.
-   Make the pipeline repeatable: clean only generated output for the
    character being rebuilt, never its sources.
-   Do not use external model-generation services. Use local Blender,
    Python, MCP, and available skills.
-   Do not install Python or NuGet dependencies without first
    demonstrating the need and validating compatibility with the
    installed Blender, MonoGame Preview, and repository targets.

## Input data convention

Each character has `assets/Chars/<Character>/character.json`.

The manifest declares: - schema version; - character ID; - base source
file; - skeleton policy; - animation source list; - a unique logical
animation/variant ID for every clip; - expected Action name when
known; - loop flag and optional metadata.

Filenames are source paths only. IDs such as `idle.default`, `idle.v2`,
`walk.runway`, or `emote.greeting` identify clips to the game. Never
generate unstable IDs from filesystem enumeration order.

## Blender/Python pipeline

Implement small reusable scripts under `assets/Chars/pipeline/blender/`,
with shared helpers isolated under `common/`.

Expected responsibilities: - source inspection and report generation; -
manifest and file validation; - base-model and canonical-armature
identification; - animation import; - skeleton compatibility/retargeting
when required; - Action consolidation on the canonical armature; -
default-outfit extraction; - GLB export; - output re-import and
validation.

Use `bpy` and APIs supported by the Blender version installed in the
environment. Consult documentation for that exact installed version
before implementation. Do not depend on manual Blender UI operations.

The Blender MCP and installed skills may be used to inspect scenes,
execute operations, and diagnose results. Final logic must live in
versioned scripts that can run non-interactively, with explicit
arguments and meaningful exit codes.

## Character model and animations

-   One main GLB per character contains the body/base model, canonical
    skeleton, and every declared clip.
-   Preserve stable bone names and animation IDs in the sidecar
    manifest.
-   Confirm that all exported Actions actually appear as animations in
    the GLB.
-   Validate frame ranges, duration, FPS, interpolation, root motion,
    and transforms.
-   Do not assume the Action name survives as the exported animation
    name; inspect the re-imported GLB.
-   Define and document a root-motion policy: intentionally preserve or
    remove it, and do not mix conventions between clips.
-   Avoid duplicate armatures, meshes, and materials.
-   If GLB export does not preserve a required feature, stop and
    document the limitation before adopting a workaround.

## Clothing and skinning

-   Extract the initial outfit from skinned FBX files as independent
    pieces when the source geometry permits.
-   Do not assume each clothing item is already a separate object.
    Inspect meshes, material slots, vertex groups, and topology.
-   Preserve UVs, materials, vertex groups, weights, and armature
    relationships.
-   Create additional outfits as independent meshes bound to the same
    canonical skeleton.
-   Treat weight transfer from the default outfit as an initial step
    only; validate and correct weights, influence limits, and
    deformation.
-   Confirm compatible bind pose and joint identifiers/indices for every
    clothing piece.
-   Validate clothing against extreme poses from relevant clips,
    checking clipping, gaps, and deformation.
-   Do not modify the base body to hide clipping without recording the
    decision.
-   Runtime must equip/unequip pieces without replacing the skeleton or
    resetting the active `AnimationPlayer`.

## Output format

-   Consolidated format: GLB (binary glTF 2.0).
-   Main output:
    `assets/Generated/Characters/<Character>/<Character>.glb`.
-   Sidecar manifest: `<Character>.manifest.json`, containing IDs,
    exported names, durations, loop flags, FPS, and useful metadata.
-   Clothing: `Outfits/<Outfit>/<Piece>.glb`, using the same skeleton
    contract.
-   Reports: `Reports/`, including processed sources, hashes,
    validations, and warnings.
-   Generated output may be deleted and rebuilt; it is never the
    authoritative source.

## MonoGame and Content Pipeline

-   Use the repository's adopted MonoGame `3.8.7-preview.1` baseline,
    respecting the exact versions pinned in project files.
-   MonoGame's `OpenAssetImporter` supports `.gltf` and `.glb` through
    the Assimp integration in its Content Pipeline package.
-   Do not add another native Assimp distribution or directly reference
    `AssimpNetter` without evidence of need.
-   Do not assume the standard `OpenAssetImporter` plus `ModelProcessor`
    preserves every feature required by FashionLite's skinning,
    animation, and outfit runtime.
-   Create a proof of concept to inspect the imported DOM and prove the
    presence of meshes, joints, weights, inverse bind matrices, clips,
    samplers, materials, and textures.
-   If required data is lost in the Assimp/DOM path, evaluate a custom
    GLB importer using SharpGLTF. Add the package only after the proof
    demonstrates the need and its NuGet version is validated.
-   `FashionLite.Core` contains the shared runtime, not copies of
    assets.
-   Each executable project maintains its own MGCB and its own
    platform-specific processor/importer/serializer/reader. Share
    processing source code where practical without sharing incompatible
    compiled binaries.
-   Do not claim that MonoGame's standard `Model` implements the
    complete skinning/animation/outfit runtime.
-   MGCB builds run on the development host; serialized output and
    shaders must be compatible with the target graphics
    backend/platform.

## Executable-project integration

Integration is intentionally manual: 1. Generate and validate GLB under
`assets/Generated/Characters/`. 2. The user manually copies required
files into the executable project's `Content/` directory. 3. The agent
reads that executable project's `AGENTS.md`. 4. Configure its `.mgcb`
and exclusive processor. 5. Build and validate on the target, recording
evidence.

Do not automatically copy assets into DesktopGL, WebGL, Android, or iOS.
Do not introduce cross-project content synchronization scripts unless
explicitly requested.

## Validation and reporting

Before declaring a character ready: - inspect source files; - validate
the manifest and unique IDs; - validate skeleton compatibility for every
clip; - generate GLB; - re-import GLB and validate animations, skinning,
and materials; - validate clothing and weights; - generate a report; -
summarize generated files, warnings, limitations, and reproduction
commands.

If any validation fails, do not mark the character as ready or hide the
issue with a silent fallback.

## Git

-   Do not commit, push, merge, or rebase.
-   Do not add large generated files to Git without checking repository
    versioning rules.
-   Do not modify files outside `assets/` while preparing assets, except
    when the task explicitly requests MonoGame project integration.
