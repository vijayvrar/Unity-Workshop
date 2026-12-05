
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
