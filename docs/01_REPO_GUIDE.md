# M-USE Repo Guide — Start Here

*A beginner's tour of the M-USE codebase. If you read only one doc first, read this one.*

---

## 1. What M-USE is

**M-USE** (Multitask Universal Suite for Experiments) is a framework, built inside the
**Unity** video-game engine and written in **C#**, for running behavioral-neuroscience
experiments. You build small **tasks** (a working-memory test, a visual search, a decision
between two options) and M-USE handles everything around them: menus, configuration files,
stimulus display, input, reward, data recording, eye-tracking, and neural-recording sync.

Its defining feature is in the name — *multitask*: one session can run many different tasks
back-to-back, and the same task can run on many hardware setups (a touchscreen, a monkey rig
with juice reward and neural recording, or a web browser). That makes it powerful for
comparing conditions within and between subjects.

**Official site (docs, videos, a playable web build):** http://m-use.psy.vanderbilt.edu

---

## 2. The one big idea: a hierarchy of state machines

Almost everything in M-USE is built from one pattern, the **state machine** (formally a
*hierarchical finite state machine*). A state machine is always doing exactly **one thing**
(a *State*) at a time, and moves to another State when a condition you specify becomes true.

M-USE nests three of these inside each other:

```
   SESSION  ── the whole experimental session (menus → run tasks → save → quit)
      │
      └── one Session state runs a TASK
              │
              TASK  ── one experimental task = a series of blocks
                 │
                 └── one Task state runs the TRIAL machine, which loops over trials
                         │
                         TRIAL  ── one trial = the actual moment-to-moment experiment
                                   (show stimulus → wait for choice → give reward → …)
```

- The **Session** level is the outermost program. Exactly one runs, and Unity drives it.
- The **Task** level manages the loop over **blocks** (groups of trials that share settings).
- The **Trial** level manages one trial at a time, and this is where a task author writes
  most of their code.

Every task you can build (including your planned Risk Aversion task) plugs into this
hierarchy by providing its own Task and Trial classes. See
[02_ARCHITECTURE.md](02_ARCHITECTURE.md) for the deep version.

---

## 3. How to open and run it

> **Requirement:** Unity Editor **2020.3.40f1** (M-USE is not compatible with newer Unity).
> Install it via Unity Hub. This repo is large (~5.5 GB with resources); a full install
> wants ~20 GB free.

1. Open **Unity Hub → Add → select the `USE_CORE` folder** (that folder *is* the Unity
   project — the thing with `Assets/`, `Packages/`, `ProjectSettings/`).
2. Open the project. The first import takes a while.
3. In the Project window open the master scene: **`Assets/_USE_Session/_TaskSelection.unity`**.
4. Press **Play**. You'll get the init screen (choose configs/data locations), then the
   task-selection menu.

There's also a web build and full setup instructions on the official site above.

---

## 4. A guided tour of the folders

Everything lives under **`USE_CORE/`** (the Unity project). Inside `USE_CORE/Assets/`:

| Folder | What's in it | Annotated? |
|---|---|---|
| **`_Scripts/M_USE/`** | The **engine**: the state machine and all the modules (input, stimuli, data, config, feedback, hardware). The core of M-USE. | ✅ fully |
| **`_Scripts/GeneralScripts/`** | Small **utility/UI helpers** (timers, hover effects, dialogue, session builder). | ✅ fully |
| **`_USE_Tasks/`** | The **task library** — one folder per task (17 of them). Where experiments live. | ✅ fully |
| **`_USE_Session/`** | The **master scene** (`_TaskSelection.unity`) and session resources. No scripts of its own. | (scene, not code) |
| **`Editor/`** | **Editor tooling** — most importantly `TaskCreation.cs`, the "make a new task" wizard. | ✅ fully |
| **`ScriptTemplates/`** | The template files the new-task wizard copies to scaffold a task. | (documented, not edited) |
| `TextMesh Pro/`, `TobiiPro/`, `Plugins/`, `com.unity.uiextensions/`, `WebGLSupport/` | **Third-party** libraries (text rendering, eye-tracker SDK, UI extensions). Not M-USE code. | ⛔ untouched |

For a file-by-file map, see [03_DIRECTORY_MAP.md](03_DIRECTORY_MAP.md).

---

## 5. The four config-file concepts (the "Def" family)

M-USE tasks are **config-driven**: you change an experiment by editing tab-delimited text
files (openable in Excel/Sheets), not by recompiling. Four kinds of settings object, each
read from a config file, appear everywhere:

- **SessionDef** — settings for the whole session (which tasks, is-human, hardware on/off).
- **TaskDef** — settings for a whole task.
- **BlockDef** — settings for one block of trials.
- **TrialDef** — settings for one trial (one row of a trial config file).

Plus **StimDef** — one stimulus (what to show, where, and its reward meaning). Each task
*subclasses* these to add its own fields. This is defined in `USE_Def_Namespace.cs` and each
task's `_Namespace.cs`.

---

## 6. How the annotations work

Every C# file in scope now begins with a **`BEGINNER'S FILE GUIDE`** comment block explaining
what the file is, where it sits in the hierarchy, and the concepts you need. Important lines
have inline `//` comments. **No code was changed — only comments were added**, all on the
`annotated` git branch (the original `master` branch is untouched).

When you hit an unfamiliar term (delegate, coroutine, MonoBehaviour, prefab…), look it up in
[04_GLOSSARY.md](04_GLOSSARY.md).

---

## 7. Where to go next

- **Want to understand how it all fits together?** → [02_ARCHITECTURE.md](02_ARCHITECTURE.md)
- **Want a reading order to learn the codebase from zero?** → [05_READING_ORDER.md](05_READING_ORDER.md)
- **Want to see one task dissected end-to-end?** → [06_ANATOMY_OF_A_TASK.md](06_ANATOMY_OF_A_TASK.md)
- **Want to build your Risk Aversion task?** → [07_BUILD_RISK_AVERSION_TASK.md](07_BUILD_RISK_AVERSION_TASK.md)
- **Curious why it's designed this way?** → [08_DESIGN_NOTES.md](08_DESIGN_NOTES.md)
