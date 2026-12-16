using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 5;
    [SerializeField] private float acceleration = 5;
    [SerializeField] private float jumpPower = 3;
    
    [SerializeField]private Vector2 desiredMovement;
    private bool onGround;
    private bool isJumping;

    private void OnEnable()
    {
        move.action.performed += Move;
        move.action.canceled += Move;
        jump.action.performed += Jump;
    }

    private void OnDisable()
    {
        move.action.performed -= Move;
        move.action.canceled -= Move;
        jump.action.performed -= Jump;
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (onGround)
        {
         body.AddForce(Vector2.up * jumpPower * body.mass, ForceMode2D.Impulse);
         onGround = false;
            isJumping = true;
            animator.Play("jumping", -1);
            animator.SetBool("Jumping", true);
        }
    }
    private void Move(InputAction.CallbackContext context)
    {
        desiredMovement = context.ReadValue<Vector2>() * speed;
    }

    private void FixedUpdate()
    {
        Vector2 difference = desiredMovement - body.linearVelocity;
        difference.y = 0;
        body.AddForce(difference * acceleration * body.mass);

        if (desiredMovement.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            animator.Play("Walk", -1);
        }


        if (desiredMovement.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
            animator.Play("Walk", -1);
        }

        if (desiredMovement.x == 0)
        {
            animator.Play("Idle", -1);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Ground"))
        {
            onGround = true;
            isJumping = false;
            animator.SetBool("Jumping", false);
        }
    }
}
