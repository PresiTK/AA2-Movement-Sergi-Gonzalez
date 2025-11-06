using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class FirstPersonMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jump = 5f;

    [SerializeField] private float groundDistance = 1.1f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;
    private bool canJump = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    private void Update()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundDistance, groundLayer);
        Debug.DrawRay(transform.position, Vector3.down * groundDistance, isGrounded ? Color.green : Color.red);

        if (isGrounded)
            canJump = true;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && canJump && isGrounded)
        {
            rb.AddForce(Vector3.up * jump, ForceMode.Impulse);
            canJump = false;
        }
    }

    private void FixedUpdate()
    {
        if (Keyboard.current == null) return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.wKey.isPressed) vertical += 1f;
        if (Keyboard.current.sKey.isPressed) vertical -= 1f;
        if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.dKey.isPressed) horizontal += 1f;

        Vector3 direction = (transform.forward * vertical + transform.right * horizontal).normalized;
        if (direction == Vector3.zero)
        {

        }
        else { 

            float speedMulti = 1f;

            if (vertical > 0f)
                speedMulti = 1f;          
            else if (vertical < 0f)
                speedMulti = 0.5f;       
            else if (horizontal != 0f)
                speedMulti = 0.75f;       

            bool isSprinting = false;
            if (isGrounded && Keyboard.current.leftShiftKey.isPressed && vertical > 0f)
            {
                speedMulti *= 2f; 
                isSprinting = true;
            }

            if (!isGrounded)
            {
                speedMulti *= 0.5f;
            }

            float finalSpeed = speed * speedMulti;

            Vector3 firstVelocity = direction * finalSpeed;
            Vector3 finalVelocity = rb.linearVelocity;

            Vector3 velocityChange = firstVelocity - new Vector3(finalVelocity.x, 0f, finalVelocity.z);
            rb.AddForce(velocityChange, ForceMode.VelocityChange);
        }
    }
}
