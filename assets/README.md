# FashionLite --- 3D Assets

This directory contains character source assets, the Blender/Python
pipeline, and consolidated GLB assets prepared for manual integration
into MonoGame projects.

## Purpose

Maintain one source of truth for each character and avoid duplicating
source assets across platforms. Original FBX files remain untouched.
Blender consolidates each character into a GLB containing its canonical
skeleton and multiple animations. Each executable project manually
receives the generated files in its own `Content/` directory and
processes them with its platform-specific MGCB pipeline.

## Repository language and game localization

-   **Repository documentation, source code, identifiers, comments,
    scripts, manifests, logs, and technical reports:** use `en-US` as
    the primary language and culture.
-   **Game UI localization:** `pt-BR` is the primary/default
    user-interface language. This is a game localization decision only;
    it does not change the repository's documentation or coding
    language.
-   Add other UI cultures through the game's localization system without
    translating technical repository documentation unless explicitly
    requested.

## Technical decisions

-   **Sources:** Mixamo FBX exports, initially all skinned, preserved
    unchanged under `Chars/<Character>/`.
-   **Consolidation:** Blender Python scripts using `bpy`. Never edit
    original FBX files in place.
-   **Consolidated character format:** binary glTF 2.0 (`.glb`),
    containing geometry, materials, embedded textures where practical,
    armature, and all selected Actions/animation clips.
-   **Animation identity:** each clip has a unique logical ID
    independent of its source filename or Mixamo Action name. Variants
    must never overwrite each other.
-   **Clothing:** canonical body/skeleton separated from clothing
    pieces. Extract the original outfit as the default outfit;
    additional outfits are independent skinned meshes bound to the same
    skeleton.
-   **Shared runtime:** `FashionLite.Core` owns common skeleton,
    skinning, clips, animation player, and outfit runtime
    contracts/implementation.
-   **Platform builds:** each executable project owns its MGCB
    configuration and platform-specific importer/processor/reader
    implementation as needed. Processing happens during that platform's
    content build.
-   **GLB distribution:** after generation, manually copy files from
    `Generated/` into the target executable project's `Content/`
    directory. Do not create automatic cross-project asset copies.
-   **Immutable sources:** pipeline execution must not modify, rename,
    or delete original FBX files.

## Directory layout

The following is the intended target structure. Directories that do not
exist yet should be created as the pipeline is implemented.

``` text
assets/
├── AGENTS.md
├── README.md
├── Chars/
│   ├── pipeline/
│   │   ├── blender/
│   │   │   ├── inspect_character.py
│   │   │   ├── validate_character.py
│   │   │   ├── merge_animations.py
│   │   │   ├── extract_default_outfit.py
│   │   │   ├── export_character.py
│   │   │   └── common/
│   │   └── schemas/
│   │       └── character.schema.json
│   ├── Sophie/
│   │   ├── character.json
│   │   ├── Angry.fbx
│   │   ├── Dwarf Idle.fbx
│   │   ├── Female Walk.fbx
│   │   ├── Hip Hop Dancing.fbx
│   │   └── Standing Greeting.fbx
│   └── <OtherCharacter>/
│       ├── character.json
│       └── *.fbx
├── Generated/
│   └── Characters/
│       └── Sophie/
│           ├── Sophie.glb
│           ├── Sophie.manifest.json
│           ├── Outfits/
│           │   └── Default/
│           │       ├── Top.glb
│           │       ├── Bottom.glb
│           │       └── Shoes.glb
│           └── Reports/
└── README.md
```

Reusable scripts belong under `Chars/pipeline/`. Character-specific data
and configuration belong in each character's `character.json`.
`Generated/` is derived output and may be recreated. Never place
generated output inside source-character directories.

## Character manifest and animation variants

Each character explicitly declares its base model, source FBX files, and
animation IDs. Do not use the source filename as the final clip
identifier: Mixamo may provide multiple versions of an animation with
the same display name.

Illustrative `Chars/Sophie/character.json`:

``` json
{
  "schemaVersion": 1,
  "characterId": "Sophie",
  "baseSource": "Standing Greeting.fbx",
  "skeletonPolicy": "canonical-base",
  "animations": [
    {
      "id": "idle.dwarf",
      "source": "Dwarf Idle.fbx",
      "action": "mixamo.com",
      "loop": true
    },
    {
      "id": "locomotion.walk.female",
      "source": "Female Walk.fbx",
      "action": "mixamo.com",
      "loop": true
    },
    {
      "id": "emote.angry",
      "source": "Angry.fbx",
      "action": "mixamo.com",
      "loop": false
    },
    {
      "id": "dance.hip-hop",
      "source": "Hip Hop Dancing.fbx",
      "action": "mixamo.com",
      "loop": true
    }
  ]
}
```

This example does not assert that `Standing Greeting.fbx` is necessarily
the best base model. The agent must inspect all five FBX files and
recommend the source with the most suitable mesh, armature, reference
pose, and materials. Finalize the manifest only after that inspection.

IDs must be stable, unique, and independent of filenames. If two sources
represent variants of the same animation, assign distinct IDs such as
`idle.v1` and `idle.v2`. Duplicate IDs must fail validation rather than
silently overwrite clips.

## Blender/Python pipeline

The pipeline should be repeatable and deterministic to the extent
supported by Blender and the exporters:

1.  Discover character directories containing `character.json` under
    `Chars/`.
2.  Validate manifests, paths, and source files.
3.  Start from a clean Blender scene for each character.
4.  Import and inspect source FBX files.
5.  Select the canonical armature and record its hierarchy, bind pose,
    scale, and orientation.
6.  Compare every animation source against the canonical skeleton:
    names, hierarchy, transforms, reference pose, orientation, and
    scale.
7.  Retarget only when necessary and explicitly; never assume
    compatibility solely because files came from the same Mixamo
    character.
8.  Import each source Action onto the canonical armature, preserving
    logical IDs and frame ranges.
9.  Remove duplicate source geometry after confirming animation data has
    been transferred.
10. Validate continuity, duration, keyframes, transforms, and absence of
    duplicate Actions.
11. Extract the original outfit as independent clothing pieces,
    preserving UVs, materials, vertex groups, and weights.
12. Export the consolidated character and clothing pieces to GLB.
13. Re-import generated GLB files into a validation scene and verify
    armature, skins, materials, and animations.
14. Generate an output manifest, validation report, and source hashes.

The agent should use Blender, `bpy`, the configured Blender MCP, and
available Blender skills. Automation must live in versioned Python
scripts under this directory. MCP is for operating/inspecting Blender,
not a replacement for reproducible scripts.

## Clothing and outfit swapping

-   Each character has one canonical skeleton.
-   The body mesh and clothing pieces are separate resources.
-   Identify and extract the original skinned outfit as the default
    outfit without losing weights, UVs, or materials.
-   Each additional outfit is an independent mesh bound to the same
    skeleton.
-   Transferring weights from the default outfit is a starting point,
    not a guarantee; validate and correct weights around deforming
    regions.
-   Every clothing piece must preserve compatible bone identifiers and
    bind pose.
-   Runtime swaps or combines equipped meshes without replacing the
    skeleton or resetting the active `AnimationPlayer` state.
-   Validate clipping, gaps, intersections, and deformation in extreme
    poses.

Suggested logical output:

``` text
Generated/Characters/Sophie/
├── Sophie.glb
├── Sophie.manifest.json
└── Outfits/
    ├── Default/
    │   ├── Top.glb
    │   ├── Bottom.glb
    │   └── Shoes.glb
    └── ...
```

Determine the exact split into `Top`, `Bottom`, and `Shoes` from the
actual source geometry. Do not assume the FBX contains separate objects
for each clothing piece.

## Manual MGCB integration

After generation and validation:

1.  Manually copy `Generated/Characters/<Character>/` into the
    `Content/` directory of the executable project being prepared.
2.  Configure that project's `.mgcb` to reference the copied GLB files.
3.  Associate that project's custom importer/processor as appropriate.
4.  Build platform-specific content artifacts.
5.  Never copy compiled content artifacts from one platform to another.
6.  Do not add automatic asset-copy steps between projects.

Each executable project must have an `AGENTS.md` beside its `.csproj`,
documenting its MGCB setup, references, and content processing. The
repository-root `AGENTS.md` defines the instruction-reading order for
global and project-specific guidance.

## MonoGame, Assimp, and dependencies

### What the Assimp integration in MonoGame provides

The MonoGame `3.8.7-preview.1` Content Pipeline package provides the
`OpenAssetImporter`, which accepts `.gltf` and `.glb` through the Assimp
integration. Therefore, do **not** add another Assimp wrapper or native
Assimp distribution for the initial GLB import path.

Let MonoGame's Content Pipeline package manage its transitive
dependencies, including the Assimp-related packages used by that
release. Do not reference those implementation dependencies directly
without a demonstrated need.

### What Assimp does not provide by itself

The standard importer and `ModelProcessor` must not be assumed to
implement the complete FashionLite animated-character runtime. The game
needs its own data and behavior for:

-   skeleton hierarchy and joint data;
-   vertex joint indices and weights;
-   inverse bind matrices/bind pose;
-   animation clips, samplers, channels, and interpolation;
-   per-frame pose evaluation and hierarchical transforms;
-   skinning matrices and shaders;
-   clothing-to-skeleton binding and mesh swapping;
-   materials and textures compatible with each graphics backend.

The standard MonoGame `Model` is not, by itself, the complete runtime
contract required for skinning and outfit swapping.

### Recommended processing architecture

-   `FashionLite.Core`: platform-independent runtime types and behavior
    for skeleton, skinned mesh, animation clips/player/controller, and
    outfit/equipment.
-   Each executable project: its own Content Pipeline assembly with the
    importer/processor/serializer/reader required by that target. Common
    source code may be shared when it does not compromise
    platform-specific behavior, but each project retains its own MGCB
    configuration and content build.
-   The MonoGame/Assimp importer may be used as the first GLB-reading
    step and to convert source data into the Content Pipeline DOM. A
    custom processor must extract and serialize the data needed by
    FashionLite runtime.
-   If the MonoGame importer/DOM discards any required glTF feature (for
    example skinning, animation, materials, or embedded textures),
    implement a custom importer that reads GLB directly with a
    specialized glTF library.

### Additional dependency: conditional decision

Do not add `SharpGLTF`, a direct `AssimpNetter` reference, or another
package preemptively. First create a proof of concept using the MonoGame
`3.8.7-preview.1` `OpenAssetImporter` with `Sophie.glb`. Verify that the
processor receives all required meshes, joints, weights, inverse bind
matrices, animations, and materials.

If the proof demonstrates data loss, evaluate **SharpGLTF** as a .NET
glTF/GLB reader for the custom importer. In that case, pin a validated
NuGet version and document why it is required. Do not use two readers
without a demonstrated need.

The transitive `AssimpNetter` dependency used by MonoGame must not be
mistaken for a complete runtime animation API. Runtime animation and
shaders remain FashionLite responsibilities.

## Asset acceptance criteria

A character is ready for integration only when:

-   [ ] All original FBX sources remain unchanged.
-   [ ] The base model and canonical armature are identified.
-   [ ] Every clip has a unique ID and explicit variant identity.
-   [ ] All animations have been validated against the same skeleton.
-   [ ] The main GLB contains no duplicate geometry from
    animation-source FBX files.
-   [ ] The original outfit has been extracted as the default outfit.
-   [ ] Clothing weights, joints, and bind pose have been validated.
-   [ ] The generated GLB has been re-imported and inspected
    successfully.
-   [ ] A validation report has been generated with no blocking errors.
-   [ ] MGCB integration has been tested on each supported platform
    before claiming full support.

## References

-   [MonoGame --- Content Pipeline
    overview](https://docs.monogame.net/articles/getting_to_know/whatis/content_pipeline/CP_Overview.html)
-   [MonoGame --- Standard Content Importers and
    Processors](https://docs.monogame.net/articles/getting_to_know/whatis/content_pipeline/CP_StdImpsProcs.html)
-   [MonoGame --- Custom Importers and
    Processors](https://docs.monogame.net/articles/getting_to_know/whatis/content_pipeline/CP_AddCustomProcImp.html)
-   [MonoGame --- Content Pipeline
    DOM](https://docs.monogame.net/articles/getting_to_know/whatis/content_pipeline/CP_DOM.html)
-   [glTF 2.0
    specification](https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html)
-   [Blender Python API](https://docs.blender.org/api/current/)
