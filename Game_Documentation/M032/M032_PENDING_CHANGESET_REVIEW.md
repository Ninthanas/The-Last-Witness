# THE LAST WITNESS — Pending change set review

**M03.2 · 26 December 2026 · Static review · [Decision record](M032_MILESTONE_COMPLETION_REPORT.md)**  
Source baseline `feature/chapter-01` at `85dbf5ff5a693e9615dc32dcd15ab4c4e0621d99` plus the nine protected working files.

## Review verdict

Treat all nine files as a coordinated candidate. **Preservation verified. Gameplay acceptance pending.** This review neither authorizes staging nor changes the design. F03–F05 share one control contract. F01, F02 and F06–F09 form one design specification. A clean checkout at HEAD contains earlier tracked versions of F01–F05 and none of F06–F09.

### Protected input inventory

Compared raw bytes with the owner-approved Gate 0 fingerprints, the Gate 0.5 copies under Files/ and the manifest and both hash tables under Verification/. The backup root is `C:/Users/ADMIN/Documents/THE_LAST_WITNESS_Backups/M03.2-Gate0-20261226-022812-702/`. Manifest SHA-256 is `8c0acf437fbb2fcda1f3d266f916331dd72269b3a9f30ab7320d71d31d62f8a5`. All nine pairs are identical, 162,151 bytes total. The five tracked diffs total +387 / −92. Untracked line counts are whole-file counts outside Git diff statistics.

| ID | Initial state | Repository path | Bytes | Lines changed | Raw SHA-256 |
|---|---|---|---:|---|---|
| F01 | Modified | `Game_Documentation/Narrative/Chapter_01/CHAPTER_01_GAMEPLAY_WALKTHROUGH.md` | 43033 | +246 / −62 | `80e63ef6afcdd3bd25f48f0a6ca263e92e5275c40df28d0315186a0822f8e343` |
| F02 | Modified | `Game_Documentation/Narrative/Chapter_01/CHAPTER_01_PUZZLES.md` | 11867 | +102 / −13 | `3c39eac3ada7d0263976e094a439e9c6bfd4b7b306ddf952e900d2f1f8caf32a` |
| F03 | Modified | `Unity_Project/Assets/_Project/Chapter01/Inspection.cs` | 9191 | +8 / −5 | `03272ac99f4707821fa15ef8fb055eed5e241b426cb6cf6f004b968f26b5abfc` |
| F04 | Modified | `Unity_Project/Assets/_Project/Chapter01/Office.cs` | 9110 | +11 / −4 | `fbba3fe8c42221cac28bea8dd7a92adb210a377d5a87078c8bda05cccbdbee22` |
| F05 | Modified | `Unity_Project/Assets/_Project/Chapter01/Walker.cs` | 3389 | +20 / −8 | `7997db2794d7b84e09ba239adf82be38d7827960e644f0ef93678d3d7a871f33` |
| F06 | Untracked | `Game_Documentation/Narrative/Chapter_01/CHAPTER_01_GAMEPLAY_TRACEABILITY_MATRIX.md` | 29084 | 207 new | `a6cdc393bc628993bf732a1da3f240e9d99ad1792e58261f95d7fde38da1611c` |
| F07 | Untracked | `Game_Documentation/Narrative/Chapter_01/CHAPTER_01_INTERACTION_DESIGN.md` | 39546 | 154 new | `ac054b07ee1a75d7eee60846cd99fe964a5399d5db080006b120f05c16e1021d` |
| F08 | Untracked | `Game_Documentation/Narrative/Chapter_01/CHAPTER_01_LEVEL_DESIGN.md` | 9833 | 82 new | `88248005644dc93594350bc86060b8dd2604e0fb4e1cbaf987b146597398cb80` |
| F09 | Untracked | `Game_Documentation/Narrative/Chapter_01/CHAPTER_01_PLAYER_CONTROL_SPECIFICATION.md` | 7098 | 44 new | `0b1f9c23c1d3279a9a10c297a4386856cb08614fb4d8351eba95f0908b6cd247` |

F01 and F02 use CRLF. Each C# working file has one CRLF among LF endings. The four untracked documents use LF. The Git index holds LF for the five tracked files and .gitattributes specifies LF for Markdown and C#. The byte-preserving backup remains necessary even after a future commit. [Checkpoint controls](M032_GIT_WORKFLOW_PROPOSAL.md) distinguish committed text from protected raw bytes.

## Control contract under review

**Verified by source comparison with HEAD.** Paths in this section refer to Unity_Project/Assets/_Project/Chapter01. The following flow describes code paths, with no new runtime result.

```text
Office.Set -> Walker.Control and cursor state
Office.Update (walk)
  focus lost, cursor unlocked, Tab or Esc -> journal and return
  I -> ResumeItem -> View(order[step]) when step is 3 or 4, return if handled
  Walker.Tick -> DriveKeys -> Look and/or Drive -> CharacterController.Move
  Walker.Focus -> closest solid -> OfficeTarget -> Prompt -> E -> Act
Interior.Model -> parcel collider -> Office.Resume/Update -> Inspection.Prompt
```

| Files and lines | Changed behavior and dependency | Specific failure to test |
|---|---|---|
| F04 50–63, 149–160, 178–181 and F03 25–49 | Interior creates the parcel before Office caches its collider. Resume shows the parcel at step 2. Its collider is gated on the door reaching the open rotation. The same gate is read by Prompt. Restoring step 2 snaps the door open. | Door collider disables as opening starts. Parcel gating is distinct from blocking the player. Try crossing during the swing, opening the journal mid-swing, returning, and reloading. Door rotation runs before the walk input checks that frame. |
| F04 31–33, 188–198 and F03 38–69, 87–108 | Office calls the new ResumeItem. Inspection reads the new parcelHit. Changing either side alone leaves an unresolved member against HEAD. E resolves the current world target. I resumes Letter or Cassette without repurposing E. | At steps 3 and 4 aim at a phone, empty space and another prop. Test I and E separately and simultaneously. Reject wrong evidence, accidental advancement or losing the pending item. |
| F04 82–95 and F05 25–30, 40–89 | Leaving or entering control arms waitingForRelease. Tick reads each key before cancellation. While waiting, any held direction suppresses movement. Drive clears the latch on a neutral sample. Look checks unlockFrame. | W+S sum to zero. Releasing one must not start motion. Try A+D, focus loss, Tab, Esc and cursor unlock. Measure the first two frames relative to Control and the first Tick, which may differ. |
| F03 51–57, F04 166–176 | Call review now uses a null-safe female fallback like live Caption. Journal Tape maps to Cassette, Letter to Victim. Replay returns before SaveStep. | Confirm identical speaker intent on both routes, fallback on shared lines and no new progress from review or replay. |

Office.cs, Inspection.cs, Interior.cs, OpeningUI.cs, Surface.cs, Ambience.cs and OfficeBenchmark.cs retain namespace TLW and the same public partial Office declaration as HEAD. Office.cs still inherits MonoBehaviour. The seventh declaration is development-player-only. Walker remains a separate sealed MonoBehaviour. There is no new assembly definition. Office_Dev.unity lines 148–153 retain Assembly-CSharp::TLW.Office. These facts support one coordinated review and one script migration batch.

### Save and evidence oracle

Derived from Office.order, Evidence, SaveStep, Resume, Advance and Inspection.Accept. Compare both investigators against these values in R09–R13. The step labels below are save counts, distinct from narrative step IDs.

| done.Count | Last done key | Continue destination | Newly found suffix or effect |
|---:|---|---|---|
| 0 | none | memory | Profile already written by Begin if saving succeeded |
| 1 | Memory | walk toward door | Knocks only scheduled on fresh transition |
| 2 | Door | walk with open door | Parcel eligible on restore |
| 3 | Parcel | inspection of Letter | 001 |
| 4 | Letter | inspection of Cassette | 003 after Victim confirmation |
| 5 | Cassette | walk to player device | 002 before playback |
| 6 | Tape | walk with ringing phone | Replay eligible |
| 7 | Phone | title | 004, verify 003, choice answered |

The ID prefix is `C01-E`. Office.ReadSave checks exact done prefix, ordered found list, scene name, profile name, sensitivity and verified membership. It does **not** require the final choice or verification of 003 to accept a step-7 file. This is a validation gap relative to the normal route, with the desired compatibility policy unresolved. Office.Persist catches exceptions, but SaveStep still resumes in memory. OpeningUI.OnGUI draws saveError only in menu or journal. A journal close can therefore leave the error outside the current screen. There is no claim that a failure occurred on device.

## Six-document reconciliation

**Method.** Parse the 106 uniquely numbered walkthrough rows, expand the interaction table's 86 grouped rows, match TC IDs in the matrix and check Markdown emphasis separately from the text. For each step the action target, prerequisites, action wording, presentation and recorded outcome align where represented. Named outputs and prerequisite tokens resolve in the listed traversal from START. This checks references in the proposed order. It does not prove reachability under every alternative order. Twelve local Markdown link occurrences resolve to files. The traceability gap below concerns identifiers inside a file.

- F01 line 4, F06 steps 02.15–02.17 and F08 lines 24–26 put the title at 02.15, optional journal at 02.16 and proposed travel at 02.17. F06 labels 15 steps implemented, eight partially implemented and 83 unimplemented. They are author classifications. No PASS count follows from them.
- F01 steps 02.07–02.15 and F08 give 001 → 003 → 002 → 004. This matches the code above. F07 line 145 describes opening then picking up the parcel. F09 lines 22–31 separate actual I, E, Tab and Esc handling from future inventory, board, travel and pause. The 2.0 m witness range in F07 line 101 belongs to planned content. Walker currently casts a single 2.5 m ray.
- F02 defines P01–P09 with P08 optional. F01 10B.11 agrees. The matrix gives D08 as entry to confrontation, FILED before the second envelope, and D11 at 14.08. F08 describes proposed later spaces, not additional existing scenes. The older Chapter 01 deduction graph and evidence database are design references, not loaded gameplay files.

### Dispositions and review actions

All design filenames below are in Game_Documentation/Narrative/Chapter_01. QA references point to Game_Documentation/M031/PLAY_MODE_CHECKS.md.

| Issue and classification | Reason and evidence | Risk | Decision and dependency | Expected result | Verification |
|---|---|---|---|---|---|
| D01 · Real documentation inconsistency, intent unresolved | F01:190, F06:165 and F07:127 repeat 012 in 10B.01. F02:80 lists 004, 012, 016, 017, 024-D once each. CHAPTER_01_EVIDENCE_DATABASE.md:15 associates one ledger with three visits. | A multiset implementation might require a second copy of a unique item. Deduplicating silently could remove a desired observation. | Narrative owner must specify whether two distinct visit facts or just one evidence ID are required. No evidence establishes intentional multiplicity. Keep the row unresolved until then. | Explicit single prerequisite or separately identified observations, shared across all four documents | Reparse all 106 rows, verify no ambiguous duplicates and negative-test each missing required fact before implementing TIME |
| D02 · Real QA traceability defect | F06:3 points to CHAPTER_01_TEST_PLAN.md. Its T1–T14 cases contain zero explicit TC-step definitions. Each of 106 matrix rows names a TC. | A link can open a file while leaving the referenced case undefined. | QA and narrative owners approve a separate crosswalk under Testing in a future change. Retain the 14 broad tests. Link each TC to procedure, prerequisites, expected data, variant and evidence requirements. | 106 unambiguous case definitions with scope and execution status independent of design status | Check one definition per TC, orphan and duplicate counts zero. Current slice coverage proposals are in [runtime plan](M032_RUNTIME_QUALIFICATION_PLAN.md). |
| D03 · Real procedure mismatch and coverage limitation | QA line 75 uses Act("") twice. F03 Prompt defaults to null, so Act returns and Accept outside inspect does nothing. QA lines 35 and 119–126 inject Drive vectors which cannot distinguish opposing held keys. | False route failure or false confidence in key recovery. This does not demonstrate a runtime regression. | QA preserves the historical file. Prepare a separate current procedure using ResumeItem after exit, wait for actual eligibility and exercise DriveKeys plus physical hardware. | Motor math, held-key behavior and evidence resumption tested independently | R06–R09. Assert state before and after each call. Retain Drive for vector math only. |
| P1 · Persistence and error visibility need owner policy | Save paths and UI branches above permit progress without durable write and have weaker final-state validation | Lost progress or a misleading Continue option | Product owner defines legacy acceptance and save-failure messaging after isolated fault tests. No auto-repair. | A documented distinction between in-session progress and durable progress | R12, R13 and R19, compare a known-good file before and after fault injection |
| P2 · Keep the whole set together | Bidirectional Office dependency, physical input and four untracked links in the candidate | An incomplete checkpoint cannot reproduce the working baseline | Owner reviews all nine together, approves EOL policy and exact path set before any checkpoint | One reviewable candidate with both control and design context | [Git procedure](M032_GIT_WORKFLOW_PROPOSAL.md), compare nine intended paths and staged blobs, then qualify the exact candidate |

D01 concerns future puzzle data. D02 limits claims about chapter-wide test coverage. D03 directly affects the current prototype's qualification. None was repaired in this assessment.
