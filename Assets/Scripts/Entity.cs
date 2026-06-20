using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//将一些实体共有的属性和方法抽象出来，方便其他实体继承
public class Entity : MonoBehaviour
{
    protected int faceDirection = 1;
    protected bool facingRight = true;

    protected Animator anim;
    protected Rigidbody2D rb;

    [Header("Collision Info")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance;
    [SerializeField] protected LayerMask whatIsGroud;

    [Space]
    [SerializeField] protected Transform wallChecks;
    [SerializeField] protected float wallCheckDistance;


    protected bool isGrounded;
    protected bool isWallDetcted;

    protected virtual void Start()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if(wallChecks == null)
            wallChecks = transform;
    }

    protected virtual void Update()
    {
        CollisionChecks();
    }

    //检测地面
    protected virtual void CollisionChecks()
    {
        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGroud);
        isWallDetcted = Physics2D.Raycast(wallChecks.position, Vector2.right * faceDirection, wallCheckDistance, whatIsGroud);
    }

    //翻转角色
    protected virtual void Flip()
    {
        faceDirection *= -1;
        facingRight = !facingRight;
        transform.Rotate(0f, 180f, 0f);
    }

    //绘制工具
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance));
        Gizmos.DrawLine(wallChecks.position, new Vector3(wallChecks.position.x + wallCheckDistance * faceDirection, wallChecks.position.y));
    }
}
