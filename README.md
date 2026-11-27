# Golden Reels — Unity Slot Machine Demo

A self-contained, professional 2D slot machine demo built with **Unity 6.6 (6000.6.11f1)** for an assignment.

> **Demo only.** All credits are virtual. There is no real-money gambling, no persistence, and no network calls.

## Requirements

- Unity **6000.6.11f1** (installed via Unity Hub)
- **WebGL Build Support** module (included with this editor installation)
- A modern desktop browser for the WebGL build

## Quick start

1. Open this folder as a project in Unity 6000.6.11f1.
2. Open `Assets/Scenes/Game.unity`.
3. Press **Play**.

**Controls**

| Input | Action |
| --- | --- |
| `Space` | Spin |
| **SPIN** button | Spin |
| **+ / −** buttons | Change bet per line |
| **♪** button (top right) | Mute / unmute sound |

If you run out of credits, pressing Spin adds a one-off 500-credit top-up so the demo can always continue.

## Game rules

- **3 reels × 3 rows**, **5 fixed paylines** (top, middle, bottom, V, inverted V).
- Nine symbols: Cherry, Lemon, Grape, Bell, Bar, Seven, Diamond, **Wild**, **Scatter**.
- A win requires three of the same symbol along a payline. Payouts are a multiplier of **bet per line**.
- **Wild** substitutes for every regular symbol. Three Wilds pay the Wild jackpot.
- **Scatter** never forms a line win. Three or more Scatters anywhere:
  - pay `2× / 5× / 20× …` the total bet (depending on the count), and
  - award **10 free spins**.
- Every free spin uses a **×2 multiplier** on line wins and scatter wins. Three Scatters during a free spin retrigger **+5 spins**.
- Seven bet levels: `1, 2, 5, 10, 20, 50, 100` per line. Starting balance: **1,000** credits.

### Paytable

| Symbol | 3 of a kind (× bet/line) |
| --- | --- |
| Cherry | 5 |
| Lemon | 8 |
| Grape | 12 |
| Bell | 20 |
| Bar | 40 |
| Seven | 75 |
| Diamond | 150 |
| Wild | 250 |

## Architecture

```
Assets/
├── Art/                    Empty folders reserved for future imported art
├── Audio/                  Empty folders reserved for future imported audio
├── Resources/Art/          Procedurally generated sprites (9 symbols + UI art)
├── Scenes/Game.unity       Fully generated game scene
├── Scripts/
│   ├── Core/               SlotGame.Core — pure C#, no UnityEngine references
│   │   ├── SlotConfig.cs        Immutable rules, paytable, weights, paylines
│   │   ├── SpinEngine.cs        Seeded weighted RNG
│   │   ├── PaylineEvaluator.cs  Wild/substitution and scatter rules
│   │   ├── SlotSession.cs       Bet, spin, award and free-spin orchestration
│   │   ├── Wallet.cs            Balance and statistics
│   │   └── FreeSpinsBonus.cs    Bonus state
│   ├── Runtime/            SlotGame.Runtime — Unity presentation layer
│   │   ├── GameController.cs    Spin loop and UI wiring
│   │   ├── ReelView.cs          Reel symbol cycling and landing animation
│   │   ├── HudView.cs           HUD text binding
│   │   ├── SymbolLibrary.cs     Sprite lookup from Resources
│   │   ├── AudioService.cs      Runtime-synthesised sound effects
│   │   └── SoundToggle.cs       Mute button
│   └── Editor/             SlotGame.Editor — authoring and build automation
│       ├── TexturePainter.cs    Software rasteriser with supersampling
│       ├── SpriteFactory.cs     Generates all art into Resources/Art
│       ├── UiFactory.cs         uGUI/TMP hierarchy helpers
│       ├── SlotMachineBuilder.cs Builds the complete scene
│       ├── ProjectScaffolder.cs One-shot bootstrap
│       └── BuildScript.cs       WebGL / Windows build entry points
└── Tests/
    ├── EditMode/           Pure logic tests (no Unity runtime)
    └── PlayMode/           Scene wiring and spin-loop integration tests
```

The game outcome is generated **before** animation starts (`SlotSession.Spin` returns an immutable `SpinResult`). The views only animate that result, which keeps the rules deterministic and unit testable.

## Regenerating art and the scene

Everything visual is authored procedurally — there are no external assets.

Menu: **SlotGame → Build → Generate Art + Scene**

Headless:

```powershell
Unity.exe -batchmode -quit -projectPath . `
  -executeMethod SlotGame.Editor.ProjectScaffolder.Run -logFile bootstrap.log
```

This regenerates the sprites in `Assets/Resources/Art`, rebuilds `Assets/Scenes/Game.unity`, and registers the scene in Build Settings.

## Testing

- **40 EditMode tests** — paylines, Wild substitution, Scatters, multiplier, wallet, bonus state, RNG determinism, config validation.
- **5 PlayMode tests** — scene wiring, symbol sprites, full spin loop, bet controls.

Unity Test Runner: **Window → General → Test Runner**

Headless:

```powershell
Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode `
  -testResults TestResults/EditMode.xml -logFile editmode.log

Unity.exe -batchmode -projectPath . -runTests -testPlatform PlayMode `
  -testResults TestResults/PlayMode.xml -logFile playmode.log
```

## WebGL build

Menu: **SlotGame → Build → WebGL Player**

Headless:

```powershell
Unity.exe -batchmode -quit -projectPath . `
  -executeMethod SlotGame.Editor.BuildScript.BuildWebGL -logFile webgl.log
```

Output: `Builds/WebGL/index.html`

**Verified on 2026-11-27** with Unity `6000.6.11f1`: build result `Succeeded`, `0` errors, `10,257,063` bytes. A browser check confirmed the canvas loads with no console errors and that pressing `Space` produces a spin.

A WebGL build must be served over HTTP; opening `index.html` via `file://` will not work due to browser security restrictions. Unity's compressed build also needs gzip response headers, so use the included helper instead of `python -m http.server`:

```powershell
python Tools/serve_webgl.py
# then open http://127.0.0.1:8080/
```

The helper serves `Builds/WebGL` with `Content-Encoding: gzip` and the correct MIME types for `.js.gz`, `.wasm.gz` and `.data.gz`.

`Builds/` and `TestResults/` are ignored by Git.

## Notes

- No third-party runtime packages. UI uses `com.unity.ugui` (including TextMesh Pro essentials) and tests use `com.unity.test-framework`.
- Sound effects are synthesised at runtime with `AudioClip.Create`, so no audio files are required and WebGL works out of the box.
- The original project at `C:\Users\prana\unitysloatgame` was not modified.

## Credits

All code, symbols, UI art and sounds in this repository were generated for this assignment. TextMesh Pro essential resources are redistributed from `com.unity.ugui` per Unity's package licence.
