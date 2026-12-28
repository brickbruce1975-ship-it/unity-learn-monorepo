# Mobile AR Development — Code Companion

Code for the [Mobile AR Development pathway](https://learn.unity.com/pathway/mobile-ar-development) (Foundational · 8 weeks · +600 XP): Get started with AR → basic face filter → interactive face filter → marker-based AR → plane detection → AR experience design.

| Unit | Script |
|---|---|
| Interactive face filter | `Assets/Scripts/FaceFilterSwitcher.cs` — the code version of the Visual Scripting glasses app: swap accessory sets, recolour, save/load selection with PlayerPrefs |
| Marker-based AR app | `Assets/Scripts/ImageTrackerHandler.cs` — show/hide content per tracked reference image |
| Plane detection AR app | `Assets/Scripts/PlanePlacer.cs` — tap-to-place on detected planes |

Full tick-off list: [docs/CURRICULUM.md](docs/CURRICULUM.md).

## Setup (device required for real AR)

This repo targets **Unity 6.3 LTS** with **AR Foundation 6.x** (ARKit + ARCore providers listed in `Packages/manifest.json`).

1. **Add → Add project from disk** in Unity Hub, open this folder, let packages import.
2. Menu **Unity Learn → Build AR Starter Scene** to create the AR Session/Origin skeleton.
3. Follow the pathway's *Configure your AR development environment* + *Deploy your project to iOS or Android* tutorials: install the ARCore/ARKit provider packages for your device, add the AR Camera from AR Foundation's prefabs, set your bundle ID / signing, and build to a real phone. Face-filter units use Unity's face-tracking assets from the tutorials (download links in the curriculum tracker).

The two AR Foundation scripts compile only when the package is present (`ARFOUNDATION_PRESENT`), so the project opens cleanly before you add device providers.

## Learn alongside

Work through the pathway on Unity Learn — Visual Scripting for the interactive filter, then these C# versions when you want the code equivalent. The experience-design unit at the end ties it together: comfort, clarity and real-world scale.
