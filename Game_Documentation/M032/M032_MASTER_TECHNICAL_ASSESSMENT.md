# THE LAST WITNESS — Master technical assessment

**M03.2 · 26 December 2026 · Static review · [Decision record](M032_MILESTONE_COMPLETION_REPORT.md)**  
Source baseline `feature/chapter-01` at `85dbf5ff5a693e9615dc32dcd15ab4c4e0621d99` plus the nine protected working files.

## Decision

**Keep Office_Dev on Built-in and qualify the protected candidate before moving anything.** A complete static reference chain exists for the authored scene. Three things prevent a reproducible gameplay claim today. The playable changes live outside HEAD, a package resolves through one workstation, and the default build scene list is empty. The [change review](M032_PENDING_CHANGESET_REVIEW.md), [Git proposal](M032_GIT_WORKFLOW_PROPOSAL.md) and [qualification plan](M032_RUNTIME_QUALIFICATION_PLAN.md) specify how to establish the candidate.

### Evidence boundaries

- **Verified** means a Git observation, file comparison, parsed field or direct source observation on the stated snapshot. Code references below use the working copy, with line numbers starting at one.
- **Inference** means a predicted consequence that needs a test. **Runtime unverified** applies to all current gameplay, imports, package resolution, compilation, player builds and frame pacing.
- **Historical** labels prior results. **Proposed** labels future decisions and expected outcomes. None of the static passes below certifies a playable build.
- Paths are repository relative. In this assessment, C is `Unity_Project/Assets/_Project/Chapter01/`, S is `Unity_Project/ProjectSettings/`, and D is `Game_Documentation/`. Named C# files and the two JSON assets are under C.

## Static checks executed

| ID | Method and evidence | Observed result |
|---|---|---|
| S01 | Read-only Git status, tracked paths, refs, index digest and Gate 0.5 manifest comparison | PASS. Nine protected files, 162,151 bytes, all source and backup SHA-256 values and bytes agree. See [inventory](M032_PENDING_CHANGESET_REVIEW.md). |
| S02 | Recursive filesystem walk before reports, Git ignore enumeration | PASS. 784 directories including root and 5,518 files including 409 under .git. 304 tracked + 4 untracked + 4,801 ignored account for the rest. No filesystem links encountered. |
| S03 | Compare manifest to lock, inspect local package metadata, renderer and build settings | 36/36 direct entries agree. Local dependency and build selection remain portability risks. No resolver run. |
| S04 | Enumerate Assets including directories, pair metadata in both directions, check uniqueness and scan GUIDs and local file IDs | PASS within text scan. 63 assets + 8 subdirectories, 71 unique metadata GUIDs, no missing or orphaned pairs. All 134 files tracked. |
| S05 | Compare declarations with HEAD, inspect serialized entry and all ten C# files | Seven Office partials retain their declarations and namespace. No authored assembly boundaries found. Player-only compilation untested. |
| S06 | Parse both JSON documents, check IDs, requirements, groups, positive duration, speaker and text | Seven entries, 25 cues. IDs unique within each document, all nonempty entry prerequisites point to entries. No automated proof of progression. |
| S07 | Enumerate extensionless Resources keys, trace string construction, compare recovered FBX/PNG bytes with Blender exports | 44 distinct keys even case-folded. All 15 identified Recovery model keys and 14 surface keys exist. 26/26 export pairs byte-identical. |
| S08 | Compare six design files, step rows, Markdown links, QA scripts and current input code | 106 mapped steps, 12 local link occurrences resolve in the six files. Three exceptions D01–D03 in [review](M032_PENDING_CHANGESET_REVIEW.md). |
| S09 | Compare ledger Markdown and TSV in order, map each source GUID, check destination and parent overlap | PASS for static preflight only. 124 rows, 15 primary moves. [Execution conditions](M032_MIGRATION_EXECUTION_PLAN.md). |
| S10 | Read build history, test inventory and prior CSV frame intervals | Historical evidence only. No current runtime or performance pass. |

**Repository ownership.** S02 counted 32 files in Blender_Project, 106 in D, nine in IntegrationTests and none in References. Unity_Project contains Assets, two package files and 23 project settings files. Ignored content comprises Builds (477), Unity_Project/Library (4,289), Logs (31) and UserSettings (4). The two root policy files are .gitattributes and .gitignore. Generated caches and builds are outside the editable source inventory. D/ASSET_PIPELINE.md line 2 records Blender 4.5.17 LTS. No installed Blender version or third-party entitlement was independently tested. D/Technical/ASSET_LICENSES.md records local VA98 work and operating-system fonts. Future Asset Store intake is a policy concern, not evidence of installed production packages.

## Engine and dependency chain

**Verified S03.** S/ProjectVersion.txt pins 6000.3.30f1, revision 2fdaaa454674. S/GraphicsSettings.asset lines 40 and 60 show no custom pipeline and an empty global map. All six S/QualitySettings.asset overrides are zero, Standalone selects index 5. Neither Unity_Project/Packages JSON file contains URP. Surface.cs lines 13–37 use Standard or template materials. Resources/Surfaces/VA98Contact.shader includes UnityCG.cginc. Built-in is the preservation baseline. No conversion belongs in these batches.

The manifest contains 34 Unity modules, Multiplayer Center 1.0.1 and Unity MCP. The 41 lock entries include five transitive packages. The locked hierarchycore and subsystems modules accompany Newtonsoft JSON 3.2.2, Test Framework 1.6.0 and ext.nunit 2.0.5. MCP requests 3.0.2 and 1.1.31 for JSON and Test Framework respectively. Test Framework requests ext.nunit 2.0.3. These version differences are observations, not demonstrated resolver errors.

Both package files reference `file:C:/Users/ADMIN/.local/share/unity-mcp-10.3.0/MCPForUnity`. Its package.json exists here and reports 10.3.0. This out-of-repository dependency is absent from a Git-only clone. No game script directly imports an MCP API. That does not establish that removing the editor package would be safe. S03 did not contact registries or open Unity.

## Serialized and runtime dependencies

**Verified S04–S07.** S/VersionControlSettings.asset line 6 uses Visible Meta Files. S/EditorSettings.asset line 7 records serialization mode 2. The inspected scenes, prefab and materials are text. The scan matched 42 project GUID occurrences across ten distinct source-to-target pairs. Zero and Unity built-in identifiers were excluded. S/ProjectSettings.asset productGUID identifies the product and was excluded from asset links. Simple nonzero same-file `{fileID: n}` references matched declared YAML anchors in the inspected scenes, prefab and materials. This cannot prove imported subasset IDs, overrides, shader variants or runtime component binding.

| Consumer | Producer and verified contract | Failure exposure |
|---|---|---|
| Office_Dev.unity lines 133–168, 199 | Office Prototype binds Assembly-CSharp::TLW.Office, desk proxy, source and scriptBook. Save suffix tlw-office-v1.json. MainCamera tag, AudioListener and directional light are serialized. Exact GUIDs in [ledger analysis](M032_MIGRATION_EXECUTION_PLAN.md). | Office.Start reads both TextAssets and Camera.main immediately. The serialized proxy is distinct from the runtime Recovery/Desk. |
| _Project/IntegrationTests/Phase0_20261215 | TLW_Integration_Test.unity and PF_TLW_Connection_Test.prefab separately reference SM_TLW_Connection_Test.fbx and MAT_TLW_Test.mat. PreAudit_Untitled_Backup.unity contains camera and light. | Loading only the test scene cannot establish that the separate prefab is sound. There is one authored prefab and no authored gameplay prefab. |
| Rain.mat and Relief.mat | Serialized normal links to RainGlass_N and Wood_N. Bulb.mat, these templates and the test material use built-in shader references. | In-player emission, normal mapping and contact shading require visual checks. |
| Office.Start, Interior.Model, Surface.Box, Inspection.View | Office shell, Investigator and props are constructed in code. MeshFilter bounds provide box collisions. Preview centers and scales from the first Renderer. | A valid GUID cannot catch an empty model, wrong pivot, zero bounds, changed material slot, absent collider or blocked ray. |
| Office.json and Opening.json | Scene TextAsset references. JsonUtility reads CaseData and ScriptBook. Cue ordering is array order within groups. No authored ScriptableObject assets found. | A matching GUID cannot guarantee valid JSON shape. Missing groups or Letter and Photo entries can fail lookups. |

**Assembly.** Office.cs is the MonoBehaviour entry point. Its companions share private state. OfficeBenchmark.cs is guarded by DEVELOPMENT_BUILD and !UNITY_EDITOR. Walker requires CharacterController. OfficeTarget is attached by code. No .asmdef, .asmref, .rsp or separate project test assembly under Assets. Namespace TLW and the scene's Assembly-CSharp identifier agree statically. Compiling outside the editor remains essential to exercise the seventh partial.

## Gameplay and persistence

| Area | Verified implementation evidence | Runtime uncertainty |
|---|---|---|
| Input and targeting | S/ProjectSettings.asset line 682 has activeInputHandler 0. S/InputManager.asset lines 105 and 121 define Mouse X/Y. Office.Update, Walker.Tick and Inspection.InspectInput poll legacy APIs. Walker.Focus uses nearest solid hit, 2.5 m, ignores triggers and searches parents for OfficeTarget. | Physical focus, cursor lock and occlusion need device tests. No touch adapter or input action asset found. |
| UI and sequence | OpeningUI.cs lines 135–158 and 188–325 create OS fonts, generated textures, scaled IMGUI and state-specific actions. Office.cs lines 162–187 select and time groups. | Arial and Times New Roman availability, Vietnamese glyphs, readability and safe areas on mobile are unverified. This is an illustrated memory and caption sequence. |
| Audio | Ambience.cs lines 6–26 synthesizes mono 22,050 Hz clips, loops rain and repeats ringing in walk at step 6. Office.OnDestroy releases clips. All cue audio and English fields are empty. | No evidence of authored voice playback. Pausing cue time does not itself pause AudioSources. |
| Content | Office.json includes Door, Parcel, Letter, Tape, Phone, Photo and Desk. Opening.json has six memory, 13 tape and six call cues. Female overrides occur at memory0 and call19. | Entry.Available, Cue.eventId and the JSON requires fields do not drive the current linear gate. Office.order, Prompt, Accept and SaveStep do. Review text and live cues can diverge. |
| Profile | Office.cs lines 23, 35–46 and 102–160, CaseData.cs lines 6–24. One JSON slot at Application.persistentDataPath/slice-tlw-office-v1.json, temporary file then replace or move. PlayerPrefs keys TLW.look and TLW.fov. | Bounds-based pose fallback does not check all solid overlaps. Missing, unreadable and invalid saves can all return null. DefaultCompany and Unity_Project in S/ProjectSettings.asset lines 15–16 are part of the current identity. No mobile storage proof. |

## Build and QA evidence

S/EditorBuildSettings.asset lines 7–8 has an empty scene list and no config objects. No tracked build profile asset, CI build recipe or project build entry point was identified. The ignored platform and shared profiles also show empty scene lists. **Historical** D/MILESTONE_03_1_PERFORMANCE_REPORT.md line 43 records BuildPipeline.BuildPlayer with just `Assets/_Project/Chapter01/Office_Dev.unity`. This explains how an earlier build could exist. It does not qualify the pending code. D/MILESTONE_03_1_QA_REPORT.md lines 3–5 reports partial checks at 66bdc7f. There are no tracked Unity_Project differences from that revision to HEAD, but three current scripts differ from HEAD.

D/M031/PLAY_MODE_CHECKS.md contains state-changing manual snippets. IntegrationTests/Phase0_20261215/unity_setup.cs.txt imports, writes assets and saves a scene. Neither procedure was executed. Test Framework in the lock alone supplies no project test results.

OfficeBenchmark.cs lines 11–74 requires the development player flag `-tlwOfficeProfile`. It selects a unique save, rotates the camera, skips 120 warm-up iterations, measures 900 intervals with synchronous readback, writes fixed PNG and CSV names in the player directory and exits. Existing D/M031/Offscreen-final-1920x1080.csv contains 3/900 intervals above 16.67 ms, peak 20.526 ms. Ignored Builds/M031-Controls/Offscreen-1920x1080.csv contains 2/900, peak 21.014 ms. The latter has no verified candidate SHA. Render thread readings of −1 and constant GPU values do not support a GPU diagnosis. No displayed frame-rate or mobile conclusion follows.

## Decisions supported by the assessment

| ID and proposed action | Reason and evidence | Risk | Dependency | Expected result | Verification |
|---|---|---|---|---|---|
| A1 Record a portable MCP provisioning decision before repeat builds | S03 absolute path is local | Import fails on another agent or changes lock | Owner, approved package source and second environment | Explicit reproducible dependency inventory | R01 and R17, compare package versions and lock |
| A2 Qualify one explicit office scene with Built-in unchanged | S03 and historical build evidence | Empty or wrong scene in player, shader divergence | Approved candidate and build isolation | Repeatable launch into intended menu | R02–R04 and R15–R18 |
| A3 Characterize persistence and control boundaries before refactoring | S05–S08 show shared state and direct I/O | Lost evidence, control leakage or save rejection | Disposable profiles and both investigators | Observable baseline for each checkpoint | R05–R13 and R19 |
| A4 Retain fixture and art content until independent verification | S04 and S07 distinguish serialized and string dependencies | Silent resource or fixture regression | GUID inventory and controlled player captures | Same imports, geometry and presentation | R14, R18 and [batch gates](M032_MIGRATION_EXECUTION_PLAN.md) |
