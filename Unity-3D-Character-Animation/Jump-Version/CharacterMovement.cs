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
