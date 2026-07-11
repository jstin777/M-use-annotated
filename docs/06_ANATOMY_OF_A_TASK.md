# Anatomy of a Task — EffortControl End to End

*One task dissected completely, so the abstract architecture becomes concrete. EffortControl
was chosen because it's a clean two-option **choice** task — the closest existing cousin to
your planned Risk Aversion task.*

Read alongside the three annotated files in `_USE_Tasks/EffortControl/`.

---

## 1. What the subject experiences

Each trial, the subject sees a **start button**, presses it, then sees **two balloons** —
left and right. Each balloon has:
- an **effort cost**: how many clicks it takes to inflate it (shown as outline rings), and
- a **reward**: how many coins/tokens it pays out.

The subject **chooses a side** (trading effort against reward), then **inflates** the chosen
balloon by clicking until it pops, and the **token bar** fills with the reward. Then a short
pause (ITI) and the next trial.

The scientific point: how much effort will a subject expend for how much reward?
*(Risk Aversion asks the parallel question with certain-vs-probabilistic reward instead of
effort-vs-reward — same two-option choice skeleton.)*

---

## 2. The three files and what each contributes

Every task is exactly three core files (plus a scene and a Resources folder):

| File | Role | Key contents in EffortControl |
|---|---|---|
| `EffortControl_Namespace.cs` | **data definitions** | `EffortControl_TrialDef` (NumClicksLeft/Right, NumCoinsLeft/Right…), `BlockDef` with `GenerateTrialDefsFromBlockDef()`, empty `TaskDef`/`StimDef` |
| `EffortControl_TrialLevel.cs` | **the trial state machine** | `DefineControlLevel()` builds InitTrial→ChooseBalloon→…→ITI; `RecordChoices()`; `DefineTrialData()` |
| `EffortControl_TaskLevel.cs` | **block logic + reporting** | block setup (skybox, reset counters), `DefineBlockData()`, the summary/results overrides |

They connect to the framework by inheritance:
`EffortControl_TrialLevel : ControlLevel_Trial_Template` and
`EffortControl_TaskLevel : ControlLevel_Task_Template`, and register in
`USE_Tasks_CustomTypes.cs`.

---

## 3. How the config files become trials

1. A **BlockDef** config file describes each block (its `NumClicksLeft`, `NumCoinsLeft`, …).
2. `GenerateTrialDefsFromBlockDef()` (in `EffortControl_Namespace.cs`) expands one block into
   `NumTrials` **TrialDef** objects, copying the option values onto each trial.
3. The framework's Task level hands `BlockDefs[BlockCount].TrialDefs` to the Trial level when
   the block runs.
4. Each trial, `GetCurrentTrialDef<EffortControl_TrialDef>()` gives the Trial level the
   current trial's settings as `CurrentTrial`.

So the whole experiment is data: change the config files → change the experiment, no
recompile.

---

## 4. One trial, state by state

`DefineControlLevel()` creates these states and wires them. The framework's `SetupTrial`
feeds into `InitTrial`, and the last state feeds back into the framework's `FinishTrial`.

```
 SetupTrial(framework) → InitTrial → ChooseBalloon → CenterSelection → InflateBalloon
                            → Feedback → ConfirmMinTrialDuration → ITI → FinishTrial(framework)
```

| State | What happens | The pattern to learn |
|---|---|---|
| **InitTrial** | show the start button; wait for the subject to press it | trial-initiation gate; uses a `SelectionHandler` |
| **ChooseBalloon** | show both options; wait until one is selected; log the choice | ⭐ **the decision** — reads `SelectionHandler.SuccessfulChoices`, sets `SideChoice`, calls `RecordChoices()` |
| **CenterSelection** | animate the chosen option to center, discard the other | cosmetic transition via `Update` + a position check to terminate |
| **InflateBalloon** | the effort phase: click repeatedly to inflate; fill the token bar | *(Risk Aversion replaces this with an OUTCOME state that resolves the gamble)* |
| **Feedback** | show the pop + reward outcome | audio/visual feedback controllers |
| **ITI** | blank inter-trial interval | a timed wait before the next trial |

Two mechanisms to notice:
- **Choice detection.** The `SelectionHandler` (set up near the top of `DefineControlLevel`)
  watches mouse or gaze and reports completed selections; `ChooseBalloon` reads them.
- **Delays.** The task uses the framework's reusable `Delay` state via
  `StateAfterDelay`/`DelayDuration` for the small pauses between phases.

---

## 5. How the choice is recorded (copy this pattern)

`RecordChoices()` runs at the instant of choice. It:
- increments per-block and per-task tallies (`NumChosenLeft_Block`, `NumChosenLeft_Task`, …),
- uses `CompareValues(chosen, other)` → `"Higher"/"Lower"/"Same"` to classify whether the
  chosen side had higher/lower effort and reward,
- appends to `runningPerformance` (the list the adaptive-difficulty machinery reads).

For Risk Aversion this becomes: record `ChoseRisky` vs `ChoseSafe`, and (after the outcome)
whether reward was delivered.

---

## 6. How data gets written

`DefineTrialData()` declares one column per `AddDatum` call, e.g.:
```csharp
TrialData.AddDatum("TrialID", () => CurrentTrial.TrialID);
TrialData.AddDatum("InflationsNeeded", () => InflationsNeeded);
```
Each column stores a **function**; at trial end the data controller calls them all and writes
one row (pull-based logging — see [02_ARCHITECTURE.md §7](02_ARCHITECTURE.md)). Block-level
columns are declared the same way in `EffortControl_TaskLevel.DefineBlockData()`.

Your Risk Aversion analysis columns (`ChoseRisky`, `RiskySide`, `Rewarded`, `RewardAmount`,
reaction time…) go here.

---

## 7. How results reach the screens

`EffortControl_TaskLevel` overrides:
- `GetTaskSummaryData()` — the end-of-session summary (JSON + experimenter display).
- `GetTaskResultsData()` — the results screen shown after the task.
- `SetBlockSummaryString()` / `SetTaskSummaryString()` — the live experimenter-display text.

These are pure reporting — override them to show your task's headline numbers (e.g. "% chose
risky").

---

## 8. The mapping to Risk Aversion (preview)

| EffortControl | Risk Aversion equivalent |
|---|---|
| two balloons (left/right) | two options: **safe** vs **risky** |
| effort = NumClicks | *(dropped — no effort phase)* |
| reward = NumCoins | safe: fixed magnitude, p=1 · risky: larger magnitude, p<1 |
| InflateBalloon (effort) state | **Outcome** state: resolve the gamble via `chooseReward()` |
| RecordChoices: higher/lower effort & reward | RecordChoices: chose risky vs safe, rewarded or not |
| tallies: NumHigherRewardChosen… | tallies: NumChoseRisky, NumRewarded… |

The full step-by-step is in
[07_BUILD_RISK_AVERSION_TASK.md](07_BUILD_RISK_AVERSION_TASK.md).
