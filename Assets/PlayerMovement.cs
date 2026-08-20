using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float vertical1;
    private float horizontal;
    private float speed = 8f;
    private bool isFacingRight = true;
    private bool isFacingUp = true;
    public Animator animator;

    [SerializeField] private Rigidbody2D rb;

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical1 = Input.GetAxisRaw("Vertical");

        Flip();
        SetAnimation(horizontal);
    }

    private void FixedUpdate()
    {
        Vector2 moveDirection = new Vector2(horizontal, vertical1);

        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        rb.velocity = moveDirection * speed;
    }

    private void Flip()
    {
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }

        if (isFacingUp && horizontal < 0f || !isFacingUp && horizontal > 0f)
        {
            isFacingUp = !isFacingUp;
            Vector3 localScale = transform.localScale;
            localScale.y *= -1f;
            transform.localScale = localScale;
        }
    }

    private void SetAnimation(float moveInput)
    {
        if (moveInput == 0)
        {
            animator.Play("Idle");
        }
        else
        {
            animator.Play("Walking");
        }
    }
}
