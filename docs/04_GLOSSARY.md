# M-USE Glossary

*Every term of art you'll meet in the code, defined simply. Grouped by area. When an
annotation says "see the glossary," this is where to look.*

---

## C# language terms

**Class** — a blueprint for objects that bundles data (fields) and behavior (methods). E.g.
`State` is a class; each State you create is an *instance* of it.

**Field / property** — a variable that belongs to an object (field), optionally with
get/set logic (property).

**Method** — a named piece of behavior (a function) belonging to a class.

**`static`** — belongs to the class itself, not to any one instance. There is exactly **one**
of a static thing. `Session` is a `static class`: one global switchboard, never created.

**`abstract`** — a class or method that is incomplete and *must* be filled in by a subclass.
`ControlLevel` is abstract; its `DefineControlLevel()` must be implemented by each subclass.

**`virtual` / `override`** — `virtual` marks a method a subclass *may* replace; `override` is
the subclass replacing it. Tasks `override` hooks like `DefineTrialData()`.

**Inheritance (`: BaseClass`)** — "is a kind of." `EffortControl_TrialLevel :
ControlLevel_Trial_Template` means it's a Trial level with extra task-specific behavior.

**Generic (`<T>`)** — code parameterized by a type. `GetCurrentTrialDef<EffortControl_TrialDef>()`
returns the trial def already cast to the task's specific type.

**Delegate** — ⭐ a variable that **holds a method** instead of data. Several methods can be
chained with `+=`; calling the delegate calls them all. This is how tasks hand custom
behavior to the engine. Two M-USE delegate types:
- `VoidDelegate` — stored action(s), no input, no return → "things to do."
- `BoolDelegate` — a stored yes/no question → used for termination criteria.

**Lambda (`() => …`)** — a tiny nameless method written inline. `() => Time.time > 3f` is a
`BoolDelegate` answering "have 3 seconds passed?". You'll see these *everywhere* in task code.

**`Func<T>` / `Action`** — built-in delegate types. `Func<State>` = "a method that returns a
State" (used for successors computed at runtime).

**Reflection** — inspecting/among types by *name* at runtime and calling them dynamically.
M-USE uses it to turn a task's name string into its actual C# classes.

**Coroutine (`IEnumerator` + `StartCoroutine` + `yield`)** — ⭐ a method that can **pause**
partway (`yield return …`) and resume on a later frame. Used for anything that must wait:
file I/O, downloads, scene loads, timed waits. `yield return new WaitForSeconds(1f);` pauses
one second without freezing the game.

**`null`** — "nothing / no object." A null successor State means "end this ControlLevel."

**Nullable (`int?`, `float?`)** — a number that is allowed to also be "no value" (`null`).

---

## Unity engine terms

**Unity** — the game engine M-USE is built in. Provides the rendering, input, scene, and
frame-loop machinery.

**GameObject** — any object in a scene (a camera, a stimulus, a UI panel). Behavior is added
by attaching **components**.

**Component** — a script or built-in behavior attached to a GameObject.

**MonoBehaviour** — ⭐ the base class for a component Unity can attach to a GameObject and
drive. Unity automatically calls its lifecycle methods:
- `Awake()` — once, at creation.
- `Start()` — once, before the first frame.
- `FixedUpdate()` — at a fixed physics rate.
- `Update()` — once per frame.
- `LateUpdate()` — once per frame, after all `Update`s.
`ControlLevel` is a MonoBehaviour, which is why Unity's frame loop powers the state machine.

**Frame** — one cycle of the engine updating and redrawing (typically 60+ per second). The
state machine advances once per frame.

**Scene (`.unity`)** — a saved arrangement of GameObjects. M-USE has a master scene
(`_TaskSelection.unity`) and one scene per task.

**Additive scene loading** — loading a scene *on top of* the current one(s) rather than
replacing it. Each task scene is stacked on the master scene, then unloaded when done.

**Prefab** — a saved GameObject template you can instantiate many copies of at runtime.

**`Resources` folder / `Resources.Load`** — a special folder whose assets can be loaded **by
name** at runtime. Tasks store stimuli/config here.

**`.meta` file / GUID** — ⭐ Unity pairs every asset with a `.meta` file holding a unique ID
(GUID). References between assets use GUIDs, not paths — so **moving or renaming a file
without its `.meta` silently breaks the project**. (This is why annotation added comments in
place and never moved files.)

**Inspector / `[HideInInspector]` / `[SerializeField]`** — the Inspector is Unity's panel for
editing a component's fields. `[HideInInspector]` hides a public field from it;
`[SerializeField]` exposes a private one. Cosmetic to program logic.

**Canvas** — the root object for Unity UI (buttons, text, images).

**RenderTexture** — an off-screen image a camera can draw into; used to mirror the
participant's view onto the experimenter display.

**Skybox** — the background environment; M-USE uses it for a trial's "context" image.

---

## M-USE-specific terms

**State** — one thing the experiment is doing now (see [02_ARCHITECTURE.md](02_ARCHITECTURE.md)).

**ControlLevel** — a container running one State at a time. The three experiment levels
(Session/Task/Trial) are ControlLevels.

**Session / Task / Trial level** — the three nested control levels. Session = whole session;
Task = one task's block loop; Trial = one trial at a time.

**Block** — a group of trials that share settings. A task runs an ordered list of blocks.

**Trial** — one repetition of the experiment (e.g. one decision).

**The "Def" family** — the config-driven settings objects, each read from a config file:
- **SessionDef** — whole-session settings.
- **TaskDef** — whole-task settings.
- **BlockDef** — one block's settings (and often the logic to generate its trials).
- **TrialDef** — one trial's settings (one row of a trial config file).
- **StimDef** — one stimulus (what/where/reward-meaning).
Each task **subclasses** these to add its own fields.

**Session (the class)** — the global static "switchboard": one place every module and task
reads shared references and flags from (`Session.EventCodeManager`, `Session.TrialLevel`, …).

**StimGroup** — a named set of stimuli shown/hidden together, optionally tied to a State
(auto-show on state start, auto-hide on state end).

**SelectionHandler** — the rules engine that decides when a "choice" has happened (from mouse,
touch, or gaze): how long to hold, how far the pointer may drift, what counts. A task's choice
state reads its results (`LastSuccessfulChoice`, etc.).

**Token bar (TokenFBController)** — the on-screen bar of tokens/points that fills as reward is
earned and "cashes out" when full. M-USE's standard **virtual reward** for human/desktop builds.

**Reward (class)** — a reward spec: `NumReward` units delivered with some `Probability`.
`chooseReward()` draws the probabilistic outcome. (Central to a Risk Aversion task.)

**Event code** — a small integer sent to neural-recording hardware at a meaningful moment
(stimulus on, choice, reward) so neural data can be aligned to behavior.

**SyncBox** — hardware (over serial) that fires TTL pulses for event codes, delivers physical
reward pulses, and triggers stimulation.

**DVA (degrees of visual angle)** — the vision-science unit for "how big something looks to
the eye" given viewing distance. `USE_CoordinateConverter` converts between DVA and pixels.

**Context** — the background image/skybox shown during a trial (set per block via `SetSkyBox`).

**Config source** — where config files come from: **default** (bundled in the build),
**local** (a folder on this computer), or **server** (downloaded). Exactly one is active.

**Prolific** — an online participant-recruitment platform; web builds integrate with it.

**Adaptive / staircase difficulty** — selecting the next trial's difficulty based on recent
performance (`TrialDefSelectionStyle = "adaptive"`), to home in on a threshold.

**Data controller / Datum** — the file-writing engine (`USE_Data.cs`). A **Datum** is one
column, storing a *function* that fetches its value when a row is written (pull-based logging).

---

⭐ = concept most worth internalizing early.
