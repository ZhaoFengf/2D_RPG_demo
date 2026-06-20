using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeleton : Entity
{
    private bool isAttacking;
    [Header("Moving Info")]
    [SerializeField] private float moveSpeed;

    [Header("Player Dection")]
    [SerializeField] private float playerCheckDistance;
    [SerializeField] private LayerMask whatIsPlayer;
    private RaycastHit2D isPlayerDetcted;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        if (isPlayerDetcted)
        {
            if(isPlayerDetcted.distance > 1)
            {
                rb.velocity = new Vector2(moveSpeed * faceDirection * 1.5f, rb.velocity.y);
                isAttacking = false;
                Debug.Log("Player Detected");
            }
            else
            {
                isAttacking = true;
                Debug.Log("Attacking");
            }
        }
        else
        {
            Movement();
        }

        if (!isGrounded || isWallDetcted)
            Flip();
  
    }

    private void Movement()
    {
        if (!isAttacking)
        {
            rb.velocity = new Vector2(moveSpeed * faceDirection, rb.velocity.y);
        }
    }

    protected override void CollisionChecks()
    {
        base.CollisionChecks();
        isPlayerDetcted = Physics2D.Raycast(transform.position, Vector2.right, playerCheckDistance * faceDirection, whatIsPlayer);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + playerCheckDistance *faceDirection, transform.position.y));
    }
}
