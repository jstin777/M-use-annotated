# Annotation Changelog

Everything added by the annotation pass, all on the **`annotated`** branch. The **`master`**
branch is untouched and pristine at its original commit `5429d45e`.

## What changed
- **193 C# files** annotated with beginner-oriented comments (`BEGINNER'S FILE GUIDE` headers
  + inline explanations). **~3,000 comment lines added.**
- **Zero executable code changed.** Verified mechanically: `git diff master..annotated` over
  all `.cs` files shows **0 lines removed or modified** — every change is a pure comment/blank
  addition. No files were moved, renamed, or deleted; no `.meta` files touched.
- **9 documentation files** created in `docs/`.

## Coverage
- ✅ Engine: state machine (`USE_States.cs`) + Session/Task/Trial templates + all setup levels.
- ✅ All modules: input, stimulus, data, settings/config, feedback, hardware (event codes /
  SyncBox / ports), ConfigUI, displays, coordinate conversion, AI player, eye tracking.
- ✅ All 29 GeneralScripts utilities.
- ✅ Task tooling: the new-task wizard (`TaskCreation.cs`), the task registry, config-template
  generator.
- ✅ All 17 tasks in the library. **EffortControl annotated in depth** (the Risk Aversion
  template); the others get file-header guides.
- ⛔ Third-party/generated code intentionally left untouched (TobiiPro, TextMesh Pro,
  com.unity.uiextensions, WebGLSupport, Plugins, Packages, binaries).

Full file-by-file checklist: [00_ANNOTATION_PLAN.md](00_ANNOTATION_PLAN.md).

## Documents added (`docs/`)
| File | Purpose |
|---|---|
| `00_ANNOTATION_PLAN.md` | The plan + full coverage checklist (all items ✅). |
| `01_REPO_GUIDE.md` | Start-here beginner tour of the whole repo. |
| `02_ARCHITECTURE.md` | Deep dive on the state machine and session→task→trial flow. |
| `03_DIRECTORY_MAP.md` | Annotated file/folder tree. |
| `04_GLOSSARY.md` | Every C#/Unity/M-USE term, defined simply. |
| `05_READING_ORDER.md` | Exact sequence to learn the codebase from zero. |
| `06_ANATOMY_OF_A_TASK.md` | EffortControl dissected end to end. |
| `07_BUILD_RISK_AVERSION_TASK.md` | Step-by-step blueprint for the new Risk Aversion task. |
| `08_DESIGN_NOTES.md` | Read-only design commentary + conventions you must follow. |

## How to use this
- Read the docs in the order above (or follow `05_READING_ORDER.md`).
- To compare against the original at any time: `git diff master..annotated`.
- To build your task: follow `07_BUILD_RISK_AVERSION_TASK.md`.
