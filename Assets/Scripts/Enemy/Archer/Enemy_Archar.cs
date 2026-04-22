using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Archar : Enemy
{
    [Header("Archer specific info")]
    [SerializeField] private GameObject arrowPrefab;    // 箭头预制体
    [SerializeField] private float arrowSpeed;          // 箭头速度
    [SerializeField] private float arrowDamage;         // 箭头伤害

    public Vector2 jumpVelocity;        // 跳跃速度
    public float jumpCooldown;          // 跳跃冷却时间
    public float safeDistance;          // 安全距离
    [HideInInspector] public float lastTimeJumped;  // 上次跳跃时间戳

    [Header("Additional collosion check")]
    [SerializeField] private Transform groundBehindCheck;   // 后方地面检测点
    [SerializeField] private Vector2 groundBehindCheckSize; // 后方地面检测范围

    #region States
    public ArcherIdleState idleState { get; private set; }
    public ArcherMoveState moveState { get; private set; }
    public ArcherBattleState battleState { get; private set; }
    public ArcherAttackState attackState { get; private set; }
    public ArcherStunnedState stunnedState { get; private set; }
    public ArcherDeadState deadState { get; private set; }
    public ArcherJumpState jumpState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();

        idleState = new ArcherIdleState(this, stateMachine, "Idle", this);
        moveState = new ArcherMoveState(this, stateMachine, "Move", this);
        battleState = new ArcherBattleState(this, stateMachine, "Idle", this);
        attackState = new ArcherAttackState(this, stateMachine, "Attack", this);
        stunnedState = new ArcherStunnedState(this, stateMachine, "Stunned", this);
        deadState = new ArcherDeadState(this, stateMachine, "Idle", this);
        jumpState = new ArcherJumpState(this, stateMachine, "Jump", this);
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }

    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            stateMachine.ChangeState(stunnedState);
            return true;
        }

        return false;
    }

    // 弓箭手死亡
    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }

    // 动画特殊攻击触发器(射出箭头)
    public override void AnimationSpecialAttackTrigger()
    {
        GameObject newArrow = Instantiate(arrowPrefab, attackCheck.position, transform.rotation);   // 实例化弓箭预制体（生成位置为攻击检测点，旋转与自身一致）

        newArrow.GetComponent<Arrow_Controller>().SetupArrow(arrowSpeed * facingDir, stats);        // 初始化弓箭
    }

    // 检测后方是否有地面（盒型检测）
    public bool GroundBehind() => Physics2D.BoxCast(groundBehindCheck.position, groundBehindCheckSize, 0, Vector2.zero, 0, whatIsGround);

    // 检测后方是否有墙（射线检测，距离+2扩大检测范围）
    public bool WallBehind() => Physics2D.Raycast(wallCheck.position, Vector2.right * -facingDir, wallCheckDistance + 2, whatIsGround);

    // 绘制Gizmos（场景视图可视化）
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.DrawWireCube(groundBehindCheck.position, groundBehindCheckSize);
    }
}
