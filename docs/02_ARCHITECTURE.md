# M-USE Architecture

*How the whole system fits together. Read [01_REPO_GUIDE.md](01_REPO_GUIDE.md) first for the
big picture; this doc goes deep on the state machine and the session→task→trial flow.*

---

## 1. The two atoms: `State` and `ControlLevel`

Everything is built from two classes in **`_Scripts/M_USE/M_USE Modules/USE_States.cs`**.

### `State` — "one thing the experiment is doing right now"
A State is a bundle of **stored behaviors** (delegates — see the glossary), not a subclass you
write. You create a State and attach methods to it:

- **Initialization** methods — run once, on the frame the State becomes active.
- **Update** methods — run every frame while the State is active.
- **Termination** methods — run at the instant the State ends.
- **Termination specifications** — `criterion → successor`: "when this yes/no criterion
  becomes true, end and go to that next State." (`AddTimer` is the common shortcut: "after N
  seconds, go to X.")

### `ControlLevel` — "a container that runs exactly one State at a time"
A ControlLevel owns a set of States, tracks the `CurrentState`, and forwards Unity's
per-frame calls to it. `ControlLevel` is **abstract**: every subclass must fill in
`DefineControlLevel()`, the method where its States are created and wired together. It is a
Unity **MonoBehaviour**, so Unity's own frame loop can drive it.

### The lifecycle of a State (per frame)
```
   is it the CurrentState?  ─► yes
        │
        ├─ first active frame?  ─► run Initialization method(s), stamp start time
        │
        ├─ run Update method(s)                (+ forward to child level, if any)
        │
        └─ after LateUpdate: check each termination criterion in order
                 │
                 first one TRUE ─► run termination method ─► make its successor the CurrentState
                 successor == null ─► this whole ControlLevel ends
```

That's the entire engine. Everything else is States and ControlLevels wired together.

---

## 2. "Hierarchical": levels nest inside States

A State can hold a whole **child ControlLevel** (`State.AddChildLevel(child)`). While that
State is active, its child level runs inside it — the parent forwards every frame down. This
nesting is how M-USE stacks its three experiment levels:

```
 SESSION level  (ControlLevel_Session_Template)         ← isMainLevel; Unity drives this one
    │
    │  its "RunTask" State has a child:
    ▼
 TASK level     (ControlLevel_Task_Template)            ← one per running task
    │
    │  its "RunBlock" State has a child:
    ▼
 TRIAL level    (ControlLevel_Trial_Template)           ← loops over the trials of a block
    │
    │  the task inserts ITS OWN states here
    ▼
 (task-specific states: show stimulus → choice → feedback → …)
```

Only the Session level is `isMainLevel = true`; Unity calls *its* `Update` directly, and the
frame call cascades down through the active child levels.

---

## 3. The Session level — the outermost program

**File:** `USE_ExperimentTemplate_Session.cs`. Its state machine:

```
 InitScreen → SetupSession → SessionBuilder → SelectTask ⇄ LoadTask → SetupTask → RunTask
                                                   │  ▲                              │
                                                   │  └──────── (task ends) ─────────┘
                                                   ▼
                                          FinishSession → SaveData → QuitApplication

  (if an eye tracker is active, a GazeCalibration detour sits between SessionBuilder and SelectTask)
```

| State | What it does | Delegates to |
|---|---|---|
| InitScreen | boot menu: subject ID, config source, data location | `InitScreen_Level` |
| SetupSession | read session config, create data files, pre-verify every task | `SetupSession_Level` |
| SessionBuilder | experimenter arranges the queue of tasks to run | `SessionBuilder.cs` |
| SelectTask | show the task-icon menu; a click/timeout picks the next task | SelectionTracker |
| LoadTask | **additively** load the task's scene, find its `TaskLevel` | reflection + `USE_Tasks_CustomTypes` |
| SetupTask | read that task's config files | `SetupTask_Level` → `VerifyTask_Level` |
| RunTask | **plug the task's TaskLevel in as a child** and let it run | the task itself |
| FinishSession / SaveData / Quit | summary, flush data, close hardware, exit | data controllers |

Two mechanisms worth understanding here:

- **Additive scene loading.** Each task lives in its own `.unity` scene. When chosen, it's
  loaded *on top of* the master scene, run, then unloaded — so tasks stay isolated.
- **Reflection.** The session only knows the chosen task by its **name string** at runtime.
  It looks the name up in `USE_Tasks_CustomTypes.CustomTaskDictionary` to get the task's C#
  types, then builds the correctly-typed calls on the fly. (This is why registering a task in
  that dictionary — done for you by the new-task wizard — is essential.)

---

## 4. The Task level — the block loop

**File:** `USE_ExperimentTemplate_Task.cs`. A task = an ordered list of **blocks**; a block =
a series of **trials**. The Task level's job is the block loop:

```
 RunBlock → BlockFeedback ─(more blocks)→ RunBlock        (loop)
                 │
                 └─(last block)→ FinishTask → (level ends; Session returns to its menu)
```

`RunBlock` selects `BlockDefs[BlockCount]`, hands the Trial level everything it needs (this
block's `TrialDefs`, the stimulus groups, the tuning-panel variables), and runs the Trial
level as its child until the trials are done. A task's own `_TaskLevel.cs` usually only
overrides a few hooks (block setup, the data columns, and the summary/results screens).

---

## 5. The Trial level — one trial at a time

**File:** `USE_ExperimentTemplate_Trial.cs`. The framework provides scaffolding states and the
task inserts its own between them:

```
 LoadTrialTextures → LoadTrialStims → SetupTrial → [ TASK'S OWN STATES ] → FinishTrial
        ▲                                            (defined in the task's                │
        └──────────────── (more trials in block) ─── DefineControlLevel())────────────────┘
```

- **LoadTrialTextures** picks *which* `TrialDef` runs next (sequential, or adaptive difficulty).
- **LoadTrialStims** creates the per-trial data files and loads the trial's stimuli.
- **SetupTrial** resets per-trial variables and feedback controllers.
- **[task states]** — the actual experiment. The task wires `SetupTrial`'s termination into
  its first state, and its last state into `FinishTrial`.
- **FinishTrial** decides what's next (block-end rule / next trial / last trial), writes the
  trial's data, destroys the trial's stimuli.

The task author's job is essentially: create the middle states in `DefineControlLevel()`,
attach behavior (show stimuli, read the choice via a `SelectionHandler`, give feedback/reward),
and declare data columns in `DefineTrialData()`. Everything else is inherited.

---

## 6. Modules — the engine's organs

The state machine never talks to Unity or hardware directly; **modules** mediate everything,
and most are reachable through the global `Session` switchboard (`Session.cs`):

| Module | Responsibility |
|---|---|
| **ImportSettings_Level** (Settings Management) | read & parse config files (tab-delimited or JSON) |
| **USE_Data / data files** (Data Management) | record every output file (trial, block, frame, gaze) |
| **InputHandling** | InputBroker (all input funnels here), MouseTracker/GazeTracker, **SelectionTracking** (how a "choice" is detected) |
| **StimulusHandling** | StimDef (one stimulus) and StimGroup (show/hide sets tied to States) |
| **FBControllers** | feedback: touch, audio, halo glow, **token bar (virtual reward)**, slider |
| **EventCodeManager / SyncBoxController / Ports** | event codes, reward pulses, and serial/TTL sync to neural hardware |
| **ConfigUI** | the live between-trials tuning panel on the experimenter display |
| **Display Management** | multi-screen handling and pixel↔centimeter↔degrees-of-visual-angle conversion |
| **ExperimenterDisplay/View** | the experimenter's second-screen dashboard |
| **EyeTracker (Tobii)** | eye-tracking integration and calibration |

---

## 7. Data flow (how a value ends up in a file)

M-USE data recording is **pull-based**, which surprises newcomers:

1. In `DefineTrialData()` a task declares a column with a **function**, e.g.
   `TrialData.AddDatum("ChoseRisky", () => ChoseRisky);`
2. It never "pushes" values. At trial end, the data controller **calls each column's function**
   and writes one row.
3. Rows buffer in memory (`AppendDataToBuffer`) and flush to disk/server (`AppendDataToFile`).

Output files are tab-separated text (open in Excel / R / pandas), named
`<FilePrefix>__<Kind>Data_<indexes>.txt`, in per-task/per-trial folders.

---

## 8. Follow one frame end to end (the mental model)

1. Unity calls `Update()` on the **Session** level (the only `isMainLevel`).
2. Session forwards to its `CurrentState`. Say it's `RunTask` → forwards to its child, the
   **Task** level.
3. Task's `CurrentState` is `RunBlock` → forwards to its child, the **Trial** level.
4. Trial's `CurrentState` is (say) your task's `Choice` state → its Update runs: it checks the
   `SelectionHandler` for a completed choice.
5. After LateUpdate, each level checks its termination criteria bottom-up. If the choice
   completed, the Choice state ends and hands off to your `Feedback` state — next frame.

Multiply by ~60 frames/second and that's a running experiment.

Next: [04_GLOSSARY.md](04_GLOSSARY.md) for any unfamiliar term, or
[06_ANATOMY_OF_A_TASK.md](06_ANATOMY_OF_A_TASK.md) to see EffortControl dissected concretely.
