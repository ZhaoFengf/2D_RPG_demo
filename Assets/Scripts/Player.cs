using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.XR;

public class Player : Entity
{
    private float xInput;

    [Header("Movement Info")]//移动信息
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField]  float jumpForce = 5f;

    [Header("Attack Info")]//攻击信息
    [SerializeField]private float comboTime = .3f;
    private float comboTimeWindow;
    private bool isAttacking;
    private int comboCounter;

    [Header("Dash Info")]//冲刺信息
    [SerializeField] private float dashSpeed;
    [SerializeField] private float dashDuration;
    private float dashTime;

    [SerializeField] private float dashCooldown;
    private float dashCooldownTimer;

    
    
    
    protected override void Start()
    {
        base.Start();
    }


    protected override void Update()
    {
        base.Update();

        Movement();
        CheckInput();

        dashTime -= Time.deltaTime;
        dashCooldownTimer -= Time.deltaTime;
        comboTimeWindow -= Time.deltaTime;


        FlipContorller();
        AniamtorContorllers();
    }

    public void AttackOver()
    {
        isAttacking = false;
        comboCounter = (comboCounter + 1) % 3;
        
    }

    

    //检测对输入的响应
    private void CheckInput()
    {
        xInput = Input.GetAxis("Horizontal");

        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            StartAttackEvent();
        }

        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            DashAbility();
        }
    }

    private void StartAttackEvent()
    {
        if (!isGrounded)
            return;
        if (comboTimeWindow < 0)
            comboCounter = 0;

        isAttacking = true;
        comboTimeWindow = comboTime;
    }

    private void DashAbility()
    {
        if(dashCooldownTimer < 0 && !isAttacking)
        {
            dashCooldownTimer = dashCooldown;
            dashTime = dashDuration;
        }
    }

    //移动
    private void Movement()
    {
        if (isAttacking)
        {
            rb.velocity = new Vector2(0, 0);
        }
        else if(dashTime > 0)
        {
            rb.velocity = new Vector2(faceDirection * dashSpeed, 0); //将y轴速度设置为0，以保持水平冲刺
        }
        else
        {
            rb.velocity = new Vector2(xInput * moveSpeed, rb.velocity.y);
        }
    }

    //跳跃
    private void Jump()
    {
        if(isGrounded)
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    //动画控制器
    private void AniamtorContorllers()
    {
        bool isMoving = rb.velocity.x != 0;
        anim.SetFloat("yVelocity",rb.velocity.y);
        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isDashing", dashTime > 0);
        anim.SetBool("isAttacking", isAttacking);
        anim.SetInteger("comboCounter", comboCounter);
    }


    //翻转控制器
    private void FlipContorller()
    {
        if (rb.velocity.x > 0 && !facingRight || rb.velocity.x < 0 && facingRight)
        {
            Flip();
        }
    }

    
}
