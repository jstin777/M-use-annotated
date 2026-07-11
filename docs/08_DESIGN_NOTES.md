# Design Notes — Read-Only Commentary

> **This document changes no code and recommends no refactors.** Its job is to help you
> *understand* why M-USE is built the way it is, tell apart standard conventions from M-USE
> choices, and know which conventions you **must follow** to add a task cleanly. Any "if I
> were redesigning this" thoughts are quarantined in the last section and explicitly **not**
> things to act on — you are extending an upstream research tool, and staying compatible with
> it matters more than any style preference.

---

## 1. Why the architecture is shaped this way

**A state machine, because experiments *are* state machines.** A behavioral trial is
literally "show fixation → wait for gaze → show stimuli → wait for choice → give reward." The
`State`/`ControlLevel` design maps one-to-one onto how experimenters already think, so task
code reads like a protocol description. This is the central, load-bearing decision and it's a
good one.

**Hierarchy (Session→Task→Trial), because experiments nest.** Sessions contain tasks contain
blocks contain trials. Making each level the *same kind of object* (a `ControlLevel`) means
one engine handles all four scales, and a State at any level can host a sub-machine. That
uniformity is elegant and worth appreciating.

**Config-driven tasks, because science needs to vary parameters without programmers.** The
"Def" family + tab-delimited config files let a researcher change timings, rewards, and trial
structure by editing a spreadsheet. This is why so much code is parsing/reflection: it buys
non-programmers control over experiments.

**Composition through delegates, not deep inheritance.** Tasks don't override dozens of
methods; they *attach* small behaviors (lambdas) to States. This keeps the framework and the
task loosely coupled — the engine calls your snippets at the right moments.

---

## 2. Idiomatic Unity/C# vs. M-USE-specific — learn to tell them apart

Knowing which patterns are "just how Unity works" vs "a choice this project made" helps you
predict what's safe to change and what's convention.

**Standard Unity/C# (you'll meet these in any Unity project):**
- `MonoBehaviour` lifecycle methods (`Awake`/`Update`/`LateUpdate`).
- Coroutines (`IEnumerator` + `StartCoroutine` + `yield`) for anything asynchronous.
- The `.meta`/GUID asset system and additive scene loading.
- `Resources.Load` for load-by-name assets.
- Delegates, generics, reflection — standard C#.

**M-USE-specific conventions (choices this project made):**
- The `State` / `ControlLevel` classes themselves (a custom FSM, not a Unity feature).
- The Session→Task→Trial template hierarchy and the three-file-per-task layout.
- The global `static Session` switchboard.
- The "Def" family and the tab-delimited config-file format + parser.
- The naming contracts (below) that the engine relies on via `GameObject.Find` and string
  lookups.
- Pull-based data logging (`AddDatum` stores a value-fetching function).

When an annotation flags something as unusual, it means the second category.

---

## 3. Conventions you MUST follow to add a task cleanly

These aren't style preferences — the engine finds things by name and by registry entry, so
breaking them breaks the task at runtime (often silently). The new-task wizard
(`Editor/TaskCreation.cs`) exists precisely to get them right; prefer it over hand-copying.

1. **Use the wizard.** `USE → Create Task Scripts`, then (after it compiles) `USE → Create
   Task Scene`. This creates the folder, the three name-matched scripts, the scene, and the
   registry entry correctly.

2. **Naming contracts the engine depends on:**
   - File name must match class name (Unity requirement) — e.g. `RiskAversion_TrialLevel.cs`
     must contain `class RiskAversion_TrialLevel`.
   - The scene's script object must be named `<TaskName>_Scripts` and its camera
     `<TaskName>_Camera` — the Session level does `GameObject.Find("<TaskName>_Camera")` etc.
   - The task's namespace is `<TaskName>_Namespace`.

3. **Register the task** in `_USE_Tasks/USE_Tasks_CustomTypes.cs` (the wizard does this at the
   `//#…DO NOT DELETE THIS LINE#` markers). Without the registry entry, reflection can't find
   your types and the task won't load. Never delete those marker lines.

4. **Never move/rename/delete files by hand** in the Unity project (see the `.meta`/GUID note
   in the glossary). Rename tasks via the tooling or by recreating, not by editing filenames.

5. **Subclass the four Defs** in your `_Namespace.cs` (`<Task>_TaskDef/BlockDef/TrialDef/
   StimDef`) even if some are empty — the framework expects all four types to exist and be
   registered.

6. **Build your states inside `DefineControlLevel()`**, wire the framework's `SetupTrial` into
   your first state and your last state into `FinishTrial`, and declare data columns in
   `DefineTrialData()`. Don't fight the scaffolding — insert into it.

7. **Put stimuli/config where the loaders look** — a task's `Resources/` (or the configured
   config folder), matching the paths in your StimDef/config files.

Follow these and your task behaves like every built-in one, and you can still pull upstream
updates.

---

## 4. SOMEDAY / OPINIONS — do NOT act on these

*Parked curiosities for when you're fluent, explicitly out of scope now. Acting on any of
these would fork you away from upstream M-USE and is not recommended while you're learning or
while staying update-compatible matters. Listed only so the observations don't clutter the
annotations.*

- **The global `static Session`** trades safety for convenience: it makes code short but hides
  who-depends-on-what, and it makes automated testing harder (there's one shared world). A
  from-scratch design might inject dependencies instead. *Not worth changing here* — it's
  woven through every file.
- **Config parsing via reflection + stringly-typed field names** means a typo in a config
  becomes a runtime error, not a compile error. A schema/validation layer could catch these
  earlier. Upstream's answer is the `GenerateConfigTemplates` tool; use that.
- **Some near-duplicate task code** (many tasks share InitTrial/SelectionFeedback/TokenFeedback/
  ITI patterns). A shared "choice task" base could reduce copy-paste — but the flat, explicit
  per-task files are also *easier to read and modify in isolation*, which for a research tool
  edited by many people is arguably the right trade. Don't abstract prematurely.
- **A couple of dead/boilerplate files** exist (e.g. `SetupTrial_Level.cs` is unused; one file
  name is misspelled `AIDataStructurces.cs`). Flagged in their annotations; **left untouched**
  because renaming/deleting risks Unity references for zero functional gain.
- **Mixed line endings and file encodings** (some files are UTF-16, some CRLF) across the repo.
  Cosmetic; normalizing would create huge noisy diffs against upstream. Leave alone.

The through-line: M-USE optimizes for *researchers editing experiments*, not for textbook
software purity, and most of its "unusual" choices serve that goal. The best way to build on
it is to learn its conventions and follow them — which is exactly what
[07_BUILD_RISK_AVERSION_TASK.md](07_BUILD_RISK_AVERSION_TASK.md) does.
