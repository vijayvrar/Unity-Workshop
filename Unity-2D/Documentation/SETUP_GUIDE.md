# Unity 2D Platformer – Setup Guide

This guide describes a beginner-friendly 2D platformer exercise built with Unity.

## 1. Project setup

- Unity Editor: Unity 6.3 LTS (`6000.3.29f1`)
- Project template: Universal 2D

Create and save a scene named `SampleScene`.

## 2. Scene objects

Create these GameObjects using 2D built-in sprites:

- `Player` – Circle sprite
- `Ground` – Square sprite scaled into a long platform
- `Platform_01`, `Platform_02`, `Platform_03` – Square sprites scaled into platforms
- `Obstacle` – Square sprite
- `Background` – Square sprite scaled to cover the camera view
- `Coin` – Circle sprite

Set the Background Sprite Renderer Order in Layer to `-10` so it appears behind the other objects.

Use the Inspector to set object positions, scales and colours.

## 3. Physics components

### Player

Add:
- `Rigidbody2D`
  - Body Type: Dynamic
  - Gravity Scale: 1
  - Freeze Rotation Z: enabled
- `CircleCollider2D`

### Ground, platforms and obstacle

Add a `BoxCollider2D` to each.

The obstacle must also be assigned to the `Ground` layer if the player should be able to jump while standing on it.

## 4. Ground layer and GroundCheck

1. Create a layer named `Ground` using the Layer dropdown > Add Layer.
2. Assign `Ground`, all platforms, and any solid obstacle that should count as floor to this layer.
3. Create an empty child GameObject under Player named `GroundCheck`.
4. Set its local position to approximately `(0, -0.5, 0)`.
5. In the PlayerMovement component, assign:
   - Ground Check: the `GroundCheck` child Transform
   - Ground Layer: the `Ground` layer

The GroundCheck point is used by `Physics2D.OverlapCircle` to detect whether the player is standing on an object in the Ground layer.

## 5. Input System setting

This project uses the legacy `Input.GetAxis("Horizontal")` API and `Input.GetKeyDown`.

If Unity reports an InvalidOperationException about the Input System:
1. Stop Play mode.
2. Open Edit > Project Settings > Player.
3. Find Other Settings > Configuration.
4. Set Active Input Handling to `Both`.
5. Restart the Unity Editor when prompted.

## 6. Player movement script

Copy `Assets/Scripts/PlayerMovement.cs` into the project's `Assets/Scripts` folder and attach it to Player.

In the Inspector, set:
- Move Speed: `5`
- Jump Force: `8`
- Ground Check: drag the GroundCheck child here
- Ground Layer: select `Ground`

Controls:
- A / D or Left / Right arrows: move
- Space: jump

This sample uses `Rigidbody2D.linearVelocity`, supported by Unity 6.

## 7. Coin collection

1. Create a Coin using a Circle sprite.
2. Add `CircleCollider2D` and enable `Is Trigger`.
3. Create a tag named `Player` and assign it to the Player GameObject.
4. Attach `CoinCollection.cs` to the Coin.
5. Drag the Coin from Hierarchy into `Assets/Prefabs` to create a Prefab.
6. Duplicate the Coin Prefab in the scene to place more coins.

The Player needs a Collider2D and Rigidbody2D. When the Player touches a Coin, the script logs `Coin Collected!` in the Console and destroys that Coin instance.

## 7.5 Add an on-screen scoring system

This extension displays the player's score and awards 10 points whenever a coin is collected.

### 7.5.1 Create the score UI

1. In the Hierarchy, right-click an empty area and choose **UI > Canvas**. Unity also creates an EventSystem if one is not already present.
2. Select Canvas. In the Canvas component, use **Screen Space - Overlay**.
3. In the Canvas Scaler component, set **UI Scale Mode** to **Scale With Screen Size**.
4. Right-click Canvas and choose **UI > Text - TextMeshPro**. If prompted, import **TMP Essentials**.
5. Rename the text object to `ScoreText` and set its text to `Score: 0`.
6. In Rect Transform, use the **top-left** anchor preset. Set Pos X to `30`, Pos Y to `-30`, Width to `250`, and Height to `60`.
7. In TextMeshPro, set Font Size to approximately `36`, alignment to **Left / Middle**, and choose a readable text colour.

### 7.5.2 Create ScoreManager.cs

1. In `Assets/Scripts`, create a C# script named `ScoreManager`.
2. Replace its contents with:

```csharp
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TextMeshProUGUI scoreText;
    private int score = 0;

    private void Awake()
    {
        Instance = this;
        UpdateScoreText();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}
```

3. Save the script and return to Unity. Wait for compilation to finish.

### 7.5.3 Add and configure the ScoreManager GameObject

1. In the Hierarchy, create an empty GameObject and rename it `ScoreManager`.
2. Attach the `ScoreManager.cs` component.
3. Drag the `ScoreText` object from the Hierarchy into the component's **Score Text** field in the Inspector.

### 7.5.4 Update CoinCollection.cs

Add the score update when the Player collects a coin. The complete script should be:

```csharp
using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Collect the coin only when the Player touches it.
        if (other.CompareTag("Player"))
        {
            Debug.Log("Coin Collected!");
            ScoreManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
    }
}
```

The Player must have the `Player` tag, and the Coin must have a Collider2D with **Is Trigger** enabled. Make sure the scene contains one active ScoreManager GameObject and that its Score Text reference is assigned.

### 7.5.5 Test the scoring system

1. Save the scene and press **Play**.
2. Confirm the score starts at `Score: 0`.
3. Collect one coin. The score should become `Score: 10`.
4. Collect the second coin. The score should become `Score: 20`.
5. Collect the third coin. The score should become `Score: 30`.

Each collected coin is worth 10 points. The coin is destroyed after collection, so it cannot be collected again in the same play session.

### 7.5.6 Scoring checklist

- [ ] Canvas created with Screen Space - Overlay.
- [ ] TextMeshPro Essentials imported and `ScoreText` created.
- [ ] ScoreText positioned at the top-left of the screen.
- [ ] `ScoreManager.cs` created and attached to a ScoreManager GameObject.
- [ ] ScoreText assigned in the ScoreManager Inspector field.
- [ ] `CoinCollection.cs` calls `ScoreManager.Instance.AddScore(10)`.
- [ ] Play test confirms the score increases by 10 per coin.


## 7.6 Add a coin collection sound effect

This optional extension keeps the original `CoinCollection.cs` script unchanged. Use the separate `CoinCollectionWithSound.cs` script when you want the coin to play a sound as it is collected.

1. Import a short coin sound effect (`.wav` or `.mp3`) into your project. For example, create `Assets/Audio` and place the audio file there.
2. In `Assets/Scripts`, create a C# script named `CoinCollectionWithSound`.
3. Replace its contents with:

```csharp
using UnityEngine;

public class CoinCollectionWithSound : MonoBehaviour
{
    public AudioClip coinSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Collect the coin only when the Player touches it.
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddScore(10);

            if (coinSound != null)
            {
                AudioSource.PlayClipAtPoint(coinSound, transform.position);
            }
            else
            {
                Debug.LogWarning("Coin collection sound is not assigned.", this);
            }

            Destroy(gameObject);
        }
    }
}
```

4. Select the Coin Prefab and replace the `CoinCollection` component with `CoinCollectionWithSound`. Do not leave both collection scripts attached to the same coin.
5. Drag the imported audio clip into the **Coin Sound** field on the `CoinCollectionWithSound` component.
6. Apply the Prefab changes, save the scene and press Play.
7. Collect a coin. The score should increase by 10, the coin should disappear, and its sound should play.

The script uses `AudioSource.PlayClipAtPoint`, so you do not need to add an AudioSource component to the Coin. If no clip is assigned, the coin still scores and is collected, and Unity displays a warning in the Console.
## 8. Create the 2D Animation Clips

This section creates three simple Transform-based animation clips for the Player: `Player_Idle`, `Player_Walk` and `Player_Jump`. The clips are created in the Unity Editor using the Animation window. They are saved as animation assets and then added to an Animator Controller.

### 8.1 Prepare the Player and Animation folder

1. In the Project window, open `Assets`.
2. Create a folder named `Animations` if it does not already exist.
3. Select the `Player` GameObject in the Hierarchy. Make sure it has a **Sprite Renderer**.
4. Open **Window > Animation > Animation**. Keep the **Animator** window available as well; it can be opened from **Window > Animation > Animator**.
5. With Player selected, click **Create** in the Animation window if this is the first clip. Save the clip as `Player_Idle` inside `Assets/Animations`.

Unity will add an **Animator** component to the Player and create an Animator Controller if one does not already exist. The first clip created is normally assigned as the default state in that controller.

### 8.2 Create Player_Idle

1. Select Player in the Hierarchy and open the Animation window.
2. Choose the `Player_Idle` clip from the clip dropdown.
3. Make sure the Animation window's red **Record** button is enabled.
4. At time `0:00`, set the Player Transform **Scale** to `(0.8, 0.8, 1)`.
5. Move the Animation timeline to `0:30` (0.5 seconds at 60 samples per second) and set Scale to `(0.9, 0.9, 1)`.
6. Move the timeline to `1:00` (1 second) and set Scale back to `(0.8, 0.8, 1)`.
7. Disable Record and press Play in the Animation window to preview the breathing/pulsing effect.
8. Select the `Player_Idle` clip asset in the Project window. In the Inspector, enable **Loop Time** and click **Apply** if shown.

Unity records keyframes for the Transform Scale property at the selected times. If the timeline frame rate differs, use the time ruler to place keys at 0, 0.5 and 1 second rather than relying on frame numbers.

### 8.3 Create Player_Walk

1. Select Player and open the Animation window.
2. Open the clip dropdown and choose **Create New Clip** (or **Create** if the window prompts you to create a clip).
3. Save the new clip as `Player_Walk` in `Assets/Animations`.
4. Enable the red **Record** button.
5. At time `0:00`, set Transform **Rotation Z** to `-10` degrees.
6. At time `0:15` (0.25 seconds at 60 samples per second), set Rotation Z to `+10` degrees.
7. At time `0:30` (0.5 seconds), set Rotation Z back to `-10` degrees.
8. Disable Record and preview the clip.
9. Select the `Player_Walk` clip asset and enable **Loop Time** in the Inspector.

This creates a simple side-to-side rocking motion. It is a basic demonstration of keyframing, not a full sprite-frame walk cycle.

### 8.4 Create Player_Jump

1. Select Player and open the Animation window.
2. Create a new clip and save it as `Player_Jump` in `Assets/Animations`.
3. Enable the red **Record** button.
4. At time `0:00`, set Transform **Scale** to `(0.8, 0.8, 1)`.
5. At time `0:15` (0.15 seconds), set Scale to `(0.7, 1.0, 1)`.
6. At time `0:30` (0.3 seconds), set Scale back to `(0.8, 0.8, 1)`.
7. Disable Record and preview the clip.
8. Select the `Player_Jump` clip asset and make sure **Loop Time** is disabled.

This clip creates a short squash/stretch effect. It does not move the Player upward; the actual jump movement is handled by `PlayerMovement.cs` and the Rigidbody2D.

### 8.5 Create and configure the Animator Controller

1. Select Player and locate its **Animator** component in the Inspector.
2. If the **Controller** field is empty, create an Animator Controller in `Assets/Animations` (Project window: right-click > Create > Animator Controller), then assign it to the Player's Animator component.
3. Open **Window > Animation > Animator**.
4. Drag `Player_Idle`, `Player_Walk` and `Player_Jump` from `Assets/Animations` into the Animator graph. Unity creates one state for each clip.
5. Right-click `Player_Idle` and choose **Set as Layer Default State**. The default state is shown in orange.
6. Save the scene and Animator Controller.

At this stage, all three clips exist as Animator states, but the current `PlayerMovement.cs` script does not set Animator parameters or trigger state changes. The Animator therefore remains in its default state unless you manually preview or select another state.

### 8.6 Optional: Add simple state transitions

If you want to demonstrate transitions in the Animator window, you can create them manually, but automatic switching requires additional script logic and Animator parameters. Do not claim that the current movement script automatically switches between Idle, Walk and Jump.

For a fully integrated animation controller, a later version of the project would need to:
- Add a Boolean parameter such as `IsMoving` and a Trigger such as `Jump`.
- Update `PlayerMovement.cs` to set those parameters when the player moves or jumps.
- Configure transitions between Idle, Walk and Jump using those parameters.

These code and Animator changes are outside the current starter script. Keep the three clip-creation steps separate unless you decide to extend the project.

### 8.7 Animation checklist

- [ ] `Player_Idle` created and Loop Time enabled.
- [ ] `Player_Walk` created and Loop Time enabled.
- [ ] `Player_Jump` created and Loop Time disabled.
- [ ] All three clips are visible as states in the Animator Controller.
- [ ] `Player_Idle` is the default state.
- [ ] The scene and Animator Controller are saved.

## 9. Game view resolution

For a clearer preview, select `Full HD (1920x1080)` in the Game view resolution dropdown. The Game view Scale slider controls how large the preview appears inside the Editor; it does not change the game's actual build resolution.

For a clearer preview, select `Full HD (1920x1080)` in the Game view resolution dropdown. The Game view Scale slider controls how large the preview appears inside the Editor; it does not change the game's actual build resolution.

## 10. Suggested folder layout

Keep the Unity project structure organised:

```text
Assets/
  Animations/
  Prefabs/
  Scenes/
  Scripts/
  Sprites/
  Materials/
  Settings/
Documentation/
Packages/
ProjectSettings/
```

Save the scene under `Assets/Scenes/SampleScene.unity`.

## 11. GitHub notes

For a Unity project repository:
- Commit `Assets/`, `Packages/`, and `ProjectSettings/`.
- Include the `.gitignore` file from this starter pack.
- Do not commit the generated `Library/`, `Temp/`, `Obj/`, `Logs/`, or build output folders.
- Include a screenshot or short GIF in the repository README after capturing it from your own project.
- Check the licence of any third-party assets before redistributing them.

## 12. Current scope and known limitations

This is a beginner workshop project, not a production game.

- The movement script uses `transform.Translate` for horizontal movement and Rigidbody2D velocity for jumping. For a more advanced physics-based controller, horizontal velocity can later be moved into FixedUpdate.
- Ground detection uses a small overlap circle. Adjust the GroundCheck position and radius if detection is inconsistent.
- The scoring system uses a single ScoreManager instance in the scene. The ScoreText reference must be assigned in the Inspector.
- Animation clips are not automatically state-driven yet.
- The project has not yet been configured or tested for Web publishing. Web Build Support, Web platform build settings, and hosting configuration are a separate next step.

## 13. Build and Package the Game as a Windows App

In this lesson, you will create a standalone Windows build of the 2D platformer. The build can be run on a compatible Windows computer without opening the Unity Editor.

### 13.1 Install Windows Build Support

1. Close the Unity Editor.
2. Open **Unity Hub** and go to **Installs**.
3. Find the Unity Editor version used by this project and open its options menu.
4. Choose **Add modules**.
5. Install **Windows Build Support (IL2CPP)** or the Windows build support module offered for your Unity installation. Include the Windows SDK and Visual Studio components if Unity Hub offers them and they are not already installed.
6. Reopen the project in the same Unity Editor version.

### 13.2 Prepare the scene for building

1. Open `Assets/Scenes/SampleScene.unity`.
2. Save the scene.
3. Open **File > Build Profiles** (in some Unity versions this may be shown as **Build Settings**).
4. In the scene list, add the open scene using **Add Open Scenes** if it is not already listed.
5. Confirm that `SampleScene` is included and enabled. If the game uses more than one scene, add each scene in the order it should load.

### 13.3 Select the Windows platform

1. In Build Profiles, select **Windows** as the target platform.
2. Choose the target architecture available for your intended audience, typically **Intel 64-bit (x86_64)** for modern Windows PCs.
3. If Windows is not the active platform, select **Switch Platform** and wait for Unity to finish importing and switching.
4. Check the Player settings if you want to set a product name, company name, icon or screen resolution for the standalone app.

### 13.4 Build the Windows app

1. Click **Build** (not Build And Run, for the first build).
2. Create a separate output folder outside the Unity project's `Assets` folder, for example `Builds/Windows`.
3. Choose a clear executable name, such as `Unity2DPlatformer.exe`, and start the build.
4. Wait for Unity to finish. Check the Console for build errors.

The output folder will contain the `.exe` file and supporting data folders/files. Keep the entire output folder structure together. Do not send or copy only the `.exe` file.

### 13.5 Test the standalone Windows app

1. Open the output folder in File Explorer.
2. Double-click `Unity2DPlatformer.exe`.
3. Confirm that the game opens and the correct scene loads.
4. Test left/right movement, jumping, ground collision and coin collection.
5. Close the game and repeat the test after copying the complete build folder to another location on the same PC.

To share the game, zip the complete Windows build output folder and provide the ZIP file. Tell learners that the build is for Windows and that they should extract the ZIP before running the `.exe`.

### 13.6 Troubleshooting

- **Windows platform is unavailable:** Return to Unity Hub and install the Windows Build Support module for the exact Unity Editor version used by the project.
- **The scene does not appear in the build:** Add the scene to the Scenes list in Build Profiles / Build Settings and make sure it is enabled.
- **The game opens but controls do not work:** Check that Active Input Handling is set to **Both**, as described in Step 5, then rebuild.
- **The app fails when moved to another folder:** Make sure the `.exe` and all accompanying build files and folders were copied together.
- **Build errors appear:** Read the first relevant error in the Console, fix it, and build again. Warnings do not always prevent a build, but errors usually do.

### 13.7 Windows build checklist

- [ ] Windows Build Support installed for the correct Unity Editor version.
- [ ] `SampleScene` added and enabled in the build scene list.
- [ ] Windows selected as the target platform.
- [ ] Build created in a separate output folder.
- [ ] Complete build folder tested outside the Unity Editor.
- [ ] ZIP contains the entire build output, not just the `.exe`.

