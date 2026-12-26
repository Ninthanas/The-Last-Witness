# THE LAST WITNESS — Migration execution plan

**M03.2 · 26 December 2026 · Static review · [Decision record](M032_MILESTONE_COMPLETION_REPORT.md)**  
Source baseline `feature/chapter-01` at `85dbf5ff5a693e9615dc32dcd15ab4c4e0621d99` plus the nine protected working files.

## Hold point

**No moves performed.** Batch 1 is the current state. Batches 2 and 3 are candidates for later approval, in that order, only after baseline qualification. Keep batches 4 and 5 on hold. Nothing in this plan authorizes a compensating change, scene save, importer rewrite or folder removal.

**Source of truth.** `C:/Users/ADMIN/Documents/TLW-M03.2-Audit/Migration_Ledger.md` was compared in order to `MIGRATION.tsv` in the same directory. TSV SHA-256 `45779a06e38135873791f6c7fa1f0124ad43bf4bc558e8bef852945d9ba45d7d`. All 124 rows agree. This is a path plan, not permission to write the original ledger. Its CaseData source is inside Chapter01, resolving the shorthand in the request.

### Static preflight S09

Every source exists. Each primary or descendant asset or folder has its original sidecar row and GUID, with a target ending in the corresponding .meta. No colliding existing or duplicate target was found, including case-folded comparisons. All destinations are inside the owned _Project tree. Parent and child Resource destinations preserve the exact suffix. The table below collapses the ledger to actionable roots.

| Batch | Asset or folder rows | Metadata rows | Distinct Unity moves | New parent directories if approved |
|---|---:|---:|---:|---:|
| 1 Baseline | 0 | 0 | 0 | 0 |
| 2 Scripts | 10 | 10 | 10 | 5 |
| 3 Data | 2 | 2 | 2 | 2 |
| 4 Scene, conditional | 1 | 1 | 1 | 2 |
| 5 Art, conditional | 49 | 49 | 2 | 3 |
| Total if all approved | 62 | 62 | 15 | 12 |

**Interpretation.** Execute each authorized root once through Unity's asset move operation. Its .meta is a verification obligation, never a second move command. The Resources root covers three child folders and 44 child files. Those 47 descendants and their metadata are checks after the parent operation. Together with the root and desk proxy this accounts for 49 pairs. Never move or copy the descendants again. Nine other GUID identities outside the ledger remain in place, comprising the four retained folder identities and five Phase 0 assets. If all content eventually leaves Chapter01, retain its original folder metadata and seek a separate owner decision on the empty directory. Git cannot carry an empty directory by itself.

## Exact proposed roots

Repository-relative. For every row the exact sidecar paths equal the displayed source and destination with `.meta` appended. Unity tool inputs start at `Assets/` inside the existing Unity_Project. No changes to namespace, class names, save tokens, resource keys or scene filename accompany these paths.

| Batch | Current | Proposed | Original GUID |
|---|---|---|---|
| 2 | `Unity_Project/Assets/_Project/Chapter01/Ambience.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/Ambience.cs` | `c1ef48a80a402984a9845851a2d0e62c` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/CaseData.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/CaseData.cs` | `5adaad32e37b72946810e02706f6bd78` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/Inspection.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/Inspection.cs` | `fac4306f46b00de498ede14011b0be52` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/Interior.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/Interior.cs` | `b29d784d1e9648a46bcf2217a6b8749d` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/Office.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/Office.cs` | `9d9ad37abc12f1e48a218546ca5eb4bb` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/OfficeBenchmark.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/OfficeBenchmark.cs` | `aabea6c8b5475c04fb408bfef70c4584` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/OfficeTarget.cs` | `Unity_Project/Assets/_Project/Scripts/Interaction/OfficeTarget.cs` | `602330facd9826d439d0e0ce8e03157c` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/OpeningUI.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/OpeningUI.cs` | `adcd038cc73ce0f4b84a9a4499a4cd26` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/Surface.cs` | `Unity_Project/Assets/_Project/Scripts/CaseManagement/Chapter01/Surface.cs` | `ee1d01a59edac114d8b1b08564dd21f7` |
| 2 | `Unity_Project/Assets/_Project/Chapter01/Walker.cs` | `Unity_Project/Assets/_Project/Scripts/Player/Walker.cs` | `4e1d9a927cbfd83489df80d317a8a005` |
| 3 | `Unity_Project/Assets/_Project/Chapter01/Office.json` | `Unity_Project/Assets/_Project/Data/Chapter01/Office.json` | `a897467207b9ebc4fad3d728b3efc1e2` |
| 3 | `Unity_Project/Assets/_Project/Chapter01/Opening.json` | `Unity_Project/Assets/_Project/Data/Chapter01/Opening.json` | `906190c8b9f0ccb42bfb74286e3c99d6` |
| 4 | `Unity_Project/Assets/_Project/Chapter01/Office_Dev.unity` | `Unity_Project/Assets/_Project/Scenes/Chapter01/Office_Dev.unity` | `fb3ae27b93269c5439af8db895e49248` |
| 5 | `Unity_Project/Assets/_Project/Chapter01/Resources` | `Unity_Project/Assets/_Project/Art/Environment/Chapter01/Resources` | `d0ef7069ebb22684fb5d36295bbc2d78` |
| 5 | `Unity_Project/Assets/_Project/Chapter01/SM_Desk_Proxy.fbx` | `Unity_Project/Assets/_Project/Art/Environment/Chapter01/SM_Desk_Proxy.fbx` | `d6bb3a5142328b34f97a817d2a644cee` |

## Preconditions and decision gates

Runtime IDs refer to the [qualification plan](M032_RUNTIME_QUALIFICATION_PLAN.md). All gates require a named writer, a clean reviewed baseline, the verified backup, a separate owner authorization for that batch and a stop on any unexplained difference.

| Batch and decision | Reason and evidence | Risk | Dependencies | Expected result | Verification method |
|---|---|---|---|---|---|
| 1 Remain here | HEAD omits the nine changes. S03 finds a workstation-local dependency and no tracked scene selection. | A migration can conceal an existing defect. | [G1–G3](M032_GIT_WORKFLOW_PROPOSAL.md), owner-approved candidate, isolated editor and Windows environment | Identifiable C0 baseline with agreed behavior and captures | R01–R19 and R21. Record issues and obtain owner disposition before any move. |
| 2 One path-only batch | Office and Inspection depend on new members in each other. Walker controls the same recovery path. Seven Office files form one type. | Assembly break, script component detachment or incomplete controller change | Preserve all ten scripts as one review, no asmdef or Editor folder. Accept historical path impact below. | Same content, Assembly-CSharp::TLW.Office, serialized fields and development benchmark guard | Compare ten source and sidecar pairs. Compile editor and development player. Check Office scene link, R06–R13 control and save oracle, R16 benchmark and full regression. |
| 3 Two JSON TextAssets together | Office_Dev.unity lines 153, 168 bind by GUID. Office.Start lines 51–52 consumes text directly. These are outside Resources. | A valid path with a new GUID or changed JSON can break startup | Accepted batch 2, no JSON edits, both importer identities retained | Same seven entries, 25 ordered cues and variant fallback | Compare byte digests, fileID 4900000 and both GUIDs. Parse JSON and run R03, R05 and R09–R13 before full regression. |
| 4 Defer scene move | Prior build and test instructions contain literal paths. S03 finds no tracked build recipe. | A scene can load manually while build tooling silently targets the old path | Owner inventory of local and external launchers, profiles, CI and QA. Reproducible build acceptance and approved consumer plan | Only path changes. Name Office_Dev, scene GUID, office fields and v1 scene key remain stable | Validate project-relative scene input at old and proposed paths on separate candidates, run R03, R12, R15, R17 and R21. Hold if any external consumer remains uncertain. |
| 5 Defer Resources and proxy | S07 covers observed static keys. Runtime, imports, material slots and external exporters remain unqualified. | Broken runtime loads, wrong pivot or mesh bounds, shader stripping, duplicated keys or lost subassets | Owner justification, verified string-key inventory, exporter paths and built-player parity tests | One intact Resources subtree plus the unchanged serialized proxy identity | Compare all 49 pairs, 44 keys and all original subasset IDs. R08–R11, R14–R18, R21 and full regression. Leave in place if benefit is small. |

**New parents under Unity_Project/Assets/_Project, only for the approved batch.** Batch 2 needs Scripts, Scripts/CaseManagement, Scripts/CaseManagement/Chapter01, Scripts/Interaction and Scripts/Player. Batch 3 needs Data and Data/Chapter01. Batch 4 needs Scenes and Scenes/Chapter01. Batch 5 needs Art, Art/Environment and Art/Environment/Chapter01. Capture fresh, unique folder GUIDs separately. New metadata never substitutes for any of the 71 originals.

## Dependency register

**Serialized consumer.** Office_Dev.unity binds Office.cs at local fileID 11500000 and the desk proxy at 919132149155446097. Retaining the desk field matters even though Interior currently instantiates Recovery/Desk. Match GUID and imported subasset identity. Preserve the two data references and original scene bytes.

**Code and content paths.** A Markdown target scan found a relative link to OfficeBenchmark.cs in Game_Documentation/MILESTONE_03_1_PERFORMANCE_REPORT.md line 43. It will stop resolving from a future moved tree. Treat that document as dated evidence at 85dbf5f. Preserve it verbatim. Require owner acceptance of an archived link or an approved new path crosswalk before batch 2. Do not add a duplicate .cs to keep a historical hyperlink alive.

**Scene and export consumers.** The same line 43 cites the single-scene build. Game_Documentation/M031/PLAY_MODE_CHECKS.md line 3, CHAPTER_01_QA_REPORT.md line 2, MILESTONE_03_1_TECHNICAL_AUDIT.md line 5 and the pending traceability matrix also mention the current scene. The ignored Library/LastSceneManagerSetup.txt currently names it. Do not edit generated state. Game_Documentation/ASSET_PIPELINE.md line 31 names the current Recovery path. External consumers are unknown. IntegrationTests/Phase0_20261215/unity_setup.cs.txt writes to its own fixture path and must stay dormant.

**Runtime lookup inventory.** All names below omit extensions. S07 found no case-folded duplicates within Assets. Keep all 44 keys, including the older kit.

- Interior.cs Model loads `Recovery/` plus ID. Observed room calls use Books, Chair, Desk, Door, Files, Lamp, Parcel, Phone, Photo, Radio, Tape and Writer. Inspection.cs adds Cassette, LetterOpen and Victim. Desk maps to Notebook in preview. Calendar and Notebook previews are generated. Letter maps to LetterOpen. Review of the Letter entry shows Victim, and Tape review shows Cassette. Recovery/Letter exists even though no direct current route was identified. Public dynamic calls are not exhaustively proven by this scan.
- Surface.cs uses `Surfaces/` plus Bulb, Rain, Relief, VA98Contact and Cloth, Floor, Paint, RainGlass, Wood with each corresponding _N. Material names and VA_ slot parsing, first MeshFilter bounds, first Renderer bounds and the door pivot form additional model contracts.
- `OfficeKit/` retains Books, Cassette, Chair, Door, Files, Lamp, Letter, Parcel, Phone, Photo, Radio, Tape, Victim and Writer. No direct current OfficeKit load found. No deletion or conversion is implied. Keep Blender_Project/Recovery/Exports and Surfaces unchanged and compare their current 16 FBX and ten PNG matches again.

## Future execution checklist under the batch gates

1. Capture the accepted SHA, clean status, editor version, exact path/GUID map, raw asset and sidecar hashes, scene local IDs, case-sensitive resource list and reference captures. Recompute the ledger comparison immediately before the batch. Limit editing to one writer.
2. In a separately authorized isolated Unity workspace, create only the needed parents and record their metadata. Validate each source and destination using Unity's Project window or AssetDatabase validation. Require empty errors, no collisions and the exact original GUID. Use a Unity-aware move once per root. Avoid scene saves and separate operating-system sidecar moves. Wait for import and reload before judging results.
3. Compare the pre/post tree by identity. Expect only same-byte relocations with their .meta files plus approved new parent metadata. Recheck unchanged references across the entire Assets tree, including fixtures and all 71 original IDs. Compare package files, settings and all unrelated contents. Record every deviation even when visually harmless.
4. Run the required tests on the exact candidate. Attach paths, QA evidence and before/after comparison to the batch review. Stop before the next batch for explicit acceptance. If a check fails, preserve both states and report the smallest correction. Follow [reviewed recovery](M032_GIT_WORKFLOW_PROPOSAL.md). No automatic reversal, restoration, deletion or source rewrite.
