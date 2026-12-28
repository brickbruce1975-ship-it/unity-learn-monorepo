# Creative Core — Code Companion

Code helpers for the [Creative Core pathway](https://learn.unity.com/pathway/creative-core) (Beginner · 10 weeks · +3000 XP) — the no-code creative track: shaders & materials, lighting, animation, VFX, cameras, post-processing, audio, UI and prototyping, all applied to a guided project.

Creative Core is mostly Editor-driven, so this repo gives you (a) the full [curriculum tracker](docs/CURRICULUM.md) for all 10 units, and (b) small, commented scripts that mirror each unit's Editor work so you can tweak/inspect the results live:

| Unit | Script | What it mirrors |
|---|---|---|
| Shaders & Materials | `Assets/Scripts/MaterialSwitcher.cs` | Cycle URP/Lit materials on a still-life object (press **N**) |
| Lighting | `Assets/Scripts/LightRigController.cs` | Day↔dusk key-light cycle to study intensity/colour/shadows |
| Animation | `Assets/Scripts/AnimatorDemo.cs` | Drive Animator `Speed` float / `Jump` trigger from code |
| Cameras | `Assets/Scripts/CameraRig.cs` | Orbit/zoom shot framing (drag + scroll) |
| Audio | `Assets/Scripts/AudioAmbience.cs` | Crossfade two ambient layers (Audio Mixer idea) |

## Run it in Unity

1. Install **Unity 6.3 LTS** via [Unity Hub](https://unity.com/download); **Add → Add project from disk**, pick this folder, let it import.
2. Menu **Unity Learn → Build Still Life Scene** → press **Play**: drag to orbit the still life, scroll to zoom, watch the light cycle, press **N** to cycle placeholder materials — then assign your real materials/textures per the tutorials.

## Learn alongside

Follow the pathway units on Unity Learn (Introduction → Shaders & Materials → Lighting → Animation → VFX → Cameras → Post-processing → Audio → UI → Prototyping). The guided project you choose in Unit 1 is where all of it comes together — use the still-life scene here as your sandbox for each unit's experiments.
