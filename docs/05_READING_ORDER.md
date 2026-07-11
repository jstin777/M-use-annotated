# Reading Order — Learn M-USE From Zero

*The exact sequence of files to read to understand the codebase, with a one-line reason for
each. Every file listed has a `BEGINNER'S FILE GUIDE` header explaining it. Don't try to
understand every line — read the headers and the inline comments, and skim the rest.*

Budget roughly a few focused sessions. Stop at the end of any stage and you'll still have a
coherent mental model.

---

## Stage 0 — Orientation (docs, ~30 min)
1. [`docs/01_REPO_GUIDE.md`](01_REPO_GUIDE.md) — what M-USE is and the big picture.
2. [`docs/02_ARCHITECTURE.md`](02_ARCHITECTURE.md) — the session→task→trial state-machine model.
3. Keep [`docs/04_GLOSSARY.md`](04_GLOSSARY.md) open in a tab for any unfamiliar word.

## Stage 1 — The foundation (the two atoms)
4. **`_Scripts/M_USE/M_USE Modules/USE_States.cs`** — ⭐⭐ the `State` and `ControlLevel`
   classes. *Everything* is built from these. Read the header, then the `State` lifecycle
   comments. This is the single most important file.
5. `_Scripts/M_USE/.../USE_ExperimentTemplate_Classes.cs` — the tiny `EventCode` and `Reward`
   classes (Reward matters for Risk Aversion).
6. `_Scripts/M_USE/.../Session.cs` — the global switchboard you'll see referenced everywhere.

## Stage 2 — The three levels (how a session runs)
7. `_Scripts/M_USE/.../M_USE_ControlLevel_Session.cs` — the tiny class that boots everything
   (explains *how* the machine starts).
8. `_Scripts/M_USE/.../USE_ExperimentTemplate_Session.cs` — the SESSION level. Read the header
   diagram; skim the states. Don't sweat the details.
9. `_Scripts/M_USE/.../USE_ExperimentTemplate_Task.cs` — the TASK level (the block loop).
10. **`_Scripts/M_USE/.../USE_ExperimentTemplate_Trial.cs`** — ⭐ the TRIAL level. The class
    your tasks extend. Read carefully — especially the scaffolding-states diagram and
    `chooseReward()`.

## Stage 3 — See a real task end to end
11. [`docs/06_ANATOMY_OF_A_TASK.md`](06_ANATOMY_OF_A_TASK.md) — walk through EffortControl.
12. **`_USE_Tasks/EffortControl/EffortControl_Namespace.cs`** — its data defs (small, clear).
13. **`_USE_Tasks/EffortControl/EffortControl_TrialLevel.cs`** — ⭐ its trial state machine.
    This is the concrete version of everything in Stage 2. Read the state-by-state comments.
14. `_USE_Tasks/EffortControl/EffortControl_TaskLevel.cs` — its block logic and summaries.
15. `_USE_Tasks/USE_Tasks_CustomTypes.cs` — the registry that ties a task's name to its types.

## Stage 4 — The modules a task actually touches
16. `_Scripts/M_USE/.../StimulusHandling/USE_StimulusManagement.cs` — `StimDef` / `StimGroup`
    (how stimuli are shown/hidden).
17. `_Scripts/M_USE/.../InputHandling/SelectionTracking.cs` — how a "choice" is detected. Core
    to any decision task.
18. `_Scripts/M_USE/.../Data Management/USE_Data.cs` — how data columns work (pull-based).
19. `_Scripts/M_USE/.../Settings Management/ImportSettings_Level.cs` — how config files are
    read (so you understand where TrialDef values come from).
20. `_Scripts/M_USE/.../USE_Def_Namespace.cs` — the SessionDef/TaskDef/BlockDef fields (the
    full menu of built-in settings).

## Stage 5 — Making a task (when you're ready to build)
21. **`Editor/TaskCreation.cs`** — ⭐ the new-task wizard. Read this before creating your task.
22. `ScriptTemplates/` — glance at the three templates the wizard copies (what your generated
    files will start as).
23. [`docs/07_BUILD_RISK_AVERSION_TASK.md`](07_BUILD_RISK_AVERSION_TASK.md) — the step-by-step
    blueprint for your task.

## Stage 6 — Optional depth (read as needed, not up front)
- Feedback: `_Scripts/M_USE/.../FBControllers/TokenFBController/TokenFBController.cs` (virtual
  reward), then the other FB controllers.
- Other tasks similar to yours: `WorkingMemory`, `FlexLearning`, `VisualSearch` — all
  two-option/selection tasks worth skimming for patterns.
- Hardware (only if you run a neural rig): `EventCodeManager.cs`, `SyncBoxController.cs`,
  `Ports_Management/`.
- Eye tracking (only if you use it): `InputHandling/EyeTracker/`, `GazeCalibration/`.

---

### How to read a C# file you've never seen
1. Read the `BEGINNER'S FILE GUIDE` block at the top — it tells you the point of the file.
2. Find `DefineControlLevel()` (in a level/task) — the states and flow live there.
3. Read the inline `//` comments on the states/methods; skim the code between them.
4. Look up unknown terms in the glossary rather than getting stuck.

⭐ = highest priority.  ⭐⭐ = read this first of all.
