using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    public float jumpForce;

    private Rigidbody2D rb2d;
    public bool isFacingRight;
    private float horizontal;
    public GameObject GroundCheck;

    public LayerMask GroundLayer;

    public Vector2 desiredVelocity;

    public void Start()
    {
        rb2d = gameObject.GetComponent<Rigidbody2D>();
    }

    

    public void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        Flip();

        if (Input.GetButtonDown("Jump") && IsGrounded() || Input.GetKeyDown(KeyCode.W) && IsGrounded())
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, jumpForce);
        }

        if (Input.GetButtonUp("Jump") && rb2d.velocity.y > 0 || Input.GetKeyUp(KeyCode.W) && rb2d.velocity.y > 0)
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, rb2d.velocity.y * 0.5f);
        }
    }

    public void FixedUpdate()
    {
        /*
        if (Input.GetAxis("Horizontal") != 0)
        {
            float movehor = Input.GetAxis("Horizontal") * speed;
            rb2d.velocity = new Vector3(movehor, rb2d.velocity.y);
        }        
        */

        //thanks carson
        speed = Mathf.Max(rb2d.velocity.magnitude, 7);//momentum conservtion
        float accel = 100; //acceleration rate
        float moveDir = Input.GetAxis("Horizontal");

        desiredVelocity = Vector2.MoveTowards(desiredVelocity, new Vector2(moveDir * 10, rb2d.velocity.y), Time.deltaTime * accel);
        rb2d.velocity = desiredVelocity;
    }

    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            transform.Rotate(0f, 180f, 0f);
        }
    }

    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(GroundCheck.transform.position, 0.1f, GroundLayer);
    }
}
