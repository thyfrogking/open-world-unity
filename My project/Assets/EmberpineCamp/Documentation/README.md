# Emberpine Camp — stylized forest camp kit (v1)

A small, complete forest campsite in a chunky "cute cube" style: 22 original models (23 prefabs), one shared
texture atlas, one material, two looping animations, two demo scenes.

Tested with **Unity 6000.4.3f1 + Universal Render Pipeline 17.4** (Windows). Other versions and pipelines were not tested.

## Table of contents
- [Quick start](#quick-start)
- [Contents](#contents)
- [Modular rules](#modular-rules)
- [Material and textures](#material-and-textures)
- [Animation](#animation)
- [Static flags and LOD](#static-flags-and-lod)
- [Known limitations](#known-limitations)
- [Changelog](#changelog)

## Quick start
1. Make sure the project uses URP (the demo scenes use a URP Volume for bloom).
2. Import the package. Open `Scenes/EP_Demo_Camp` (composed camp) or `Scenes/EP_Showcase` (one of each prefab, labelled).
3. Drag prefabs from `Prefabs/` into your scene. All prefabs share `Materials/EP_Atlas_Lit`.

## Contents
| Prefab | Use | Size (m, W x H x D) | Triangles | Collider |
| --- | --- | --- | --- | --- |
| EP_PineTree | Main forest tree | 3.13 x 5.63 x 3.13 | 283 | Capsule (trunk) |
| EP_BirchTree | Light accent tree | 3.22 x 3.88 x 2.42 | 226 | Capsule (trunk) |
| EP_PineTreeClassic | Pine with crisp tiered edges (used in the demo camp) | 3.13 x 5.63 x 3.13 | 172 | Capsule (trunk) |
| EP_BirchTreeClassic | Birch with crisp edge-lit canopy (used in the demo camp) | 3.22 x 3.88 x 2.42 | 226 | Capsule (trunk) |
| EP_ChoppingStump | Stump with an axe | 1.66 x 1.72 x 1.63 | 123 | Box |
| EP_FallenLog | Mossy log, obstacle / seat | 3.47 x 1.19 x 1.00 | 134 | Box |
| EP_Boulder | Landmark rock | 3.16 x 1.74 x 1.93 | 130 | Convex mesh |
| EP_SmallStones | Ground scatter | 1.58 x 0.49 x 1.18 | 80 | none |
| EP_BerryBush | Bush with berries | 2.39 x 1.06 x 1.96 | 134 | Box |
| EP_Fern | Ground scatter | 1.39 x 0.49 x 1.45 | 179 | none |
| EP_MushroomCluster | Ground scatter | 1.39 x 0.80 x 0.92 | 250 | none |
| EP_Tent | A-frame canvas tent, door faces +Z | 2.24 x 1.62 x 4.35 (incl. guy ropes) | 242 | Box (body only) |
| EP_Campfire | Animated flames + flickering point light | 1.96 x 1.10 x 1.97 | 250 (3 meshes) | Box |
| EP_CookingTripod | Pot on a tripod, same pivot as the campfire | 2.28 x 2.52 x 2.39 | 120 | none |
| EP_LogBench | Seat height 0.50 m | 2.25 x 0.50 x 0.58 | 48 | Box |
| EP_CampLantern | Glowing lantern + small point light | 0.31 x 0.56 x 0.31 | 106 | Box |
| EP_LanternPost | Swaying hook with a nested EP_CampLantern | 1.11 x 2.31 x 0.54 | 88 (+ lantern) | Capsule (post) |
| EP_SupplyCrate | Exactly 0.75 m cube, stacks on a 0.75 m grid | 0.75 x 0.75 x 0.75 | 143 | Box |
| EP_TrailSign | Two arrow boards with tent / pine pictograms | 2.23 x 1.88 x 0.34 | 94 | Capsule (post) |
| EP_FenceSegment | Modular rail fence, 2 m | 2.03 x 1.00 x 0.25 | 54 | Box |
| EP_FenceEndPost | Closes the last segment | 0.25 x 1.00 x 0.25 | 34 | Box |
| EP_PlankPath | Modular boardwalk tile | 1.50 x 0.25 x 2.00 | 116 | Box |
| EP_GroundTile | Grass block, top surface at y = 0 | 4.00 x 0.25 x 4.00 | 10 | Box |

Total for one of each model: about 3.3k triangles. The demo camp scene measures are printed by the build report.

## Modular rules
- **Scale:** 1 unit = 1 m. Pivots sit at the base centre, except the fence (pivot = post centre) and the ground tile (pivot = top centre).
- **Fence:** rails grow from the post toward the prefab's local **-X**. Place the next segment 2 m along local -X and finish the run with `EP_FenceEndPost` at the last 2 m step.
- **Plank path:** tiles are 2.00 m long on local Z; place them every 2 m. Joint gaps match the gaps between planks.
- **Ground tile:** 4 x 4 m, place on a 4 m grid. Only the top and the sides are visible; the bottom face is removed.
- **Supply crate:** exact 0.75 m cube; stack or line them on a 0.75 m grid without overlap.
- **Campfire + tripod:** place both at the same position; the pot hangs above the animated flame.
- **Lantern post:** the lantern is a nested `EP_CampLantern` under the `hang` node, so it swings with the animation.

## Material and textures
- `emberpine_albedo.png`: 1024 x 512 atlas, Box UV layout, 16 texels per metre. Import: Point filter, mipmaps on, high-quality compression.
- `emberpine_emission.png` uses the same UVs: only flames, embers and lantern glass have emissive regions. Emission intensity is set on the material.
- The look is stylized and pixel-textured. The material uses no smoothness, specular highlights or reflections.
- All prefabs share one material. GPU instancing is enabled on the material. Actual batching and rendering performance depend on the scene and render pipeline settings.

## Animation
- `EP_Campfire`: `campfire_flicker` loop, 1.2 s. It moves the flame nodes only (scale/rotation/position).
- `EP_LanternPost`: `lantern_sway` loop, 3.0 s, on the `hang` node.
- Both use a generic Animator with a one-state controller in `Animations/`. Culling mode is *Cull Completely*.
- `Scripts/EmberpineLightFlicker.cs` is optional. It varies the intensity of the point light.

## Static flags and LOD
- Prefabs are supplied with Static flags disabled. Configure individual Static flags for objects that remain stationary in your scene, according to your lighting, batching and occlusion setup.
- Keep animated or movable objects out of static-only workflows. Collider availability is listed in the Contents table; add suitable colliders where your gameplay requires them.
- No LODs are included. Individual model triangle counts range from 10 to 283. Profile your target scene and hardware to determine whether additional LODs are useful.

## Known limitations
- URP is required. Built-in Render Pipeline and HDRP are not supported by this release.
- The demo scenes use realtime lighting; lightmaps were not baked.
- The source files (Blockbench `.bbmodel`) are distributed separately from this Unity package.

## Changelog
- **1.2:** The 1.0 tree style is back as `EP_PineTreeClassic` and `EP_BirchTreeClassic`, and the demo camp uses it. The 1.1 trees (`EP_PineTree`, `EP_BirchTree`) stay as an alternative look. No other model changed.
- **1.1:** Tree foliage textures revised. Pine and birch leaves use leaf-clump patterns with highlights toward the upper left, replacing the old edge stripes and teeth. The pine has small drooping bough clumps under each tier. Greens were retuned to the scene palette. No other model changed.
- **1.0:** First release.
