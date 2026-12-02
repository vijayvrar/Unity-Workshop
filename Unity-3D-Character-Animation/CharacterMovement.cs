
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public float speed = 0.8f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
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

            transform.position += movement * speed * Time.deltaTime;

            transform.rotation = Quaternion.LookRotation(movement);
        }
    }
}
