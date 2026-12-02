# Unity 3D Custom Character Animation – Step-by-Step Guide

## 1. Introduction

In this exercise, we create a basic animated 3D character using Unity 6.3 LTS and Adobe Mixamo.

We will configure two animations:

- Idle
- Walking

We will then connect them using an Animator Controller and implement keyboard-based movement using C#.

## 2. Download Character Animations

1. Visit [Adobe Mixamo](https://www.mixamo.com/).
2. Select a humanoid character.
3. Download the character with skin using FBX format.
4. Download the Idle animation with skin.
5. Download the Walking animation with skin.

For this exercise, we use two FBX files:

- Idle.fbx
- Walking.fbx

## 3. Import Assets into Unity

1. Open your Unity 3D project.
2. Navigate to `Assets/Models/Character_Animation`.
3. Import both FBX files.
4. Verify that both models appear in the Project window.

## 4. Configure the Idle Avatar

1. Select `Idle.fbx`.
2. Open the Rig tab in Inspector.
3. Set Animation Type to Humanoid.
4. Set Avatar Definition to Create From This Model.
5. Click Apply.
6. Verify the Humanoid Avatar mapping.

## 5. Configure the Walking Avatar

1. Select `Walking.fbx`.
2. Open the Rig tab.
3. Set Animation Type to Humanoid.
4. Set Avatar Definition to Copy From Other Avatar.
5. Select the Idle Avatar as the source.
6. Click Apply.

Both animations now use the same Humanoid Avatar.

## 6. Extract Materials and Textures

If the character appears without its intended textures:

1. Select the FBX asset.
2. Open the Materials tab.
3. Extract Textures.
4. Extract Materials.
5. Check the material assignments in the Skinned Mesh Renderer.

The character materials should be assigned correctly.

## 7. Create the Animator Controller

1. In the Project window, right-click an empty area.
2. Select Create → Animator Controller.
3. Name it `VIT_Character_Controller`.
4. Double-click the controller to open the Animator window.
5. Drag the Idle and Walking animation clips into the Animator window.
6. Set Idle as the default state.

## 8. Create Animator Parameters

1. Open the Parameters tab in the Animator window.
2. Click the + button.
3. Select Bool.
4. Name the parameter `IsWalking`.

## 9. Configure Animation Transitions

### Idle to Walking

1. Right-click Idle.
2. Select Make Transition.
3. Click Walking.
4. Select the transition arrow.
5. Disable Has Exit Time.
6. Add the condition `IsWalking = true`.

### Walking to Idle

1. Right-click Walking.
2. Select Make Transition.
3. Click Idle.
4. Select the transition arrow.
5. Disable Has Exit Time.
6. Add the condition `IsWalking = false`.

## 10. Configure Animation Looping

1. Select the Walking FBX asset.
2. Open the Animation tab.
3. Select the Walking clip.
4. Enable Loop Time.
5. Apply the changes.

## 11. Test Animations

1. Drag the character into the Scene.
2. Select the character.
3. Add an Animator component if one is not already present.
4. Assign `VIT_Character_Controller`.
5. Disable Apply Root Motion.
6. Press Play.
7. Open the Animator window.
8. Toggle `IsWalking` to test the animation transitions.

Expected result:

- Idle plays when IsWalking is false.
- Walking plays when IsWalking is true.

## 12. Implement Keyboard Movement

Create a C# script named `CharacterMovement.cs`.

Attach it to the character GameObject.

The script reads keyboard input using Unity's legacy Input Manager and updates the Animator Boolean parameter.

See `Assets/Scripts/CharacterMovement.cs` for the complete implementation.

### Keyboard Controls

| Key | Action |
|---|---|
| W | Forward |
| S | Backward |
| A | Left |
| D | Right |

The character rotates towards its movement direction and returns to Idle when no movement key is pressed.

## 13. Configure Unity Input Handling

The movement script uses `Input.GetAxis()`.

If Unity reports an InvalidOperationException related to input handling:

1. Open Edit → Project Settings.
2. Select Player.
3. Expand Other Settings → Configuration.
4. Set Active Input Handling to Both.
5. Restart Unity.

## 14. Adjust Character Movement Speed

The movement speed is controlled by the `speed` variable in CharacterMovement.cs.

For our demonstration, we used:

`speed = 0.8f`

Adjust this value to better match the walking animation and reduce visible foot sliding.

## 15. Scene Environment

Our demonstration scene includes:

- A Plane for the ground.
- A Cube as a visual obstacle.
- A Directional Light.
- A custom ground material.
- A humanoid character.

The Directional Light and Environment Lighting settings can be adjusted to improve character visibility.

## 16. Known Limitations

The current exercise focuses on basic character animation and movement.

The following features are not implemented:

- Collision detection with obstacles.
- Camera-relative movement.
- Jumping and running.
- Advanced animation blending.
- Third-person camera follow.

The current movement script uses direct Transform movement, so the character can pass through objects.

## 17. Completion Checklist

- [ ] Imported custom humanoid character.
- [ ] Configured Idle Humanoid Avatar.
- [ ] Reused Idle Avatar for Walking.
- [ ] Extracted and assigned materials.
- [ ] Created Animator Controller.
- [ ] Added Idle and Walking states.
- [ ] Created IsWalking Boolean parameter.
- [ ] Configured animation transitions.
- [ ] Enabled Walking Loop Time.
- [ ] Tested animation transitions.
- [ ] Implemented W, A, S and D movement.
- [ ] Tested character rotation and Idle behaviour.

## 18. Future Enhancements

Possible next exercises:

1. Add a Character Controller for collision detection.
2. Implement camera-relative movement.
3. Add Run and Jump animations.
4. Create a third-person camera.
5. Integrate the character into an Industrial Digital Twin scene.

---

**Project:** Unity 3D Custom Character Animation  
**Unity Version:** 6.3 LTS  
**Asset Source:** Adobe Mixamo  
**Learning Level:** Beginner to Intermediate
