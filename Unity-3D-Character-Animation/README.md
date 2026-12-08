# Unity 3D – Custom Character Animation

A hands-on Unity 3D exercise demonstrating custom humanoid character animation, Animator Controllers, keyboard-based movement and a simple third-person camera.

## Project Overview

In this exercise, we import a custom 3D character from Mixamo and configure Idle and Walking animations in Unity 6.3 LTS.

<img width="955" height="555" alt="image" src="https://github.com/user-attachments/assets/a06db632-778e-4a7c-8beb-000e291883cd" />

### Features

- Custom humanoid character import
- Humanoid Avatar configuration
- Idle and Walking animations
- Animator Controller with Boolean transitions
- W, A, S and D keyboard movement
- Character rotation based on movement
- Character Controller collision handling
- Smooth third-person camera follow
- Basic lighting and environment setup

## Technologies

- Unity 6.3 LTS
- Adobe Mixamo
- C#
- Unity Animator
- Character Controller

## Project Setup

1. Create a new Unity 3D project.
2. Import the custom humanoid character FBX files.
3. Configure the Idle and Walking animations as Humanoid.
4. Set up the Animator Controller with Idle and Walking states.
5. Configure the `IsWalking` Boolean parameter and transitions.
6. Attach the `CharacterMovement.cs` script to the character.
7. Add a Character Controller to the character. A sample setup used Height = 2, Center Y = 1 and Radius = 0.3; adjust these values to fit your model.
8. Configure Active Input Handling as Both if using the legacy Input Manager.

## Third-Person Camera Setup

1. Create or select the Main Camera.
2. Make sure the Main Camera is not a child of the character.
3. Add the `ThirdPersonCamera.cs` script to the Main Camera.
4. Drag the character GameObject into the script's Target field.
5. Start with Offset = (0, 3, -5).
6. Set Smooth Speed = 5.
7. Press Play and test the movement.

The camera uses `LateUpdate()` to follow the character smoothly after its movement has been processed. The camera looks toward a point 1.5 units above the character's position.

### Camera Script Settings

| Setting | Starting value |
|---|---:|
| Offset X | 0 |
| Offset Y | 3 |
| Offset Z | -5 |
| Smooth Speed | 5 |
| Look-at height | 1.5 |

Adjust the offset and smooth speed to suit your character and scene.

## Controls

| Key | Action |
|---|---|
| W | Forward |
| S | Backward |
| A | Left |
| D | Right |

The character returns to Idle when movement stops.

## Learning Outcomes

- Importing custom 3D characters
- Working with Humanoid Avatars
- Configuring animation clips
- Creating Animator Controllers
- Implementing keyboard-based character movement
- Using Character Controller for collision handling
- Creating a simple third-person camera follow

## Notes

This is an introductory character animation and movement exercise. The camera follows the character using a fixed offset; camera orbit controls and camera-relative movement are not included.
