# M-USE Directory Map

*An annotated tree of the repository. File descriptions match the `BEGINNER'S FILE GUIDE`
headers now inside each `.cs` file.*

---

## File types you'll see

| Extension | What it is |
|---|---|
| `.cs` | **C# source code** — the actual program. These are what got annotated. |
| `.unity` | A Unity **scene** — a saved arrangement of objects (cameras, canvases, scripts). Binary-ish text; edit only in the Unity Editor. |
| `.meta` | Unity **metadata** paired with *every* asset, holding a unique **GUID**. Never edited or moved by hand — moving a file without its `.meta` breaks references. |
| `.asset`, `.prefab` | Unity data assets and reusable object templates ("prefabs"). |
| `.unitypackage` | A bundled importable asset package (binary). |
| `Resources/` | A special Unity folder whose contents can be loaded **by name at runtime** (`Resources.Load`). Tasks keep stimuli/config here. |

---

## The tree (top level)

```
M-use-annotated/
├── docs/                     ← THIS documentation (added by the annotation pass)
├── README.md                 ← upstream project readme
├── LICENSE                   ← MIT license
└── USE_CORE/                 ← THE UNITY PROJECT (open this folder in Unity)
    ├── Assets/               ← all project content (see below)
    ├── Packages/             ← Unity package manifest (third-party deps)
    ├── ProjectSettings/      ← Unity project configuration
    └── python_ai/            ← Python-side code for the AI-player / analysis (outside Unity)
```

## `USE_CORE/Assets/` — where everything lives

```
Assets/
│
├── _Scripts/                         ← ★ THE ENGINE (all annotated)
│   ├── M_USE/
│   │   ├── M_USE Hierarchical Finite State Machine/
│   │   │   ├── USE_ExperimentTemplate_Session.cs   ← SESSION level (the top program)
│   │   │   ├── USE_ExperimentTemplate_Task.cs      ← TASK level base class
│   │   │   ├── USE_ExperimentTemplate_Trial.cs     ← TRIAL level base class ★ tasks extend this
│   │   │   ├── SetupSession_Level.cs               ← session startup pipeline (child level)
│   │   │   ├── InitScreen_Level.cs                 ← the boot/menu screen (child level)
│   │   │   ├── SetupTask_Level.cs / VerifyTask_Level.cs ← per-task setup & config checking
│   │   │   ├── SetupTrial_Level.cs                 ← (unused boilerplate — see its note)
│   │   │   ├── Session.cs                          ← the global "switchboard" (static)
│   │   │   ├── M_USE_ControlLevel_Session.cs       ← tiny attachable subclass that boots it all
│   │   │   └── USE_ExperimentTemplate_Classes.cs   ← shared EventCode + Reward classes
│   │   │
│   │   └── M_USE Modules/                          ← the engine's "organs"
│   │       ├── USE_States.cs                       ← ★★ State + ControlLevel — the foundation
│   │       ├── USE_Def_Namespace.cs                ← SessionDef / TaskDef / BlockDef (config schema)
│   │       ├── USE_Settings.cs                     ← settings stores (Save/Restore)
│   │       ├── USE_UI.cs                           ← reusable on-screen UI primitives
│   │       ├── EventCodeManager.cs                 ← sends event codes to neural hardware
│   │       ├── SyncBoxController.cs                ← reward pulses / stimulation / TTL over serial
│   │       ├── ApplicationQuit.cs                  ← clean shutdown
│   │       ├── Settings Management/                ← ImportSettings_Level.cs = the config-file READER
│   │       ├── Data Management/                    ← USE_Data.cs (engine) + the concrete data files
│   │       ├── InputHandling/                      ← InputBroker, trackers, SelectionTracking, EyeTracker/
│   │       ├── StimulusHandling/                   ← USE_StimulusManagement.cs (StimDef / StimGroup)
│   │       ├── ConfigUI/                           ← the live between-trials tuning panel
│   │       ├── Initialization Screen/              ← folder picker + session-details form
│   │       ├── FBControllers/                      ← feedback: Touch, Audio, Halo, Token, Slider
│   │       ├── Ports_Management/                   ← serial / UDP low-level comms
│   │       ├── Display Management/                 ← multi-screen + coordinate conversion (pixels↔DVA)
│   │       ├── ExperimenterDisplay/ & ExperimenterView/ ← the experimenter's 2nd-screen dashboard
│   │       ├── TimingVerification/                 ← FlashPanelController (photodiode timing check)
│   │       └── AIPlayer/                           ← automated / external-agent player
│   │
│   └── GeneralScripts/               ← ★ utility & UI helpers (all annotated)
│       ├── SessionBuilder.cs         ← the task-queue builder screen
│       ├── DialogueController.cs, KeyboardController.cs, MaskController.cs, …
│       ├── TimerController.cs / Timer.cs, SessionAudioController.cs, Prolific_Controller.cs
│       └── (many small hover/UI cosmetic effects)
│
├── _USE_Tasks/                       ← ★ THE TASK LIBRARY (17 tasks, all annotated)
│   ├── USE_Tasks_CustomTypes.cs      ← the TASK REGISTRY (name → C# types)
│   ├── EffortControl/                ← ★ fully-annotated reference task (Risk Aversion template)
│   │   ├── EffortControl_Namespace.cs   (data defs)
│   │   ├── EffortControl_TaskLevel.cs   (block logic + summaries)
│   │   ├── EffortControl_TrialLevel.cs  (the trial state machine)
│   │   └── Resources/                    (this task's stimuli/config)
│   ├── WorkingMemory/  VisualSearch/  WhatWhenWhere/  FlexLearning/
│   ├── FeatureUncertaintyWM/  ContinuousRecognition/  KeepTrack/
│   ├── THR/  THRQ/  AntiSaccade/  TemporalOrderJudgement/  AudioVisual/
│   ├── MazeGame/  FruitRunner/       ← the two largest (game-like, many helper files)
│   ├── StimHandling/                 ← a developer DEMO task, not a paradigm
│   └── GazeCalibration/              ← the eye-tracker calibration "task" + its controller
│
├── _USE_Session/
│   └── _TaskSelection.unity          ← ★ THE MASTER SCENE — open this and press Play
│
├── Editor/                           ← ★ Unity Editor tooling (all annotated)
│   ├── TaskCreation.cs               ← ★ the "USE → Create Task Scripts/Scene" wizard
│   └── GenerateConfigTemplates.cs    ← generates blank config-file templates for a task
│
├── ScriptTemplates/                  ← the 3 task templates the wizard copies (documented, not edited)
├── WindowManager.cs                  ← sets the OS window title (Windows only)
│
└── (third-party, NOT annotated):
    TextMesh Pro/  TobiiPro/  Plugins/  com.unity.uiextensions/  WebGLSupport/
    ShaderAssets/  Prefabs/  Fonts/  AudioClips/  …
```

★ = especially important to read.  ★★ = read this first.

For the recommended reading sequence, see [05_READING_ORDER.md](05_READING_ORDER.md).
