# Unity 3D – Custom Character Animation

A hands-on Unity 3D exercise demonstrating custom humanoid character animation, Animator Controllers and keyboard-based movement.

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
- Basic lighting and environment setup

## Technologies

- Unity 6.3 LTS
- Adobe Mixamo
- C#
- Unity Animator
- Universal Render Pipeline (URP)

## Project Setup

1. Create a new Unity 3D project.
2. Import the custom humanoid character FBX files.
3. Configure the Idle and Walking animations as Humanoid.
4. Reuse the Idle Avatar for the Walking animation.
5. Create an Animator Controller.
6. Add Idle and Walking states.
7. Configure the `IsWalking` Boolean parameter and transitions.
8. Attach the `CharacterMovement.cs` script to the character.
9. Configure Active Input Handling as Both if using the legacy Input Manager.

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
- Implementing animation transitions
- Writing basic character movement scripts

## Notes

This is an introductory animation exercise. Collision detection, camera-relative movement, jumping and advanced animation blending are not included in the current implementation.
