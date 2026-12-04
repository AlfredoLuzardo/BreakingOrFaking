# Breaking or Faking

Breaking or Faking is a single-player 2D newsroom game built in Unity for COMP 7082 Software Engineering. You play a city newspaper editor who must decide which stories to publish before the deadline. Across seven shifts and 35 cases, you compare articles with photographs, records, and reference facts, then stamp each story **Approve** or **Deny**.

## High-level design

The game turns fact-checking into a timed decision. Players have to identify claims that conflict with the evidence, apply the rules in effect that day, and decide when they have checked enough to make a call. The results screen explains the outcome through story-by-story feedback and a score breakdown.

- **Campaign content.** Unity ScriptableObjects define the campaign order, daily rules, story cases, articles, photographs, and reference facts. A story case supplies its expected decision and links document sections to any rules they violate.
- **Desk interaction.** `DeskController` manages the case queue, timer, and scoring. `ContradictionChecker` compares the selected document section with the selected rule and reports the result.
- **Progress and feedback.** `GameSession` carries decisions and scores between scenes. The results screen reads that state to show the daily breakdown and cumulative score.

```text
Title → Briefing → Desk → Results
                          ├─ Next day → Briefing
                          └─ Final day → Title
```

## Gameplay

1. Select **Start Game**, read the briefing, then select **Start Day**. Pay attention to rules added or removed for the shift.
2. Read the article. Drag evidence around the desk to compare documents, consult the **Info Book** for reference facts, and use the **magnifier** to inspect small details.
3. Select a document section and a rulebook entry to check for a contradiction. The desk displays **CONTRADICTS** or **NO CONTRADICTION**.
4. Stamp the story **Approve** if it checks out or **Deny** if the evidence exposes a false claim.
5. Select **End Day** after reviewing the queue. If time expires, the shift ends automatically and remaining cases are counted as undecided. Review the results and continue to the next shift.

### Default scoring

| Event | Points |
| --- | ---: |
| Correct publishing decision | +100 |
| Incorrect publishing decision | −50 |
| First discovery of a section–rule contradiction that day | +25 |
| First three incorrect contradiction checks per day | 0 |
| Each subsequent incorrect contradiction check that day | −10 |

Scoring can be adjusted in the Unity Inspector. [Scoring settings](Assets/Data/ScoringSettings.asset)

## Requirements and setup

### Play the Windows build

Use a 64-bit Windows PC with a mouse and keyboard. Clone the `dev` branch or download and extract its source archive, then run `Build/BreakingOrFaking.exe`. Keep the contents of `Build/` together. The standalone player includes the Unity runtime. [Windows build folder](Build/)

### Run from source

Install **Unity Hub**, **Unity 6.3 (6000.3.23f1)**, and **Git**. The editor resolves project packages when it opens the project, including Universal Render Pipeline, Input System, and the Unity Test Framework. [Editor version](ProjectSettings/ProjectVersion.txt) · [Package manifest](Packages/manifest.json)

```sh
git clone --branch dev https://github.com/AlfredoLuzardo/BreakingOrFaking.git
```

1. Add the cloned `BreakingOrFaking` folder to Unity Hub and open it with the specified editor version.
2. Wait for Unity to import assets and resolve packages.
3. Open `Assets/Scenes/Title.unity` and press **Play**.

To produce a fresh Windows build, open **File → Build Profiles**, select the Windows platform, and confirm that `Title` is the first enabled scene. Choose **Build** and select a new output folder. Distribute that folder's runtime files together. [Build scene list](ProjectSettings/EditorBuildSettings.asset)

## Project structure

| Path | Contents |
| --- | --- |
| [`Assets/Scenes/`](Assets/Scenes/) | Title, Settings, Briefing, Desk, and Results scenes |
| [`Assets/Data/`](Assets/Data/) | Campaign, days, cases, articles, evidence, rulebook entries, weather, and scoring assets |
| [`Assets/Scripts/Data/`](Assets/Scripts/Data/) | ScriptableObject definitions for the campaign and its content |
| [`Assets/Scripts/Desk/`](Assets/Scripts/Desk/) | Desk controller, rule checks, document views, and inspection tools |
| [`Assets/Scripts/Game/`](Assets/Scripts/Game/) | Cross-scene session state, decision records, and scene transitions |
| [`Assets/Art/`](Assets/Art/) and [`Assets/Prefabs/`](Assets/Prefabs/) | Game art and reusable Unity prefabs |
| [`Assets/Tests/Editor/`](Assets/Tests/Editor/) | Edit Mode tests |
| [`Packages/`](Packages/) and [`ProjectSettings/`](ProjectSettings/) | Package dependencies and Unity project configuration |
| [`Build/`](Build/) | Packaged Windows player |

## Tests and verification

Open **Window → General → Test Runner**, select **EditMode**, then choose **Run All**. The test suite covers campaign progression and rule changes, document parsing and rule links, verdict correctness, story cases, and score tracking. [Test sources](Assets/Tests/Editor/)

For a quick manual check, start Day 1, check a claim against a rule, and stamp the five articles. Select **End Day** and confirm the decision rows and score breakdown appear. Select **Next Day** and confirm that Day 2 opens. To verify the timeout path, let a shift expire with a story still on the desk and check the undecided count on the results screen.

## CI/CD on GitHub

The GitHub Actions workflow runs Unity Edit Mode tests before building a Windows x64 player. The run page contains the Edit Mode report and the Windows ZIP under **Artifacts**. Pushes to `dev`, `main`, or the CI setup branch `cicdtuantest` trigger the workflow, as do pull requests from within this repository into `dev` or `main`. [Workflow configuration](.github/workflows/unity-ci-cd.yml)

Add your Unity credentials in **Settings → Secrets and variables → Actions**. Use one Unity account for all secrets in each set.

| Workflow source | Email and password secrets | License secret |
| --- | --- | --- |
| Pushes or pull requests from `cicdtuantest` | `UNITY_EMAIL_T`, `UNITY_PASSWORD_T` | `UNITY_SERIAL_T` for a serial key or `UNITY_LICENSE_T` for a Personal license file |
| Other branches and release tags | `UNITY_EMAIL`, `UNITY_PASSWORD` | `UNITY_SERIAL` for a serial key or `UNITY_LICENSE` for a Personal license file |

Follow the activation instructions for your license type. [GameCI activation guide](https://game.ci/docs/github/activation/)

To publish a Windows ZIP under **Releases**, push a `v`-prefixed tag such as `v1.0.0` on a commit that contains the workflow. GitHub publishes the ZIP after that tag's tests and build pass.

## Adding a story

1. In the Unity Project window, use **Create → Breaking or Faking** to create an article and any evidence assets.
2. Create a **Story Case**. Assign its article and evidence, set **Is True**, and add reference facts as needed.
3. For a false case, link the offending document sections to the applicable rules. Check the Unity Console for warnings about missing articles or contradictions that disagree with the expected answer.
4. Add the case to the intended day and confirm its contradiction rules are available that day. The campaign asset determines the order of play. [Campaign asset](Assets/Data/Campaign.asset)

## Current limitations

Campaign progress lasts for one play session. Quitting ends the run, and **Start Game** begins a new campaign.

## Team

- Alfredo Luzardo
- Marco Poon
- Tuan Thanh Nguyen

The newsroom workflow was inspired by *Papers, Please*. Reference photographs are credited in the [photo sources](Assets/Data/Day2/Sources.md), and the project art folder includes [sprite and import notes](Assets/Art/BreakingOrFaking_Art/README.md).
