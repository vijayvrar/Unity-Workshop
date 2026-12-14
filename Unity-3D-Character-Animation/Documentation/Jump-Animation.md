# Unity 3D – Jump Animation

This guide extends the Run Version of the Unity 3D character animation exercise by adding a Standing Jump animation and keyboard-triggered jump movement.

## 1. Prepare the Jump Animation in Mixamo

1. Open [Adobe Mixamo](https://www.mixamo.com/) and select the same humanoid character used for Idle, Walking and Running.
2. Search for **Standing Jump** and preview the animation.
3. Download the animation using the same character and skeleton. Choose **Without Skin** when reusing the character already imported into Unity.
4. Import the downloaded FBX into the Unity project.

## 2. Configure the Animation FBX

1. Select the imported Standing Jump FBX in the Project window.
2. In the **Rig** tab, set **Animation Type** to **Humanoid**.
3. Set **Avatar Definition** to **Copy From Other Avatar** and select the Avatar from the existing character model.
4. Click **Apply**.
5. In the **Animation** tab, select the Standing Jump clip, disable **Loop Time**, and click **Apply**.

## 3. Add the Jump State and Parameter

1. Open the existing `Character_Animator.controller`.
2. Drag the Standing Jump animation clip into the Animator graph to create a state.
3. Rename the state to `jump`.
4. In the Parameters panel, click **+** and add a **Trigger** named exactly `Jump`.

The controller should retain the existing `Idle`, `walking` and `running` states and the `IsWalking` and `IsRunning` Boolean parameters.

## 4. Configure Animator Transitions

Create these transitions:

### Idle → Jump
- Disable **Has Exit Time**.
- Set **Transition Duration** to approximately `0.05`.
- Add the condition `Jump` (Trigger).

### Walking → Jump
- Disable **Has Exit Time**.
- Set **Transition Duration** to approximately `0.05`.
- Add the condition `Jump` (Trigger).

### Running → Jump
- Disable **Has Exit Time**.
- Set **Transition Duration** to approximately `0.05`.
- Add the condition `Jump` (Trigger).

### Jump → Idle
- Enable **Has Exit Time**.
- Leave the Conditions list empty.
- Set **Transition Duration** to approximately `0.1`.
- Use an Exit Time near `0.9`, then adjust if needed to match the end of the clip.

For this setup, use explicit transitions from Idle, Walking and Running to Jump rather than an Any State → Jump transition.

## 5. Update the Run Version Movement Script

Use the updated script at [`Run-Version/CharacterMovement.cs`](../Run-Version/CharacterMovement.cs). It retains the existing movement, rotation, walking and running behaviour and adds a jump trigger and vertical jump velocity.

The `jumpHeight` value controls the initial upward speed. The `Jump` Animator Trigger starts the visual clip, while the Character Controller and gravity provide the physical jump movement.

The `hasJumped` flag prevents another jump trigger until the controller reports that the character is grounded again.

## 6. Test the Character

1. Press Play and test a jump while standing still.
2. Test jumping while walking.
3. Test jumping while running.
4. Confirm that holding Spacebar does not trigger repeated jumps while airborne.
5. Confirm that the character lands and can walk or run again.

## Controls

| Key | Action |
|---|---|
| W, A, S, D | Move |
| Left Shift / Right Shift + movement | Run |
| Spacebar | Jump |

## Troubleshooting

- **Jump animation does not play:** Confirm the Animator Trigger is named exactly `Jump` and each locomotion-to-Jump transition uses this Trigger.
- **Animation repeats:** Confirm Loop Time is disabled on the Standing Jump clip. Inspect the Animator transitions and make sure no extra transition re-enters Jump.
- **Character does not move upward:** Confirm the Character Controller is attached and `jumpHeight` is greater than zero.
- **Input is not detected:** This script uses the legacy Input Manager (`Input.GetAxis` and `Input.GetButtonDown`). Set **Active Input Handling** to **Both** or **Input Manager (Old)** under Edit → Project Settings → Player → Other Settings → Configuration, then restart Unity if prompted.

## Learning Outcome

By completing this extension, you will have added a Mixamo Standing Jump animation, configured Animator parameters and transitions, and implemented a single jump using Unity's Character Controller.