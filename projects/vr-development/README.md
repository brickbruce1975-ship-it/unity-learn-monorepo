# VR Development — Code Companion

Code for the [VR Development pathway](https://learn.unity.com/pathway/vr-development) (Beginner · 6 weeks · +600 XP): VR Basics → Events & Interactions → Ergonomics & Optimization → Custom VR Development.

| Mission | Script |
|---|---|
| 2 · Audio and Haptics | `Assets/Scripts/HapticFeedbackOnSelect.cs` (XRI select/hover → controller buzz + click) |
| 3 · Comfort & Optimization | `Assets/Scripts/ComfortSettings.cs` (FOV + frame-rate guardrails) |
| 4 · Scanner | `Assets/Scripts/Scanner.cs` (raycast scan → green + beep) |
| 4 · Balloon Inflator | `Assets/Scripts/BalloonInflator.cs` (hold to inflate, release to deflate) |
| 4 · Escape Room | `Assets/Scripts/KeypadDoor.cs` (4-digit number pad, keycard unlock, sliding door) |

Full tick-off list: [docs/CURRICULUM.md](docs/CURRICULUM.md).

## Setup (important)

This repo targets **Unity 6.3 LTS** with the **XR Interaction Toolkit 3.x + OpenXR** (already listed in `Packages/manifest.json`).

1. **Add → Add project from disk** in Unity Hub, open this folder, let packages import.
2. Import the XRI samples: **Window → Package Manager → XR Interaction Toolkit → Samples → Import** (gives you the XR Origin rig + locomotion presets).
3. Menu **Unity Learn → Build Escape Room Test Scene** for the Mission 4 test props.
4. Add an **XR Origin (Camera Rig)** prefab to your scene, enable **OpenXR** in Project Settings ▸ XR Plug-in Management for your headset, and build to device per Mission 1's *VR Software Setup* tutorial. Locomotion (teleport + continuous move) and grab/socket interactors come from the imported samples — the pathway tutorials walk through wiring them up.

No headset handy? `Scanner` also responds to a mouse click (Fire1) and `KeypadDoor` to number keys, so the Mission 4 logic is testable in the Editor.

## Learn alongside

Follow the pathway on Unity Learn for setup, locomotion, sockets, near/far ray interactors, baked lighting and building/sharing — this repo supplies the custom-coded interactions from Mission 4 and comfort helpers from Mission 3.
