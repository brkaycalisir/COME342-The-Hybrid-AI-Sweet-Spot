using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public InputSystem_Actions actions;

    public float speed = 5f;

    public float jumpForce = 12f;

    public Transform groundCheckTransform;
    public float groundCheckRadius;

    public LayerMask groundLayer;

    bool isGrounded;

    float move;

    Rigidbody2D rb;

    private void Awake()
    {
        actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Move.performed += Movement;
        actions.Player.Jump.performed += Jumping;

        actions.Player.Move.canceled += Movement;
        actions.Player.Jump.canceled += Jumping;
    }

    private void OnDisable()
    {
        actions.Player.Disable();
        actions.Player.Move.performed -= Movement;
        actions.Player.Jump.performed -= Jumping;
    }

    void Movement(InputAction.CallbackContext ctx)
    {
        move =ctx.ReadValue<Vector2>().x;
    }
    
    void Jumping(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            if(isGrounded==true)
            {
                rb.linearVelocityY = jumpForce;
            }
            
        }
       
    }


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckTransform.position, groundCheckRadius, groundLayer);
        rb.linearVelocityX = move * speed;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheckTransform.position, groundCheckRadius);
    }

}
