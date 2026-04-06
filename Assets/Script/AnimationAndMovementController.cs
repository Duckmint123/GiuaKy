using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationAndMovementController : MonoBehaviour
{
    PlayerInput playerInput;
    Rigidbody2D rb;
    Animator animator;
    ShootingController shootingController;
    int isWalkingHash;
    Vector2 currentMovementInput;
    Vector2 currentMovement;
    bool isMovementPressed;
    bool isFacingRight = true;
    public bool IsFacingRight()
    {
        return isFacingRight;
    }
    void Awake()
    {
        playerInput = new PlayerInput();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        isWalkingHash = Animator.StringToHash("isWalking");
        shootingController = GetComponent<ShootingController>();
        
    }
    void OnMovementInput(InputAction.CallbackContext context)
    {
        currentMovementInput = context.ReadValue<Vector2>();
        Debug.Log(currentMovementInput);
        currentMovement.x = currentMovementInput.x;
        currentMovement.y = currentMovementInput.y;
        isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
    }
    void OnAttackStart (InputAction.CallbackContext context)
    {
        animator.SetBool("isShooting", true);
        shootingController.StartShooting();
    }
    void OnAttackEnd (InputAction.CallbackContext context)
    {
        animator.SetBool("isShooting", false);
        shootingController.StopShooting();
    }
    void HandleMovement()
    {
         rb.linearVelocity = new Vector2(currentMovement.x * 5f, currentMovement.y * 5f);
    }
    void HandleAnimation()
    {
        bool isWalking = animator.GetBool(isWalkingHash);
        if (isMovementPressed && !isWalking)
        {
            animator.SetBool(isWalkingHash, true);
        }
        else if (!isMovementPressed && isWalking)
        {
            animator.SetBool(isWalkingHash, false);
        }
    }
    void HandleRotation()
    {
        if(currentMovement.x>0 && !isFacingRight)
        {
            Flip();
        }
        else if(currentMovement.x<0 && isFacingRight)
        {
            Flip();
        }
    }
    void Flip()
    {
        isFacingRight = !isFacingRight;

    if (isFacingRight)
    {
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    else
    {
        transform.rotation = Quaternion.Euler(0, 180, 0);
    }
    }
    void FixedUpdate()
    {
        HandleMovement();
    }
    void Update()
    {
        HandleAnimation();
        HandleRotation();
    }
    void OnEnable()
    {
        playerInput.CharacterControls.Enable();
        playerInput.CharacterControls.move.canceled += OnMovementInput;
        playerInput.CharacterControls.move.performed += OnMovementInput;
        playerInput.CharacterControls.attack.started += OnAttackStart;
        playerInput.CharacterControls.attack.canceled += OnAttackEnd;
    }
    void OnDisable()
    {
        playerInput.CharacterControls.Disable();
        playerInput.CharacterControls.move.canceled -= OnMovementInput;
        playerInput.CharacterControls.move.performed -= OnMovementInput;
        playerInput.CharacterControls.attack.started -= OnAttackStart;
        playerInput.CharacterControls.attack.canceled -= OnAttackEnd;
    }
}
