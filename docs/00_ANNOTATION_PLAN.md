# M-USE Annotation Plan (Phase 0)

**Branch:** `annotated` (master remains pristine at commit `5429d45e`)
**Method:** Batched. After each batch: commit → summary → update this checklist → STOP and wait for "next".
**Rules:** Comments only. No file moves/renames/deletes. No `.meta` edits. No code changes. New files only in `docs/`.

---

## 1. My understanding of the architecture (from Phase 0 exploration)

M-USE is a Unity 2020.3.40f1 / C# project. All project content lives under `USE_CORE/`
(the Unity project root). The heart of the system:

- **`USE_States.cs`** (in `_Scripts/M_USE/M_USE Modules/`) defines the two universal
  building blocks: `State` (what happens each frame while a state is active, plus
  initialization/termination hooks) and `ControlLevel` (a collection of states with
  transition logic). Everything else is built from these two classes.
- **The Hierarchical Finite State Machine** (`_Scripts/M_USE/M_USE Hierarchical Finite
  State Machine/`) implements the three nested control levels:
  - `USE_ExperimentTemplate_Session.cs` — the **Session level** (~1,536 lines): top of the
    hierarchy; runs the whole experimental session, task selection, and hands control to tasks.
    Supported by `SetupSession_Level.cs`, `InitScreen_Level.cs`, `VerifyTask_Level.cs`,
    `Session.cs` (a globally-accessible hub object).
  - `USE_ExperimentTemplate_Task.cs` — the **Task level** template (~1,217 lines): base class
    (`ControlLevel_Task_Template`) that every task's `<Task>_TaskLevel.cs` inherits from.
  - `USE_ExperimentTemplate_Trial.cs` — the **Trial level** template (~934 lines): base class
    (`ControlLevel_Trial_Template`) that every task's `<Task>_TrialLevel.cs` inherits from.
- **Modules** (`_Scripts/M_USE/M_USE Modules/`, 78 files, ~18,800 lines) mediate everything
  between the state machine and Unity/hardware: InputHandling, StimulusHandling,
  Data Management (logging), ConfigUI + Settings Management (experiment config files),
  FBControllers (feedback: audio/visual/reward), Ports_Management + SyncBox (neurophysiology
  hardware), EventCodeManager (timestamped event codes), ExperimenterDisplay/View,
  Display Management, Initialization Screen, AIPlayer, TimingVerification.
- **The Task Library** (`_USE_Tasks/`, 17 tasks, ~21,700 lines). Each task folder contains
  `<Task>_Namespace.cs` (task-specific definitions: trial data, stim/block/trial def classes),
  `<Task>_TaskLevel.cs`, `<Task>_TrialLevel.cs`, a `<Task>.unity` scene, and `Resources/`.
  `USE_Tasks_CustomTypes.cs` is the registry dictionary mapping task names → their types.
- **`_USE_Session/`** contains the `_TaskSelection.unity` scene and session `Resources/` —
  **no C# scripts of its own** (the plan reflects this; nothing to annotate there, but it
  will be documented in the guides).
- **Task-creation tooling**: `Editor/TaskCreation.cs` adds Unity menu items
  (**USE → Create Task Scripts / Create Task Scene**) that scaffold a new task from the
  templates in `ScriptTemplates/` and auto-register it in `USE_Tasks_CustomTypes.cs`.
  This is the officially supported way to start the Risk Aversion task and will anchor
  `docs/07_BUILD_RISK_AVERSION_TASK.md`.
- **`_Scripts/GeneralScripts/`** (29 files, ~2,600 lines): small UI/utility helpers
  (hover effects, timers, keyboard, session builder/summary, web/Prolific support).

## 2. Scope

**IN scope (annotate):** `_Scripts/M_USE/` (89 files), `_Scripts/GeneralScripts/` (29),
`_USE_Tasks/` (72 incl. registry), `Editor/` (2), `Assets/WindowManager.cs` (1).
**Total: 193 C# files, ~49,500 lines.**

**OUT of scope (third-party / generated — will not touch):** `com.unity.uiextensions` (191
files), `TobiiPro` (34), `WebGLSupport` (7), `TextMesh Pro`, `Plugins`, `Packages`,
`ProjectSettings`, `*.unitypackage`, `mono_crash.*`, all binaries, all `.meta` files.
`ScriptTemplates/*.txt` are code-generation templates — they will be *documented* but not
edited (an added comment would be copied into every generated task).

## 3. Batch order

**Phase 1 — core engine, session flow, modules, utilities**
- [x] **B0** — This plan (Phase 0)
- [x] **B1** — State-machine foundation: `USE_States.cs`, `USE_ExperimentTemplate_Classes.cs`, `Session.cs`, `M_USE_ControlLevel_Session.cs`
- [x] **B2** — Session level: `USE_ExperimentTemplate_Session.cs`, `SetupSession_Level.cs`, `InitScreen_Level.cs`
- [x] **B3** — Task level: `USE_ExperimentTemplate_Task.cs`, `SetupTask_Level.cs`, `VerifyTask_Level.cs`
- [x] **B4** — Trial level: `USE_ExperimentTemplate_Trial.cs`, `SetupTrial_Level.cs`
- [x] **B5** — Modules: Settings Management, `USE_Settings.cs`, Data Management
- [x] **B6** — Modules: InputHandling, StimulusHandling
- [ ] **B7** — Modules: ConfigUI, Initialization Screen
- [ ] **B8** — Modules: FBControllers, `EventCodeManager.cs`, `SyncBoxController.cs`, Ports_Management, TimingVerification
- [ ] **B9** — Modules: ExperimenterDisplay, ExperimenterView, Display Management, AIPlayer, `USE_Def_Namespace.cs`, `USE_UI.cs`, `ApplicationQuit.cs`
- [ ] **B10** — `_Scripts/GeneralScripts/` (29 utility files)
- [ ] **B11** — Task tooling: `Editor/TaskCreation.cs`, `Editor/GenerateConfigTemplates.cs`, `_USE_Tasks/USE_Tasks_CustomTypes.cs`, `Assets/WindowManager.cs` (+ document ScriptTemplates)

**Phase 1 (cont.) — task library**
- [ ] **B12** — **EffortControl** (most thorough — closest model for Risk Aversion)
- [ ] **B13** — WorkingMemory, VisualSearch, WhatWhenWhere
- [ ] **B14** — FlexLearning, FeatureUncertaintyWM, ContinuousRecognition
- [ ] **B15** — KeepTrack, THR, THRQ
- [ ] **B16** — AntiSaccade, TemporalOrderJudgement, AudioVisual, StimHandling, GazeCalibration
- [ ] **B17** — MazeGame, FruitRunner (the two biggest tasks)

**Phase 2 — documentation (in `docs/`)**
- [ ] **B18** — `01_REPO_GUIDE.md` + `03_DIRECTORY_MAP.md`
- [ ] **B19** — `02_ARCHITECTURE.md` + `04_GLOSSARY.md`
- [ ] **B20** — `05_READING_ORDER.md` + `06_ANATOMY_OF_A_TASK.md` (EffortControl dissection)
- [ ] **B21** — `08_DESIGN_NOTES.md` (read-only design commentary)

**Phase 3 — Risk Aversion blueprint**
- [ ] **B22** — `07_BUILD_RISK_AVERSION_TASK.md`

**Finish**
- [ ] **B23** — Final checklist update, `docs/CHANGELOG.md`, verification that master is untouched and no executable code changed

## 4. Coverage checklist (every in-scope C# file)

Legend: `[ ]` pending → `[x]` annotated. Line counts from Phase 0.

### B1 — State-machine foundation
- [x] `_Scripts/M_USE/M_USE Modules/USE_States.cs` (1387)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/USE_ExperimentTemplate_Classes.cs` (57)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/Session.cs` (184)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/M_USE_ControlLevel_Session.cs` (30)

### B2 — Session level
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/USE_ExperimentTemplate_Session.cs` (1536)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/SetupSession_Level.cs` (340)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/InitScreen_Level.cs` (593)

### B3 — Task level
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/USE_ExperimentTemplate_Task.cs` (1217)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/SetupTask_Level.cs` (255)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/VerifyTask_Level.cs` (284)

### B4 — Trial level
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/USE_ExperimentTemplate_Trial.cs` (934)
- [x] `_Scripts/M_USE/M_USE Hierarchical Finite State Machine/SetupTrial_Level.cs` (44)

### B5–B9 — Modules (`_Scripts/M_USE/M_USE Modules/`)
- [ ] `_Scripts/M_USE/M_USE Modules/ApplicationQuit.cs` (60)
- [ ] `_Scripts/M_USE/M_USE Modules/EventCodeManager.cs` (314)
- [ ] `_Scripts/M_USE/M_USE Modules/SyncBoxController.cs` (104)
- [ ] `_Scripts/M_USE/M_USE Modules/USE_Def_Namespace.cs` (726)
- [x] `_Scripts/M_USE/M_USE Modules/USE_Settings.cs` (996)
- [ ] `_Scripts/M_USE/M_USE Modules/USE_UI.cs` (719)
- [ ] `_Scripts/M_USE/M_USE Modules/AIPlayer/AIDataStructurces.cs` (67)
- [ ] `_Scripts/M_USE/M_USE Modules/AIPlayer/AIPlayer.cs` (94)
- [ ] `_Scripts/M_USE/M_USE Modules/AIPlayer/AIPlayerTCP.cs` (138)
- [ ] `_Scripts/M_USE/M_USE Modules/AIPlayer/TCPServerAI.cs` (132)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/ConfigUI.cs` (395)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/ConfigVars.cs` (464)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/UIBoolean.cs` (73)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/UINumber.cs` (79)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/UIRange.cs` (121)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/UIRange2.cs` (351)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/UIRange2Int.cs` (175)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/JsonSaveLoad/JsonSaveLoad.cs` (157)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/JsonSaveLoad/example/ExampleJsonData.cs` (43)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/JsonSaveLoad/example/TestJsonSaveLoad.cs` (67)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/TestConfigUI/TestConfigUI.cs` (57)
- [ ] `_Scripts/M_USE/M_USE Modules/ConfigUI/TestConfigUI/UIHotkeySelect.cs` (218)
- [x] `_Scripts/M_USE/M_USE Modules/Data Management/LogWriter.cs` (222)
- [x] `_Scripts/M_USE/M_USE Modules/Data Management/ServerManager.cs` (380)
- [x] `_Scripts/M_USE/M_USE Modules/Data Management/USE_Data.cs` (744)
- [x] `_Scripts/M_USE/M_USE Modules/Data Management/USE_ExperimentTemplate_Data.cs` (393)
- [ ] `_Scripts/M_USE/M_USE Modules/Display Management/USE_CoordinateConverter.cs` (370)
- [ ] `_Scripts/M_USE/M_USE Modules/Display Management/USE_DisplayManagement.cs` (319)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/BlockInfoPanel.cs` (129)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/ExperimenterDisplayPanels.cs` (87)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/HotKeyPanel.cs` (594)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/LogPanel.cs` (69)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/PlayerViewPanel.cs` (161)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/SessionInfoPanel.cs` (131)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/TrialInfoPanel.cs` (115)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterDisplay/USE_ExperimenterDisplay.cs` (111)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterView/ActivateMultiDisplays.cs` (47)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterView/ExperimentInfoController.cs` (216)
- [ ] `_Scripts/M_USE/M_USE Modules/ExperimenterView/EyePanelController.cs` (103)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/AudioFBController/AudioFBController.cs` (113)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/HaloFBController/CircleHalo.cs` (99)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/HaloFBController/HaloFBController.cs` (348)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/HaloFBController/ParticleHalo.cs` (73)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/SliderFBController/SliderFBController.cs` (226)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/TokenFBController/TokenFBController.cs` (406)
- [ ] `_Scripts/M_USE/M_USE Modules/FBControllers/TouchFBController/TouchFBController.cs` (318)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/FileItem.cs` (89)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/LocateFile.cs` (73)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/IStandaloneFileBrowser.cs` (13)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/StandaloneFileBrowser.cs` (151)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/StandaloneFileBrowserEditor.cs` (56)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/StandaloneFileBrowserMac.cs` (104)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/StandaloneFileBrowserWindows.cs` (134)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/Sample/BasicSample.cs` (119)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/Sample/CanvasSampleOpenFileImage.cs` (60)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/Sample/CanvasSampleOpenFileText.cs` (59)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/Sample/CanvasSampleSaveFileImage.cs` (68)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/LocateFile/StandaloneFileBrowser/Sample/CanvasSampleSaveFileText.cs` (55)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/Session Details/ItemSessionDetailsUI.cs` (50)
- [ ] `_Scripts/M_USE/M_USE Modules/Initialization Screen/Session Details/SessionDetails.cs` (73)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/InputBroker.cs` (444)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/InputTracker.cs` (69)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/MouseTracker.cs` (134)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/SelectionTracking.cs` (775)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/EyeTracker/EyeTrackerController_Base.cs` (59)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/EyeTracker/EyeTrackerData_Namespace.cs` (61)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/EyeTracker/GazeOverlay.cs` (75)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/EyeTracker/GazeTracker.cs` (79)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/EyeTracker/TobiiEyeTrackerController.cs` (98)
- [x] `_Scripts/M_USE/M_USE Modules/InputHandling/EyeTracker/TobiiGazeDataSubscription.cs` (149)
- [ ] `_Scripts/M_USE/M_USE Modules/Ports_Management/SerialPortThreaded.cs` (413)
- [ ] `_Scripts/M_USE/M_USE Modules/Ports_Management/UDPManager.cs` (202)
- [ ] `_Scripts/M_USE/M_USE Modules/Ports_Management/USE_Utilities.cs` (351)
- [x] `_Scripts/M_USE/M_USE Modules/Settings Management/ImportSettings_Level.cs` (1132)
- [x] `_Scripts/M_USE/M_USE Modules/StimulusHandling/StimDefPointer.cs` (59)
- [x] `_Scripts/M_USE/M_USE Modules/StimulusHandling/USE_StimulusManagement.cs` (900)
- [ ] `_Scripts/M_USE/M_USE Modules/TimingVerification/FlashPanelController.cs` (179)

### B10 — GeneralScripts
- [ ] `_Scripts/GeneralScripts/ButtonHover.cs` (29)
- [ ] `_Scripts/GeneralScripts/ButtonHoverEffect.cs` (48)
- [ ] `_Scripts/GeneralScripts/DialogueController.cs` (68)
- [ ] `_Scripts/GeneralScripts/FaceCamera.cs` (40)
- [ ] `_Scripts/GeneralScripts/FolderDropdown.cs` (59)
- [ ] `_Scripts/GeneralScripts/FontSizeOscillator.cs` (37)
- [ ] `_Scripts/GeneralScripts/FullScreenController.cs` (69)
- [ ] `_Scripts/GeneralScripts/HoverDetector.cs` (19)
- [ ] `_Scripts/GeneralScripts/HoverEffect.cs` (54)
- [ ] `_Scripts/GeneralScripts/HoverParent.cs` (47)
- [ ] `_Scripts/GeneralScripts/ImageHover.cs` (35)
- [ ] `_Scripts/GeneralScripts/ImageRotator.cs` (14)
- [ ] `_Scripts/GeneralScripts/ImageWithRoundedCorners.cs` (55)
- [ ] `_Scripts/GeneralScripts/InputFieldManager.cs` (75)
- [ ] `_Scripts/GeneralScripts/KeyboardController.cs` (254)
- [ ] `_Scripts/GeneralScripts/LoadingController.cs` (88)
- [ ] `_Scripts/GeneralScripts/MaskController.cs` (202)
- [ ] `_Scripts/GeneralScripts/PreserveObject.cs` (37)
- [ ] `_Scripts/GeneralScripts/Prolific_Controller.cs` (101)
- [ ] `_Scripts/GeneralScripts/RecursiveFileFinder.cs` (83)
- [ ] `_Scripts/GeneralScripts/Scroller.cs` (16)
- [ ] `_Scripts/GeneralScripts/SessionAudioController.cs` (136)
- [ ] `_Scripts/GeneralScripts/SessionBuilder.cs` (569)
- [ ] `_Scripts/GeneralScripts/SessionSummaryController.cs` (137)
- [ ] `_Scripts/GeneralScripts/Timer.cs` (12)
- [ ] `_Scripts/GeneralScripts/TimerController.cs` (162)
- [ ] `_Scripts/GeneralScripts/ToggleManager.cs` (48)
- [ ] `_Scripts/GeneralScripts/TouchDebugger.cs` (28)
- [ ] `_Scripts/GeneralScripts/VertexWobble.cs` (68)

### B11 — Task tooling
- [ ] `Editor/TaskCreation.cs` (250)
- [ ] `Editor/GenerateConfigTemplates.cs`
- [ ] `_USE_Tasks/USE_Tasks_CustomTypes.cs` (256)
- [ ] `WindowManager.cs`

### B12–B17 — Task library (`_USE_Tasks/`)
- [ ] `_USE_Tasks/AntiSaccade/AntiSaccade_Namespace.cs` (129)
- [ ] `_USE_Tasks/AntiSaccade/AntiSaccade_TaskLevel.cs` (165)
- [ ] `_USE_Tasks/AntiSaccade/AntiSaccade_TrialLevel.cs` (703)
- [ ] `_USE_Tasks/AudioVisual/AudioVisual_Namespace.cs` (51)
- [ ] `_USE_Tasks/AudioVisual/AudioVisual_TaskLevel.cs` (96)
- [ ] `_USE_Tasks/AudioVisual/AudioVisual_TrialLevel.cs` (551)
- [ ] `_USE_Tasks/ContinuousRecognition/ContinuousRecognition_Namespace.cs` (178)
- [ ] `_USE_Tasks/ContinuousRecognition/ContinuousRecognition_TaskLevel.cs` (237)
- [ ] `_USE_Tasks/ContinuousRecognition/ContinuousRecognition_TrialLevel.cs` (1561)
- [ ] `_USE_Tasks/ContinuousRecognition/ShakeStim.cs` (55)
- [ ] `_USE_Tasks/EffortControl/EffortControl_Namespace.cs` (145)
- [ ] `_USE_Tasks/EffortControl/EffortControl_TaskLevel.cs` (162)
- [ ] `_USE_Tasks/EffortControl/EffortControl_TrialLevel.cs` (1136)
- [ ] `_USE_Tasks/FeatureUncertaintyWM/FeatureUncertaintyWM_Namespace.cs` (152)
- [ ] `_USE_Tasks/FeatureUncertaintyWM/FeatureUncertaintyWM_TaskLevel.cs` (112)
- [ ] `_USE_Tasks/FeatureUncertaintyWM/FeatureUncertaintyWM_TrialLevel.cs` (922)
- [ ] `_USE_Tasks/FlexLearning/FlexLearning_Namespace.cs` (144)
- [ ] `_USE_Tasks/FlexLearning/FlexLearning_TaskLevel.cs` (195)
- [ ] `_USE_Tasks/FlexLearning/FlexLearning_TrialLevel.cs` (644)
- [ ] `_USE_Tasks/FruitRunner/CameraIntroMovement.cs` (46)
- [ ] `_USE_Tasks/FruitRunner/FR_AudioManager.cs` (51)
- [ ] `_USE_Tasks/FruitRunner/FR_EventManager.cs` (51)
- [ ] `_USE_Tasks/FruitRunner/FR_FloorManager.cs` (112)
- [ ] `_USE_Tasks/FruitRunner/FR_Item.cs` (307)
- [ ] `_USE_Tasks/FruitRunner/FR_ItemManager.cs` (126)
- [ ] `_USE_Tasks/FruitRunner/FR_PlayerManager.cs` (281)
- [ ] `_USE_Tasks/FruitRunner/FR_ScoreManager.cs` (68)
- [ ] `_USE_Tasks/FruitRunner/FruitRunner_Namespace.cs` (49)
- [ ] `_USE_Tasks/FruitRunner/FruitRunner_TaskLevel.cs` (114)
- [ ] `_USE_Tasks/FruitRunner/FruitRunner_TrialLevel.cs` (524)
- [ ] `_USE_Tasks/FruitRunner/MovementCirclesController.cs` (90)
- [ ] `_USE_Tasks/FruitRunner/SpawnHalfCircle.cs` (52)
- [ ] `_USE_Tasks/GazeCalibration/GazeCalibrationController.cs` (200)
- [ ] `_USE_Tasks/GazeCalibration/GazeCalibration_Namespace.cs` (77)
- [ ] `_USE_Tasks/GazeCalibration/GazeCalibration_TaskLevel.cs` (41)
- [ ] `_USE_Tasks/GazeCalibration/GazeCalibration_TrialLevel.cs` (677)
- [ ] `_USE_Tasks/KeepTrack/KT_ObjectManager.cs` (1136)
- [ ] `_USE_Tasks/KeepTrack/KeepTrack_Namespace.cs` (30)
- [ ] `_USE_Tasks/KeepTrack/KeepTrack_TaskLevel.cs` (158)
- [ ] `_USE_Tasks/KeepTrack/KeepTrack_TrialLevel.cs` (800)
- [ ] `_USE_Tasks/KeepTrack/PacmanDrawer.cs` (153)
- [ ] `_USE_Tasks/MazeGame/Maze.cs` (121)
- [ ] `_USE_Tasks/MazeGame/MazeGame_Namespace.cs` (179)
- [ ] `_USE_Tasks/MazeGame/MazeGame_TaskLevel.cs` (385)
- [ ] `_USE_Tasks/MazeGame/MazeGame_TrialLevel.cs` (831)
- [ ] `_USE_Tasks/MazeGame/MazeManager.cs` (874)
- [ ] `_USE_Tasks/MazeGame/Tile.cs` (211)
- [ ] `_USE_Tasks/MazeGame/TileConnector.cs` (75)
- [ ] `_USE_Tasks/MazeGame/TileSettings.cs` (138)
- [ ] `_USE_Tasks/StimHandling/StimHandling_Namespace.cs` (59)
- [ ] `_USE_Tasks/StimHandling/StimHandling_TaskLevel.cs` (39)
- [ ] `_USE_Tasks/StimHandling/StimHandling_TrialLevel.cs` (145)
- [ ] `_USE_Tasks/THR/THR_Namespace.cs` (160)
- [ ] `_USE_Tasks/THR/THR_TaskLevel.cs` (143)
- [ ] `_USE_Tasks/THR/THR_TrialLevel.cs` (686)
- [ ] `_USE_Tasks/THRQ/THRQ_Namespace.cs` (125)
- [ ] `_USE_Tasks/THRQ/THRQ_TaskLevel.cs` (123)
- [ ] `_USE_Tasks/THRQ/THRQ_TrialLevel.cs` (573)
- [ ] `_USE_Tasks/TemporalOrderJudgement/TemporalOrderJudgement_Namespace.cs` (71)
- [ ] `_USE_Tasks/TemporalOrderJudgement/TemporalOrderJudgement_TaskLevel.cs` (55)
- [ ] `_USE_Tasks/TemporalOrderJudgement/TemporalOrderJudgement_TrialLevel.cs` (267)
- [ ] `_USE_Tasks/VisualSearch/VisualSearch_Namespace.cs` (143)
- [ ] `_USE_Tasks/VisualSearch/VisualSearch_TaskLevel.cs` (261)
- [ ] `_USE_Tasks/VisualSearch/VisualSearch_TrialLevel.cs` (603)
- [ ] `_USE_Tasks/WhatWhenWhere/WhatWhenWhere_Namespace.cs` (170)
- [ ] `_USE_Tasks/WhatWhenWhere/WhatWhenWhere_SequenceManager.cs` (319)
- [ ] `_USE_Tasks/WhatWhenWhere/WhatWhenWhere_TaskLevel.cs` (287)
- [ ] `_USE_Tasks/WhatWhenWhere/WhatWhenWhere_TrialLevel.cs` (1139)
- [ ] `_USE_Tasks/WorkingMemory/WorkingMemory_Namespace.cs` (95)
- [ ] `_USE_Tasks/WorkingMemory/WorkingMemory_TaskLevel.cs` (127)
- [ ] `_USE_Tasks/WorkingMemory/WorkingMemory_TrialLevel.cs` (615)
