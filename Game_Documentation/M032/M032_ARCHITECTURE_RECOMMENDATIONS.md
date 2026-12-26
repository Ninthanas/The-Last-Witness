# THE LAST WITNESS — Architecture recommendations

**M03.2 · 26 December 2026 · Static review · [Decision record](M032_MILESTONE_COMPLETION_REPORT.md)**  
Source baseline `feature/chapter-01` at `85dbf5ff5a693e9615dc32dcd15ab4c4e0621d99` plus the nine protected working files.

## Preserve the scene boundary

Keep `Unity_Project/Assets/_Project/Chapter01/Office_Dev.unity` as the development entry point. Keep the TLW.Office component and its seven declarations in the existing runtime assembly. The architecture below defines responsibility boundaries for future work. Only the [migration plan](M032_MIGRATION_EXECUTION_PLAN.md) describes candidate path changes. No new Unity folders or assemblies are needed for this assessment.

### Current dependencies and future ownership

All source paths in this table currently start under Unity_Project/Assets/_Project/Chapter01. The exact proposed locations and GUIDs are in the ledger analysis. Owners are proposed custodians. One integration writer holds the entire Office type until true boundaries exist.

| Current file | Current responsibility and dependency evidence | Proposed owner and future boundary |
|---|---|---|
| Office.cs | Start, Set, Update, SaveStep, Resume and Advance bind scene data, player, progress, settings, save validation and cues | Lead with Gameplay. Thin scene composition and CaseManagement coordinator once the tests characterize each transition |
| Inspection.cs | Prompt, Act, ResumeItem, Accept and View connect door state, targets, preview camera, models and evidence progression | Gameplay. Interaction owns activation queries. Evidence owns acceptance rules. UI and Camera present results |
| Walker.cs | Control, Tick, DriveKeys, Drive, Look and Focus mix devices, motor, view and raycast | Gameplay. Player keeps movement. Input supplies physical and logical actions. Camera and Interaction receive explicit pose and focus data |
| OfficeTarget.cs | Bind provides the hit hierarchy ID used by Focus | Gameplay. Retain as the Interaction marker until another target kind demonstrates a need |
| CaseData.cs | PlayerProfile holds identity, pose, progress and file I/O. Entry selects variant text and exposes Available. CaseData holds content | Gameplay with Lead. Distinguish content records, Evidence state, Characters identity and SaveLoad storage |
| OpeningUI.cs | OnGUI, DrawInterface, DrawJournal and DrawControls call Office commands and create illustrations | UI with Character. Views render read-only data and submit one action per input |
| Interior.cs | Interior, Model and LightAt instantiate resources, lighting, colliders and targets | Environment. Provide room references and target registrations to the scene entry |
| Surface.cs | Finish, Slot, Box and Contact manage shader templates, material caching, collision and targets | Environment. Keep visual construction and cleanup paired, coordinate target registration with Gameplay |
| Ambience.cs | Soundscape, Wave and LateUpdate synthesize clips and read phase and timer fields | Gameplay initially. Audio owns playback lifecycle when separated |
| OfficeBenchmark.cs | Conditional Benchmark reads private Office state and produces development metrics | QA with Lead. Keep player-only guard, assembly and explicit local flag through any path changes |

## Proposed direction of dependencies

Arrows show use of a contract. The scene entry supplies dependencies and forwards results. There is no requirement to create interfaces for every arrow or to adopt a global event bus.

```text
Desktop input   Touch input (planned)
        \         /
         Input actions + held state
                    |
        Scene entry / active mode
          |         |                |
       Player     Camera       Interaction <- Environment target registrations
                                      |
                              CaseManagement
                              /     |       \
                    Investigation  Dialogue  SaveLoad (snapshot contract)
                          |         |
                       Evidence  Characters <- NPC (planned)
                             
UI reads state and submits commands through the active mode.
Cinematics consumes cue timing and requests Camera and Audio presentation.
Core holds only proven shared value types, with no dependency on a chapter.
```

### Phased decisions

| ID and proposal | Reason and evidence | Risk | Dependencies and trigger | Expected outcome | Verification |
|---|---|---|---|---|---|
| AR1 Defer partial extraction, asmdefs and namespace changes | S05 and [coupled control review](M032_PENDING_CHANGESET_REVIEW.md) show shared private members and a serialized component | Split types or unresolved script | R01–R19 and R21 baseline, then one proven independent responsibility | Same scene entry and observable behavior after each future step | Compare serialized IDs, editor and player builds, both routes |
| AR2 Separate input first when a second input source is scheduled | Office.Update, Walker.Tick and InspectInput poll devices. Opposite keys erase information in a vector. | Sticky movement, double consumption, gesture leakage | Characterize R06–R09, then introduce a frame containing held directions, movement, look and edge actions. One active mode routes them | PC and touch can express the same gameplay intent while retaining release state | Replay neutral, opposing and modal transitions. Physical keyboard and R20 touch checks remain separate |
| AR3 Establish persistence fixtures before adding travel | S06 and Office.ReadSave depend on display name, scene and ordered lists | New content invalidates old profiles | Owner decides P1, preserve v1 reader and immutable test copies. Introduce versioned IDs and explicit snapshot mapping only with a schema change | Campaign facts, local room state and transient UI are separable. New chapter entry does not depend on array offsets | R12–R13, R19 and future round-trip travel with prior choices and evidence retained |
| AR4 Give progression a single writer | Office.order, Evidence and Accept can diverge from JSON requires. D01 exposes source ambiguity. | Duplicate rewards and soft locks | Narrative sign-off on required facts. Keep JSON as current content source. Add typed checks before first new case | Investigation evaluates known facts. CaseManagement alone accepts a transition. Journal and replay cannot award a fact | Validate IDs, dependencies and alternate routes, confirm review and replay idempotence in R09–R12 |
| AR5 Separate presentation on demand | S07, IMGUI and procedural audio show data, rendering and playback bundled in Office | Leaks, duplicate subscriptions or renamed assets | First actual reusable view, rig, clip or second cue consumer. Keep local calls by default and explicit unsubscribe on disposal | UI, Cinematics and Audio consume a selected variant and report completion without owning progress | R04, R05, R10, R11, R18, repeat menu cycles and both investigators |
| AR6 Defer technology and content changes | S03 Built-in, S07 resource keys and runtime material slots are interdependent | Invalid shaders, misplaced content or excessive device memory | Separate approved experiment with platform budgets, asset rights and reference captures | Stable Built-in baseline for M03.2 and measurable future rendering decisions | Compare representative visible players using R18 and future R20, no URP package or setting change here |
| AR7 Consolidate future guidance in Game_Documentation | PROJECT_STATUS.md line 34 predates Git. VERSION_CONTROL_GUIDE.md lines 4, 16 and 20 describe no remote and task/* direct-to-main. Current refs and remote name differ. | Agents act on historical instructions or lose evidence | Lead adopts the navigation policy below, QA owns dated results | One discoverable current decision record with historical sources intact | Follow each relative report link, check revisions, owners and status labels at review |

### Folder policy and collaboration under AR1–AR7

Use Scripts/<feature> for executable behavior. The module names in the diagram and table cover Core, Player, Input, Camera, Interaction, Investigation, Evidence, Dialogue, Characters, NPC, Environment, CaseManagement/Chapter01, UI, Audio, Cinematics and SaveLoad. No NPC simulation or reusable deduction-board runtime was identified. Introduce those modules only with their first real behavior. Avoid collisions with UnityEngine.Input, UnityEngine.Camera and System.Environment. Keep existing type names, serialized fields and keys through moves.

Data/Chapter01 can hold the existing JSON pair. Scenes/Chapter01 and Art/Environment/Chapter01 remain conditional. Put authored files in Art/Characters, Environment, Props, Materials, Textures, Audio, Animations or VFX only when they exist and load contracts permit it. Separate authored clips from Scripts/Audio. Use Prefabs/Characters, Environment, Interactables or UI for actual reusable assets. Reserve Settings for shared configuration with a real consumer. A reusable ScriptableObject can own designer-tuned settings once duplication warrants it. Session state belongs in a profile. No chapter shells, cloned Office components or duplicate JSON authorities.

For each future change, name the writer, base SHA, files and metadata, owning reviewer, expected evidence and release of ownership. Lead reserves shared contracts, settings and the scene. Gameplay owns coupled controls. Character coordinates variants with UI and SaveLoad. Environment owns source/export pairs and colliders. UI owns display logic. QA independently verifies the integrated revision. Serialize changes to all partials, shared JSON, binaries and scenes. Keep each claim traceable to its owner and release the file reservation after review.

**Documentation policy.** M032 remains the dated assessment. Use its [completion record](M032_MILESTONE_COMPLETION_REPORT.md) as the index. Keep Narrative as design authority, Technical/ASSET_LICENSES.md as the rights register, and existing milestone files as historical evidence. Under Game_Documentation, add Architecture for accepted boundaries, Technical for build and Git procedures, Art for production intake, Gameplay for confirmed behavior, Progress for dated scope, Testing for runnable cases and results, Decisions for signed choices. Populate only on adoption. Do not import the external draft tree wholesale.

Use two independent labels. Implementation is planned, not implemented, partially implemented or implemented for a named scope. Verification is runtime-unverified until a dated test supplies the candidate, platform, result and evidence. Mark tested features with the actual verdict. Preserve failed and blocked results. For example the office targeting path exists in code, its current device behavior remains runtime-unverified, and travel at 02.17 is planned with no implementation identified.
