# Unity 3D Custom Character Animation: Step-by-Step Guide

## 1. Introduction

In this exercise, we create a basic animated 3D character using **Unity 6.3 LTS** and **Adobe Mixamo**.

We will:
- Import a Mixamo character.
- Configure Idle and Walking animations.
- Optionally add a Running animation and Shift-based running.
- Create an Animator Controller.
- Add keyboard movement using C#.
- Set up a third-person camera that follows the character.
- Add a Cube obstacle and use a Character Controller for collision.

## 2. Download Files from Mixamo

Visit [Adobe Mixamo](https://www.mixamo.com/) and sign in.

Download three FBX files using the **same character**:

1. **Character** – choose **With Skin**.
2. **Idle** animation – choose **Without Skin**.
3. **Walking** animation – choose **Without Skin**.

For the animation downloads, use:
- Format: FBX
- Frames Per Second: 30
- Keyframe Reduction: None

Your files should be similar to:

```text
Character_Animation/
├── Character.fbx
├── Idle.fbx
└── Walking.fbx
```

## 3. Import Assets into Unity

1. Open your Unity 3D project.
2. Create a folder named `Assets/Character_Animation`.
3. Copy the three FBX files into this folder.
4. Wait for Unity to finish importing.

## 4. Configure the Character Avatar

1. Select `Character.fbx`.
2. Open the **Rig** tab in the Inspector.
3. Set **Animation Type** to `Humanoid`.
4. Set **Avatar Definition** to `Create From This Model`.
5. Click **Apply**.
6. Confirm that the Avatar mapping is valid.

## 5. Configure the Animation Avatars

First, configure `Idle.fbx`:

1. Select `Idle.fbx`.
2. Open the **Rig** tab.
3. Set **Animation Type** to `Humanoid`.
4. Set **Avatar Definition** to `Copy From Other Avatar`.
5. Select the Avatar created from `Character.fbx`.
6. Click **Apply**.

Next, configure `Walking.fbx`:

1. Select `Walking.fbx`.
2. Open the **Rig** tab.
3. Set **Animation Type** to `Humanoid`.
4. Initially, try **Avatar Definition** → `Copy From Other Avatar`.
5. Select the Avatar created from `Character.fbx`.
6. Click **Apply**.

**Important – Walking Avatar troubleshooting:**

If Unity reports an error similar to:

`Transform 'mixamorig1:Hips' for human bone 'Hips' not found`

the Walking FBX may have a different bone hierarchy.

In that case:

1. Select `Walking.fbx`.
2. Change **Avatar Definition** to `Create From This Model`.
3. Click **Apply**.
4. Open the Rig tab and confirm the Avatar mapping is valid.

The tested configuration was:
- Character FBX: `Create From This Model`.
- Idle FBX: `Copy From Other Avatar`.
- Walking FBX: `Create From This Model` if copying produces the Hips error.

The Character GameObject should continue using the Avatar from `Character.fbx`.

## 6. Extract Materials and Textures

If the character does not display its original colours:

1. Select `Character.fbx`.
2. Open the **Materials** tab.
3. Use **Extract Textures** and choose a `Textures` folder.
4. Use **Extract Materials** and choose a `Materials` folder.
5. Check the material assignments on the character.

Drag the character into the Scene and confirm that its materials and textures appear correctly.

## 7. Adjust Scene Lighting

If the character looks too dark, select **Directional Light** and try:

| Setting | Value |
|---|---:|
| Rotation X | 50 |
| Rotation Y | -30 |
| Rotation Z | 0 |
| Intensity | 1.5 |

In **Window → Rendering → Lighting**, under Environment, try:
- Source: Skybox
- Intensity Multiplier: 1.2

These are starting values. Adjust them if your scene looks different.

## 8. Create the Animator Controller

1. In the Project window, right-click an empty area.
2. Select **Create → Animator Controller**.
3. Name it `Character_Animator`.
4. Double-click it to open the Animator window.
5. Drag the Idle and Walking animation clips into the Animator window.
6. Set **Idle** as the default state.

## 9. Create the Animator Parameter

1. In the Animator window, open **Parameters**.
2. Click the `+` button.
3. Select **Bool**.
4. Name it `IsWalking`.

## 10. Configure Animation Transitions

### Idle to Walking

1. Right-click **Idle**.
2. Select **Make Transition**.
3. Click **Walking**.
4. Select the transition arrow.
5. Turn **Has Exit Time** off.
6. Add the condition `IsWalking = true`.

### Walking to Idle

1. Right-click **Walking**.
2. Select **Make Transition**.
3. Click **Idle**.
4. Select the transition arrow.
5. Turn **Has Exit Time** off.
6. Add the condition `IsWalking = false`.

## 11. Enable Walking Loop

1. Select `Walking.fbx`.
2. Open the **Animation** tab.
3. Select the Walking clip.
4. Enable **Loop Time**.
5. Click **Apply**.

### Optional: Add a Run Animation

To use the extended movement script with running:

1. Open [Adobe Mixamo](https://www.mixamo.com/) and select the same character used for Idle and Walking.
2. Search for a **Running** animation.
3. Download it with **Without Skin**, FBX, 30 FPS and Keyframe Reduction set to None.
4. Import the FBX into your Unity project.
5. Select the Running FBX and open its **Rig** tab.
6. Set Animation Type to `Humanoid`.
7. Try Avatar Definition `Copy From Other Avatar` and select the Avatar from the Character FBX. If Unity reports a bone mapping error, use `Create From This Model`, click Apply and confirm the Avatar mapping is valid.
8. Open the **Animation** tab, enable **Loop Time** for the Running clip and click **Apply**.
9. Drag the Running clip into the `Character_Animator` Animator Controller to create a Running state.
10. Add a **Bool** parameter named `IsRunning`.

Keep the existing `IsWalking` Bool parameter. Configure these transitions, with **Has Exit Time** disabled and Transition Duration set to approximately `0.1`:

| From | To | Conditions |
|---|---|---|
| Idle | Walking | `IsWalking = true`, `IsRunning = false` |
| Idle | Running | `IsRunning = true` |
| Walking | Idle | `IsWalking = false` |
| Walking | Running | `IsRunning = true` |
| Running | Walking | `IsRunning = false`, `IsWalking = true` |
| Running | Idle | `IsRunning = false`, `IsWalking = false` |

When using the Run version, the script sets `IsWalking` to true only while moving without Shift, and sets `IsRunning` to true while moving with Left Shift or Right Shift.

## 12. Set Up the Character


1. Select `Walking.fbx`.
2. Open the **Animation** tab.
3. Select the Walking clip.
4. Enable **Loop Time**.
5. Click **Apply**.

1. Drag `Character.fbx` into the Scene.
2. Select the character GameObject.
3. In its **Animator** component:
   - Assign `Character_Animator` to Controller.
   - Confirm the Avatar is the one from `Character.fbx`.
   - Turn **Apply Root Motion** off.
4. Press Play and test the Animator by toggling `IsWalking`.

Expected result:
- Idle plays when `IsWalking` is false.
- Walking plays when `IsWalking` is true.

## 13. Set Up the Camera

The character model may include its own camera objects.

1. Expand the character GameObject in the Hierarchy.
2. If a child camera such as `bottom` takes over the Game view, disable that child camera GameObject.
3. Use the scene's **Main Camera** for the exercise.
4. Keep the Main Camera as a separate GameObject in the Hierarchy; do not make it a child of the character.

### 13.1 Add a Third-Person Camera Follow

We will use a small C# script to make the Main Camera smoothly follow the character.

#### Create the camera script

1. In the Project window, open your Scripts folder (or create one under `Assets`).
2. Right-click and select **Create → C# Script**.
3. Name the script `ThirdPersonCamera`.
4. Open it and replace its contents with:

```csharp
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3f, -5f);
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
```

#### Attach and configure the script

1. Select **Main Camera** in the Hierarchy.
2. Click **Add Component** and add `ThirdPersonCamera`.
3. Drag the character GameObject from the Hierarchy into the script's **Target** field.
4. Set the following starting values in the Inspector:

| Setting | Value |
|---|---:|
| Offset X | 0 |
| Offset Y | 3 |
| Offset Z | -5 |
| Smooth Speed | 5 |
| Look-at height | 1.5 (set in the script) |

5. Press Play and move the character using W, A, S and D.
6. Confirm that the camera smoothly follows the character and keeps looking towards its upper body.

#### How it works

- `target` is the character Transform assigned in the Inspector.
- `offset` sets the camera's position relative to the character's position.
- `LateUpdate()` moves the camera after the character's regular Update logic.
- `Vector3.Lerp()` smooths the camera movement.
- `LookAt()` makes the camera look towards a point 1.5 units above the character's position.

**Important:** This is a basic fixed-offset follow camera. It does not include mouse-controlled camera orbit or camera-relative character movement. Adjust the offset and look-at height if your character model has a different scale.

## 14. Add a Character Controller

Before adding the movement script, configure the Character Controller.

1. Select the character GameObject in the Hierarchy.
2. Remove any **Rigidbody** component added during earlier testing.
3. Remove any separate **Capsule Collider** component added during earlier testing.
4. In the Inspector, click **Add Component**.
5. Search for `Character Controller` and add it.

Use these tested starting values:

| Setting | Value |
|---|---:|
| Center Y | 1 |
| Radius | 0.3 |
| Height | 2 |
| Slope Limit | 45 |
| Step Offset | 0.3 |

Make sure the Character Controller is attached to the same GameObject as the Animator and the movement script. These values worked with the character used in this exercise; adjust them if your model has a different scale.

## 15. Add Keyboard Movement — Basic Idle + Walk Version

For the basic version, use the root-level `CharacterMovement.cs` file in this repository. Create a C# script named `CharacterMovement.cs` and attach it to the character GameObject.

Use this script:

```csharp
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public float speed = 2f;
    public float gravity = -9.81f;

    private Animator animator;
    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical);
        bool isMoving = movement.magnitude > 0.1f;

        animator.SetBool("IsWalking", isMoving);

        if (isMoving)
        {
            movement.Normalize();
            transform.rotation = Quaternion.LookRotation(movement);
        }

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = movement * speed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
```

### Keyboard Controls

| Key | Action |
|---|---|
| W | Forward |
| S | Backward |
| A | Left |
| D | Right |

The character turns towards its movement direction and returns to Idle when no movement key is pressed.

Adjust the **Speed** value in the Character Movement component to suit your character and scene.

**Important:** The script uses `GetComponent<CharacterController>()` to retrieve the Character Controller. Make sure the component is attached to the same GameObject.


### Optional: Use the Run Version of CharacterMovement

The repository also contains a separate script at `Run-Version/CharacterMovement.cs`. Use this version instead of the basic script when the lesson includes Running.

1. Copy the Run version script into your Unity project's Scripts folder, keeping the file name `CharacterMovement.cs`.
2. Do not attach the basic and Run versions together. Use only one movement script on the character.
3. The Run script uses the `RunVersion` namespace. This allows the two examples to have the same class name without a duplicate-class conflict.
4. In the Inspector, set Walk Speed (the script's `speed`) to `2` and Run Speed (`runSpeed`) to `4`, or adjust to suit the character.
5. Confirm the Animator has both Bool parameters: `IsWalking` and `IsRunning`.
6. Press Play and test:
   - WASD = Walk
   - Left Shift + WASD or Right Shift + WASD = Run
   - Release Shift while moving = Walk
   - Release all movement keys = Idle

The Run script preserves the same Character Controller movement, rotation and gravity behaviour as the basic script.

## 16. Configure Unity Input Handling

The script uses `Input.GetAxis()` from Unity's legacy Input Manager.

If Unity reports an input handling error:

1. Open **Edit → Project Settings**.
2. Select **Player**.
3. Expand **Other Settings → Configuration**.
4. Set **Active Input Handling** to `Both`.
5. Restart Unity.

## 17. Add an Obstacle and Test Collision

### Add a Cube

1. In the Hierarchy, right-click an empty area.
2. Select **3D Object → Cube**.
3. Rename it `Obstacle_Cube`.
4. Position it in front of the character.
5. Make sure its **Box Collider** is enabled and **Is Trigger** is off.

### Test Collision

1. Press Play.
2. Use W, A, S and D to move the character.
3. Move the character towards the Cube.
4. Confirm that the Character Controller prevents the character from passing through the obstacle.

The Character Controller handles movement collision with the Cube. The Cube's Box Collider must remain enabled.

## 18. Scene Environment

The demonstration scene includes:
- A Plane for the ground.
- A humanoid character.
- A Cube obstacle.
- A Directional Light.
- Character materials and textures.
- A Main Camera with the ThirdPersonCamera follow script.

Make sure the character starts above the ground and the camera shows the character clearly.

## 19. Completion Checklist

- [ ] Downloaded one Mixamo character with skin.
- [ ] Downloaded Idle and Walking animations without skin.
- [ ] Imported all three FBX files.
- [ ] Configured the character Humanoid Avatar.
- [ ] Configured the Idle animation Avatar.
- [ ] Configured the Walking animation Avatar and resolved any bone hierarchy error.
- [ ] Extracted and checked materials and textures.
- [ ] Adjusted lighting if required.
- [ ] Created the Animator Controller.
- [ ] Added Idle and Walking states.
- [ ] Created the `IsWalking` Boolean parameter.
- [ ] Configured both animation transitions.
- [ ] Enabled Walking Loop Time.
- [ ] Tested Idle and Walking animations.
- [ ] (Optional) Imported and configured a Mixamo Running animation.
- [ ] (Optional) Added the Running state and `IsRunning` Bool parameter.
- [ ] (Optional) Configured all six Idle, Walking and Running transitions.
- [ ] (Optional) Tested Shift-based running using the Run version of `CharacterMovement.cs`.
- [ ] Disabled the character's child camera if it took over the Game view.
- [ ] Added the ThirdPersonCamera script to Main Camera.
- [ ] Assigned the character to the camera script's Target field.
- [ ] Tested smooth third-person camera follow.
- [ ] Added a Character Controller with the tested dimensions.
- [ ] Added keyboard movement.
- [ ] Configured Unity Input Handling if required.
- [ ] Added a Cube obstacle.
- [ ] Tested character collision with the Cube.

## 20. Future Enhancements

Possible next exercises:

1. Improve animation speed matching to reduce foot sliding.
2. Add Jump animation.
3. Implement camera-relative movement.
4. Add mouse-controlled camera orbit.
5. Integrate the character into an Industrial Digital Twin scene.

---

**Project:** Unity 3D Custom Character Animation  
**Unity Version:** 6.3 LTS  
**Asset Source:** Adobe Mixamo  
**Learning Level:** Beginner to Intermediate
