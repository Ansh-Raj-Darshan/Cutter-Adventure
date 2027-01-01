using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movement Settings")]
    [SerializeField] private float movespeed = 6f;
    [SerializeField] private float jump_force = 5f;

    [Header("Ground Deteaction Settings")]
    [SerializeField] private Transform ground_check;
    [SerializeField] private float grondcheckRadius = 0.4f;
    [SerializeField] private LayerMask groundLayer;
    [Header("References")]
    public GameObject playerBody;
    [SerializeField] private GravityManipulation gravityManipulation;
    [SerializeField] private CutterController cutterController;
    private float facingDirection = 1f;

    public float body_ratio;

    bool isGrounded;
    private Rigidbody2D rb;

    private float moveInput;
    private int jumpCount = 0;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        body_ratio = playerBody.transform.localScale.y;

        if(cutterController == null)
        {
            cutterController = FindAnyObjectByType<CutterController>(); //if the dumb developer forgot to put the ref. :(
        }
    }

    void Update()
    {
        FlipBody(moveInput);
        moveInput = Input.GetAxisRaw("Horizontal");
        CheckGround();
        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }
    }
    void FixedUpdate()
    {
        float horizontalInput = moveInput * (gravityManipulation.IsGravityFlipped ? -1f : 1f);
        rb.linearVelocity = new Vector2(horizontalInput * movespeed, rb.linearVelocity.y);
    }
    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(ground_check.position, grondcheckRadius, groundLayer);
        if (isGrounded )
            {
                jumpCount = 0;
            }
    }
    void Jump()
    {
        if(jumpCount == 0  & isGrounded)
        {
            jumpCount = 1;
        }

        else if(jumpCount == 1)
        {
            jumpCount = 2;
        }

        else
        {
            Debug.Log("No jump left baby");
        }

        float direction = gravityManipulation.IsGravityFlipped ? -1 : 1;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x , direction * jump_force);

    }
    public void FlipBody(float inputside)
    {
        float Yscacle = gravityManipulation.IsGravityFlipped? -body_ratio : body_ratio;
        
        if (inputside > 0)
        {
            playerBody.transform.localScale = new Vector3(gravityManipulation.IsGravityFlipped? -body_ratio : body_ratio, Yscacle, body_ratio);
            cutterController.SetFacingDirection(true);
        }
        else if (inputside < 0)
        {
            playerBody.transform.localScale = new Vector3(gravityManipulation.IsGravityFlipped? body_ratio : -body_ratio, Yscacle, body_ratio);
            cutterController.SetFacingDirection(false);
        }

    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(ground_check.position, grondcheckRadius);
    }
}
