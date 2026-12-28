# UCA Game Developer — Practice Quiz (companion to CERTIFICATION_PREP_GUIDE.md)

20 questions sampled across the five exam domains. Time yourself: **18 minutes** (the real exam allows ~54 s/question). Answers + explanations at the bottom — no peeking until you've attempted all 20.

---

**Q1. (Domain 5 — Programming)** In which lifecycle method should physics forces (`Rigidbody.AddForce`) be applied?
A. `Update()`  B. `FixedUpdate()`  C. `LateUpdate()`  D. `Awake()`

**Q2. (Domain 3 — Physics)** A pickup should detect the ball passing through it *without* physically blocking it. The collider should be:
A. A trigger collider  B. A non-trigger collider with high friction  C. A Rigidbody with `isKinematic` off  D. Removed entirely

**Q3. (Domain 5 — Programming)** A field declared `private int score;` does not appear in the Inspector by default. The correct attribute to expose it while keeping it private is:
A. `[Tooltip]`  B. `[Header]`  C. `[SerializeField]`  D. `[RequireComponent]`

**Q4. (Domain 3 — Navigation)** An enemy using a NavMeshAgent walks through a wall that was added *after* baking. The correct dynamic solution is:
A. Re-bake every frame  B. Add a NavMeshObstacle component that carves the mesh  C. Increase Max Slope  D. Raise the agent's step height

**Q5. (Domain 2 — Prefabs)** You need 50 enemy variants sharing a base enemy prefab, each with different stats, and base changes should propagate. Best choice:
A. Nested prefabs  B. Prefab variants  C. Duplicate the prefab 50 times  D. ScriptableObjects only

**Q6. (Domain 3 — Audio)** Which component "hears" 3D audio in a scene (typically on the camera)?
A. AudioSource  B. AudioMixer  C. AudioListener  D. AudioReverbZone

**Q7. (Domain 4 — Lighting)** Static objects look washed out after enabling Baked GI because their lightmap UVs overlap. What fixes this?
A. Lower light intensity  B. Generate a proper second UV channel (Lightmap UVs)  C. Switch to realtime shadows  D. Add more light probes

**Q8. (Domain 3 — Animation)** An Animator transition that can fire from *any* state, subject to its conditions, starts from:
A. Default State  B. Entry State  C. Any State  D. Exit State

**Q9. (Domain 2 — Input System)** With the new Input System, checking if a button was pressed *this frame* inside `Update()` uses:
A. `Input.GetKeyDown()`  B. `action.WasPressedThisFrame()`  C. `action.triggered` in FixedUpdate only  D. `Input.touches`

**Q10. (Domain 3 — UI)** A score label must stay pinned to the top-right corner at any resolution. The key Rect Transform setting is:
A. Pivot at (0.5, 0.5)  B. Anchors at (1, 1) with appropriate offsets  C. Scale with parent  D. Rotation Z = 0

**Q11. (Domain 1 — Industry)** Which document protects unreleased game details shared with a publisher/partner?
A. GDD  B. NDA  C. EULA  D. README

**Q12. (Domain 1 — Design)** A greybox is:
A. A final-textured level  B. A blockout level built from simple shapes to test layout/gameplay  C. A colour-palette document  D. A lighting-only scene

**Q13. (Domain 2 — Editor)** Where do you manage installed Unity Editors, licences and project lists?
A. Project Settings  B. Unity Hub  C. Package Manager  D. Build Profiles

**Q14. (Domain 4 — VFX)** An emitter that produces a one-off burst when a collectible is picked up is best configured as:
A. Looping, lifetime infinite  B. Play on awake, looping off (burst emission)  C. A Trail module  D. A sub-emitter-only system

**Q15. (Domain 2 — Materials)** In URP/Lit, making glass requires changing Surface Options to Transparent and controlling overall opacity via:
A. Metallic slider  B. Smoothness  C. Base Map alpha / Surface Inputs  D. Emission color

**Q16. (Domain 5 — Programming)** `Time.deltaTime` exists primarily to:
A. Pause the game  B. Make movement frame-rate independent  C. Count frames  D. Sync audio

**Q17. (Domain 3 — Physics)** Two objects should collide with each other but *not* with a third category. The mechanism is:
A. Tags  B. The Collision Layer Matrix  C. Prefab variants  D. Static flags

**Q18. (Domain 2 — Services)** Which Unity Gaming Service is designed for delivering live game updates/config without a new build?
A. Unity Ads  B. Build Automation  C. LiveOps (Cloud Content Delivery / remote config)  D. Multiplayer networking

**Q19. (Domain 5 — Debugging)** A yellow message in the Console that doesn't stop execution is a:
A. Error  B. Warning  C. Exception  D. Log

**Q20. (Domain 3 — UI)** Text that stays crisp at any size/resolution in modern Unity UI projects is created with:
A. Legacy Text  B. TextMesh Pro  C. Sprite text  D. Gizmos

---

## Answer key

1. **B** — Physics runs on a fixed timestep; forces belong in `FixedUpdate`. (Domain 5)
2. **A** — `isTrigger = true` fires trigger callbacks with no physical response. See `Pickup.cs`. (Domain 3)
3. **C** — `[SerializeField]` exposes private fields in the Inspector while preserving encapsulation. `[Tooltip]`/`[Header]` are display-only; `[RequireComponent]` adds components. (Domain 5)
4. **B** — NavMeshObstacles carve dynamic holes; agents then path around. (Domain 3)
5. **B** — Prefab variants inherit base-prefab changes and override per-variant properties. (Domain 2)
6. **C** — AudioListener hears; AudioSource plays; Mixer routes/groups; ReverbZone adds environment reverb. (Domain 3)
7. **B** — Baked GI needs non-overlapping Lightmap UVs (UV2); overlapping UVs smear baked light. (Domain 4)
8. **C** — Any State transitions can interrupt any state (conditions permitting). Default State is just the start state. (Domain 3)
9. **B** — New Input System: `InputAction.WasPressedThisFrame()` / `IsPressed()`. (Domain 2)
10. **B** — Anchors pin the element to a parent corner/edge regardless of resolution. (Domain 3)
11. **B** — Non-Disclosure Agreement protects confidential information/IP shared under agreement. (Domain 1)
12. **B** — Greyboxing = blockout with primitives to validate layout before art. (Domain 1)
13. **B** — Unity Hub manages installs, licences, modules and projects. (Domain 2)
14. **B** — One-shot burst: looping off, emission burst module, triggered on pickup. (Domain 4)
15. **C** — Transparency comes from Surface Options + Base Map alpha (Surface Inputs). (Domain 2)
16. **B** — Multiplying by `Time.deltaTime` makes per-frame movement consistent across frame rates. (Domain 5)
17. **B** — The Collision Layer Matrix defines which layers interact physically; tags are for identification. (Domain 3)
18. **C** — LiveOps/remote delivery updates content/config without a store rebuild. (Domain 2)
19. **B** — Warnings (yellow) don't halt execution; errors (red) indicate failures. (Domain 5)
20. **B** — TextMesh Pro is the modern, resolution-independent text solution. (Domain 3)

**Scoring:** 14+/20 (70%) = exam-ready trajectory. For any domain where you missed 2+, re-study that row of the domain table in `CERTIFICATION_PREP_GUIDE.md` and redo the matching repo exercise before a full timed mock.
