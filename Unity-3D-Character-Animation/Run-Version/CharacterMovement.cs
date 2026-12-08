using UnityEngine;

namespace RunVersion
{
    public class CharacterMovement : MonoBehaviour
    {
        public float speed = 2f;
        public float runSpeed = 4f;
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

            if (controller.isGrounded && verticalVelocity < 0)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;

            float currentSpeed = isRunning ? runSpeed : speed;

            Vector3 velocity = movement * currentSpeed;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }
    }
}
