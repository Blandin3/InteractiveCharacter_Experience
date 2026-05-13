# Animated Character

A Unity-based interactive 3D character animation viewer. Browse through multiple animated characters, cycle through their unique animations, and control audio — all from a clean main menu with scene transitions.

---

## Project Info

- **Engine:** Unity (URP, 3D template)
- **Version:** 0.1
- **Resolution:** 1920 x 1080 (default)
- **Scripting:** C# (.NET Standard 2.1)

---

## Characters

The project includes three playable characters, each with their own set of animations:

| Character | Animations |
|---|---|
| **Chicken Alien** | Breathing Idle, House Dancing, Shopping Cart Dance |
| **Mutant Alien** | Idle, Hip Hop Dancing, Rumba Dancing |
| **Brute** | Idle, Punch, Strafing, Walking, Standing Taunt |

---

## Scenes

| Scene | Description |
|---|---|
| `MainMenu` | Entry point with Play, Options, and Quit buttons |
| `GameScene` | Main interactive character viewer |
| `Options` | Audio settings screen |

---

## How to Open in Unity

1. Install **Unity Hub** and a compatible Unity editor version (Unity 6 recommended).
2. Clone or extract this repository.
3. Open Unity Hub, click **Add**, and select the project root folder (`Animated-Script-main`).
4. Open the project and let Unity import all assets.
5. In the Editor, open `Assets/Scenes/MainMenu.unity` as the starting scene.
6. Press **Play** to run in the editor.

---

## How to Build

1. Go to **File > Build Settings**.
2. Ensure the scenes are added in this order:
   - `Assets/Scenes/MainMenu.unity`
   - `Assets/Scenes/GameScene.unity`
   - `Assets/Scenes/Options.unity`
3. Select your target platform (e.g. **Windows, Mac, Linux**).
4. Click **Build** and choose an output folder.
5. Run the generated executable to launch the game.

---

## How to Play

### Main Menu
- Click **Play** to enter the game scene.
- Click **Options** to open audio settings.
- Click **Quit** to exit the application.

### In-Game Controls

| Input | Action |
|---|---|
| `Right Arrow` | Switch to the next character |
| `Left Arrow` | Switch to the previous character |
| `Space` | Cycle to the next animation on the current character |
| Pause/Play Button (UI) | Pause or resume the animation and audio |

- When you switch characters, the previous character resets to its idle state and the new character starts from its first animation automatically.
- The camera follows whichever character is currently active.

### In-Game Volume
- A BGM volume slider is available in the game scene UI to adjust background music in real time.
- A sound toggle mutes and unmutes all audio instantly.

---

## Audio Settings (Options Menu)

Accessible from the Main Menu or in-game:

| Control | Description |
|---|---|
| Master Volume slider | Controls overall volume |
| BGM Volume slider | Controls background music volume |
| SFX Volume slider | Controls sound effects volume |
| Sound Toggle | Enables or disables all sound |
| Mute Toggle | Instantly mutes/unmutes without losing your volume setting |
| Apply button | Saves current settings to PlayerPrefs |
| Back button | Returns to the previous scene |

All volume settings are persisted between sessions using `PlayerPrefs`.

---

## Project Structure

```
Assets/
├── Animations/       # Animation clips (.anim)
├── Animator/         # Animator controllers for each character
├── Audio/            # Audio clips
├── Brute/            # Brute character FBX models
├── ChickenAlien/     # Chicken Alien FBX models and textures
├── MutantAlien/      # Mutant Alien FBX models and materials
├── Prefabs/          # Reusable UI and game prefabs
├── Scenes/           # MainMenu, GameScene, Options
├── Scripts/          # All C# game scripts
├── Skyboxes/         # Skybox materials
├── Textures/         # Texture assets
└── Fonts/            # Font assets
```

---

## Scripts Overview

| Script | Responsibility |
|---|---|
| `GameManager.cs` | Singleton that manages the active character, switching logic, and pause/play |
| `CharacterAnimationController.cs` | Handles animation cycling and state management per character |
| `AudioManager.cs` | Singleton for playing, stopping, pausing, and unpausing named sounds |
| `CameraController.cs` | Follows the active character while maintaining a fixed offset |
| `MainMenu.cs` | Handles scene loading with crossfade transitions |
| `OptionsMenu.cs` | Manages all audio mixer settings and persists them |
| `InGameVolume.cs` | In-game BGM slider and mute toggle tied to the Audio Mixer |
| `States.cs` | Serializable data class defining an animation state (name, sound, isDancing flag) |
| `Sounds.cs` | Serializable data class for audio clip configuration (clip, pitch, volume, mixer group) |

---

## Adding a New Character

1. Import your character FBX into `Assets/` and create an Animator Controller in `Assets/Animator/`.
2. Add a `CharacterAnimationController` component to the character GameObject.
3. Populate the `States[]` array in the Inspector — each entry needs an `animationName`, optional `soundName`, and `isDancing` flag.
4. Register the character in the `GameManager` Inspector under the `Characters` array.

---

## Adding a New Animation State to an Existing Character

1. Import the animation clip into `Assets/Animations/`.
2. Add a new state to the character's Animator Controller and wire up the `animationIndex` and `isDancing` parameters.
3. Add a new entry to the character's `States[]` array in the Inspector with the matching sound name (if any).
