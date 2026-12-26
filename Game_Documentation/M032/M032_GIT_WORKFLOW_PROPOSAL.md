# THE LAST WITNESS — Git workflow proposal

**M03.2 · 26 December 2026 · Static review · [Decision record](M032_MILESTONE_COMPLETION_REPORT.md)**  
Source baseline `feature/chapter-01` at `85dbf5ff5a693e9615dc32dcd15ab4c4e0621d99` plus the nine protected working files.

## Proposed topology and starting point

**Create develop later at `6df6773de7fa58c4ed1f0037e60e649995d650c8`, the verified current main tip.** This is an ancestry anchor only. The first playable integration must come from a separately reviewed Chapter 01 candidate. Do not start the eight feature lines until that candidate has been integrated and retested.

Verified by local show-ref, log, merge-base and left/right counts. There are nine reachable commits. main is the merge base with feature/chapter-01, zero main-only and eight feature-only commits. Local checkpoint/m03-before-recovery points at a9557e2b68c3caf5be3f67568af2e0a4c441dfc8. There is no observed local develop or remote-tracking ref. origin exists. No network request was made. Remote heads, collaborators and protection settings remain unknown. Stop and redesign the bootstrap if the authoritative base differs or develop already exists.

```text
main (6df6773) ─────────────── approved releases and production fixes
  ├─ feature/chapter-01 → 85dbf5f → proposed nine-file checkpoint C0
  │                                  └─ reviewed integration into develop
  └─ develop begins at 6df6773 → tested integration → short feature/bugfix lines
                                    └─ release/m03.2 only after release gates
```

### Decision register

| Decision | Reason and evidence | Risk | Dependencies | Expected result | Verification |
|---|---|---|---|---|---|
| G1 Require an owner-approved checkpoint for this workflow before transition | [Nine-file review](M032_PENDING_CHANGESET_REVIEW.md) shows uncommitted controls and untracked linked documents. HEAD excludes them. | A new branch from HEAD omits the candidate. Staging may normalize text. | Owner accepts the review, exact paths and EOL behavior. Gate 0.5 remains immutable. | One commit containing all nine intended changes on feature/chapter-01. No amendments to history. | Inspect parent, paths, staged content and raw source hashes as below |
| G2 Keep the seven reports separate | Seven new untracked reports change the expected status and document the original SHA | Wildcard staging obscures provenance | Owner accepts report contents and separately approves any documentation commit | Isolated assessment history, no generated assets or private backups | Review seven names and diff only, ensure clean state before any change of workspace |
| G3 Base develop on main, bring C0 through review | main is the shared ancestor. The office exists on the feature line | Using main for gameplay work now omits eight commits. Pointing develop straight at unreviewed code bypasses integration review. | Confirm remote topology, C0 qualification, owner permission for creation and integration | Protected integration with original feature ref retained and all eight commits reachable | Inspect ancestry and compare candidate tree with integration tree, then run R01–R19 and R21 as applicable |
| G4 Route later changes via protected review lines | Existing partials share private fields. Assets and .meta form an identity pair. | Cross-agent overwrite, duplicate GUIDs, scene drift | Named writer, reviewer, migration ledger and QA evidence | Narrow reviews with recoverable history | Check claimed paths and original GUIDs against actual diff, QA records and release SHA |
| G5 Keep binary tracking unchanged for this phase | .gitattributes already marks FBX, blend, images and audio binary. Work here is text. | Unplanned LFS changes can affect checkout and builds | Separate intake review before heavy assets, hosting quota and build-client support | No LFS or history migration in M03.2 | Review attributes and prove fresh clone retrieval if a future policy is adopted |

A checkpoint is a proposed safety gate for this project, not a Git prerequisite for moving between branches. Gate 0.5 protects raw bytes independently of Git. It is on the same volume and does not constitute a full project backup.

## Owner-operated sequence, not executed

These are separate review points. Do not run them as one script. Stop on an error, unexpected status, changed file, unknown remote state or missing approval. All mutations below require new explicit authorization. Paths start at the repository root. No network or integration commands are authorized by this report.

**1 · Re-establish the exact state.** Compare the output against the [completion record](M032_MILESTONE_COMPLETION_REPORT.md), including the seven new reports. Recheck every protected source and backup against [approved hashes](M032_PENDING_CHANGESET_REVIEW.md). Confirm with the owner that remote heads have been checked through an authorized channel.

```powershell
git --no-optional-locks rev-parse --show-toplevel
git --no-optional-locks branch --show-current
git --no-optional-locks rev-parse HEAD
git --no-optional-locks status --porcelain=v1 --untracked-files=all
git --no-optional-locks diff --cached --name-status
git --no-optional-locks show-ref
git --no-optional-locks merge-base main feature/chapter-01
```

Expected before future staging is the recorded feature HEAD, original index, five modified and eleven untracked including the seven reports. No deleted or staged files. Keep further decisions and tests outside this tree until separately approved.

**2 · After owner approval of exact staging and LF conversion only.** Compare source SHA-256 and byte lengths to Gate 0.5 before and after. The approved set is explicit so neither reports nor unrelated local content enter this checkpoint.

```powershell
$pending = @(
  'Game_Documentation/Narrative/Chapter_01/CHAPTER_01_GAMEPLAY_WALKTHROUGH.md'
  'Game_Documentation/Narrative/Chapter_01/CHAPTER_01_PUZZLES.md'
  'Unity_Project/Assets/_Project/Chapter01/Inspection.cs'
  'Unity_Project/Assets/_Project/Chapter01/Office.cs'
  'Unity_Project/Assets/_Project/Chapter01/Walker.cs'
  'Game_Documentation/Narrative/Chapter_01/CHAPTER_01_GAMEPLAY_TRACEABILITY_MATRIX.md'
  'Game_Documentation/Narrative/Chapter_01/CHAPTER_01_INTERACTION_DESIGN.md'
  'Game_Documentation/Narrative/Chapter_01/CHAPTER_01_LEVEL_DESIGN.md'
  'Game_Documentation/Narrative/Chapter_01/CHAPTER_01_PLAYER_CONTROL_SPECIFICATION.md'
)
git add -- $pending
```

**3 · Review the index before committing.** Stop for any mismatch. Never automatically unstage or repair.

```powershell
git --no-optional-locks diff --cached --name-status
git --no-optional-locks diff --cached --stat
git --no-optional-locks diff --cached --check
git --no-optional-locks diff --cached --no-ext-diff --no-textconv
git --no-optional-locks ls-files --eol -- $pending
git --no-optional-locks diff --name-only
```

Require five M and four A only, no remaining tracked edits, and seven reports untracked. Inspect each staged blob as raw bytes against its protected backup with only the explicitly accepted CRLF-to-LF transformation applied in memory. Never rewrite source files to make this check pass. If byte-exact Git blobs are required, pause for a separate attribute decision. Raw backup hashes and Git object IDs serve different purposes.

**4 · Only after a second review authorizes the commit.** Recheck the index immediately beforehand. Use one checkpoint and record its actual resulting SHA as C0. The value cannot be known today.

```powershell
git commit -m "Preserve Chapter 01 controls and coordinated investigation design"
```

```powershell
git --no-optional-locks rev-parse HEAD
git --no-optional-locks rev-parse HEAD^
git --no-optional-locks diff-tree --no-commit-id --name-status -r HEAD
git --no-optional-locks status --short --untracked-files=all
```

The parent must be the original 85dbf5ff5a693e9615dc32dcd15ab4c4e0621d99. Compare raw source hashes again. Qualify C0 from isolated clean checkouts as described in the [runtime plan](M032_RUNTIME_QUALIFICATION_PLAN.md). Treat any hook changes as a discrepancy. If separately authorized, review the seven named reports as their own documentation commit. Verify its Unity_Project tree is identical to C0. Preserve C0's identity and record the exact reviewed feature tip for integration.

**5 · Only after qualification, a clean tree and a fresh owner decision to create develop.** Confirm no local or authoritative remote develop exists, main still matches the full proposed base, and the original feature line is intact. Otherwise stop. This proposed command creates a ref without switching the working copy.

```powershell
git branch develop 6df6773de7fa58c4ed1f0037e60e649995d650c8
```

Inspect show-ref and the still-active branch. Request an independently reviewed, history-preserving integration of the approved feature tip into develop. Keep automatic source-branch deletion disabled. No publication, switch or merge command is included. Re-run qualification on the actual integration revision, verify ancestry and compare Unity_Project against C0. A report-only change must be explainable in the tree difference.

## Ongoing workflow and recovery

| Line | Start | Reviewed destination and policy |
|---|---|---|
| main | Existing main | Stable baseline. Accept qualified release or urgent fix only. No direct changes, forced updates, deletion or tag replacement. |
| develop | G3 | Integration. Require owner review, static guards and applicable runtime evidence. |
| feature/* | Tested develop | Return to develop. Proposed suffixes are player-input, character, environment, investigation, dialogue, evidence, ui and save-load. Assign files before concurrency. |
| bugfix/* | Affected develop or active release | Return to the same base with reproduction and regression. Reconcile release fixes into develop. |
| release/* | Qualified develop SHA | Freeze scope. Record candidate SHA, build recipe, package lock, test evidence and known issues. After owner acceptance integrate into main and reconcile into develop. Proposed tags m03.2-rc.1 and m03.2 are reserved examples only. |
| hotfix/* | Affected production tag | Review into main and propagate the verified fix to develop and any affected release. Record a new patch version. |

**Conflict and recovery controls under G1–G4.** Freeze affected paths and retain both versions. For text, identify the owner of each behavioral change. For scene, prefab or importer conflicts, compare GUID and local IDs and have the named owner reproduce the second change in a separately authorized isolated workspace. Require a new review and affected tests. Do not silently accept either side.

Before integration, a failed candidate stays on its original line for investigation. After integration, hold promotion and identify the last accepted SHA. Preserve current work and request a separately reviewed compensating commit or a revert of the isolated change with its metadata. For a deployed incident, select the last accepted artifact under release approval. Compare recovery copies outside the repository first. No branch deletion, automatic restore, automatic revert or history rewrite is part of this procedure.
