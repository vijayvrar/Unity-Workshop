# Unity 3D – Character Movement with Run and Jump

This version extends the Run Version by adding a Standing Jump animation and keyboard-triggered jump movement. It includes Idle, Walking, Running and Jumping using a Humanoid character, Animator Controller and Character Controller.

## Features

- Idle, Walking and Running animations
- Shift-key running control
- Standing Jump animation triggered with Spacebar
- Animator parameters: `IsWalking`, `IsRunning` and `Jump`
- Character rotation based on movement direction
- Character Controller movement and gravity
- Single jump; another jump is available after landing

## 1. Prepare the Standing Jump Animation

1. Open [Adobe Mixamo](https://www.mixamo.com/) and select the same humanoid character used for Idle, Walking and Running.
2. Search for **Standing Jump** and preview the animation.
3. Download the animation using the same character and skeleton. Choose **Without Skin** when reusing the character already imported into Unity.
4. Import the downloaded FBX into Unity.

## 2. Configure the Jump FBX

1. Select the Standing Jump FBX in the Project window.
2. In the **Rig** tab, set **Animation Type** to **Humanoid**.
3. Set **Avatar Definition** to **Copy From Other Avatar**.
4. Select the Avatar from the existing character model and click **Apply**.
5. In the **Animation** tab, select the Standing Jump clip, disable **Loop Time**, and click **Apply**.

## 3. Configure the Animator Controller

Keep the existing `Idle`, `walking` and `running` states and the Boolean parameters `IsWalking` and `IsRunning`.

1. Drag the Standing Jump animation clip into the Animator graph.
2. Rename the new state to `jump`.
3. Add a **Trigger** parameter named exactly `Jump`.

### Locomotion → Jump transitions

Create transitions from **Idle → Jump**, **Walking → Jump** and **Running → Jump**. For each transition:

- Disable **Has Exit Time**.
- Set **Transition Duration** to approximately `0.05`.
- Add the `Jump` Trigger as the condition.

### Jump → Idle transition

- Enable **Has Exit Time**.
- Leave the Conditions list empty.
- Set **Transition Duration** to approximately `0.1`.
- Use an Exit Time near `0.9`, adjusting it if needed to match the end of the clip.

Use the explicit transitions from Idle, Walking and Running to Jump for this setup rather than an Any State → Jump transition.

## 4. Add the Movement Script

Attach this folder's `CharacterMovement.cs` to the character. Make sure the character also has an **Animator** and a **Character Controller** component.

```csharp
using UnityEngine;

namespace JumpVersion
{
    public class CharacterMovement : MonoBehaviour
    {
        public float speed = 2f;
        public float runSpeed = 4f;
        public float jumpHeight = 2f;
        public float gravity = -9.81f;

        private Animator animator;
        private CharacterController controller;
        private float verticalVelocity;
        private bool hasJumped;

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

            bool isRunning = isMoving &&
                (Input.GetKey(KeyCode.LeftShift) ||
                 Input.GetKey(KeyCode.RightShift));

            animator.SetBool("IsWalking", isMoving && !isRunning);
            animator.SetBool("IsRunning", isRunning);

            if (isMoving)
            {
                movement.Normalize();
                transform.rotation = Quaternion.LookRotation(movement);
            }

            bool isGrounded = controller.isGrounded;

            if (isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
                hasJumped = false;
            }

            if (isGrounded &&
                !hasJumped &&
                Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );

                animator.SetTrigger("Jump");
                hasJumped = true;
            }

            verticalVelocity += gravity * Time.deltaTime;

            float currentSpeed = isRunning ? runSpeed : speed;

            Vector3 velocity = movement * currentSpeed;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }
    }
}

```

## 5. Controls

| Key | Action |
|---|---|
| W, A, S, D | Move |
| Left Shift / Right Shift + movement | Run |
| Spacebar | Jump |

## 6. Test

1. Press Play and jump while standing still.
2. Test jumping while walking.
3. Test jumping while running.
4. Confirm holding Spacebar does not trigger repeated jumps while airborne.
5. Confirm the character lands and can walk or run again.

## Inspector Starting Values

| Setting | Starting value |
|---|---:|
| Walk Speed | 2 |
| Run Speed | 4 |
| Jump Height | 2 |
| Gravity | -9.81 |

Adjust these values to suit the character and scene.

## Troubleshooting

- **Jump animation does not play:** Confirm the Animator Trigger is named exactly `Jump` and each locomotion-to-Jump transition uses this Trigger.
- **Animation repeats:** Confirm Loop Time is disabled on the Standing Jump clip. Inspect the Animator transitions for any extra transition that re-enters Jump.
- **Character does not move upward:** Confirm the Character Controller is attached and `jumpHeight` is greater than zero.
- **Input is not detected:** This script uses the legacy Input Manager (`Input.GetAxis` and `Input.GetButtonDown`). Set **Active Input Handling** to **Both** or **Input Manager (Old)** under Edit → Project Settings → Player → Other Settings → Configuration, then restart Unity if prompted.

## Important

Use only one CharacterMovement script on the character at a time. This Jump Version script includes the Run functionality, so remove or disable the Basic and Run Version scripts before attaching this one. The class uses the `JumpVersion` namespace to keep it distinct from the other versions.