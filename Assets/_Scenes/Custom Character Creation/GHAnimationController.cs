using System;
using UnityEngine;

public class GrasshopperController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private LayerMask groundlayer;

    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 2.5f;
    [SerializeField] private float reverseSpeed = 2.5f;
    [SerializeField] private float turnSpeed = 120f;
    [SerializeField] private float jumpHeight = 6f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundCheckDistance = 0.3f;

    private float verticalVelocity;
    private bool grounded;

    private void Awake()
    {
        if (animator == null)    
            animator = GetComponentInChildren<Animator>();
        if (characterController == null)    
            characterController = GetComponentInChildren<CharacterController>();
    }

    private void Update()
    {
        CheckGround();
        HandleMovement();
        HandleJump();
        HandleAttack();
    }

    private void CheckGround()
    {
        grounded = characterController.isGrounded;
        animator.SetBool("Grounded", grounded);

        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
    }

    private void HandleMovement()
    {
        float movementInput = 0f;
        bool shiftPressed = false;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            forwardSpeed = 5f;
            shiftPressed = true;
        }
        else
            forwardSpeed = 2.5f;

        if (Input.GetKey(KeyCode.W))
            movementInput = 1f;
        else if (Input.GetKey(KeyCode.S))
            movementInput = -1f;
        
        float turnInput = 0f;
        if (Input.GetKey(KeyCode.D))
            turnInput = 1f;
        else if (Input.GetKey(KeyCode.A))
            turnInput = -1f;

        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime);

        float speed =
            movementInput >= 0f ? forwardSpeed : reverseSpeed;

        characterController.Move(transform.forward * movementInput * speed * Time.deltaTime);

        float animationSpeed = shiftPressed ? Mathf.Abs(movementInput) : Mathf.Min(Mathf.Abs(movementInput), 0.5f);
        animator.SetFloat("Speed", animationSpeed, 0.1f, Time.deltaTime);
    }


    private void HandleJump()
    {
        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump");
        }

        verticalVelocity += gravity * Time.deltaTime;

        characterController.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    private void HandleAttack()
    {
        if (Input.GetKeyDown(KeyCode.E))
            animator.SetTrigger("Attack");
    }
}