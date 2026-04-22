using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    [Header("Attack details")]
    public Vector2[] attackMovement; // 普攻各段的位移数组
    public float counterAttackDuration = .2f; //反击持续时间


    public bool isBusy { get; private set; } // 玩家是否忙碌（如攻击硬直）

    [Header("Move info")] //移动参数
    public float moveSpeed = 8f; //移动速度
    public float jumpForce; //跳跃高度
    public float swordReturnImpact; //剑的回击力度
    private float defaultMoveSpeed;
    private float defaultJumpForce;

    [Header("Dash info")] //冲刺参数
    public float dashSpeed; //冲刺速度
    public float dashDuration; //冲刺持续时长
    private float defaultDashSpeed; //暂存冲刺速度

    [Header("FX")]
    public GameObject SFX;

    public float dashDir { get; private set; } //冲刺方向 

    public SkillManager skill { get; private set; } // 技能管理模块
    public GameObject sword { get; private set; } // 技能物体（剑）

    public PlayerFX fx { get; private set; } // 效果

    #region States
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerWallSlideState wallSlide { get; private set; }
    public PlayerWallJumpState wallJump { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerPrimaryAttackState primaryAttack { get; private set; }
    public PlayerCounterAttackState counterAttack { get; private set; }
    public PlayerAimSwordState aimSowrd { get; private set; }
    public PlayerCatchSwordState catchSowrd { get; private set; }
    public PlayerBlackholeState blacHole { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    public PlayerMeteorFallState meteotFall { get; private set; }
    public PlayerChargeAttackState chargeAttack { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();

        stateMachine = new PlayerStateMachine();

        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlide = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJump = new PlayerWallJumpState(this, stateMachine, "Jump");
        primaryAttack = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
        counterAttack = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");
        aimSowrd = new PlayerAimSwordState(this, stateMachine, "AimSword");
        catchSowrd = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
        blacHole = new PlayerBlackholeState(this, stateMachine, "Jump");
        deadState = new PlayerDeadState(this, stateMachine, "Die");
        meteotFall = new PlayerMeteorFallState(this, stateMachine, "MeteorFall");
        chargeAttack = new PlayerChargeAttackState(this, stateMachine, "Charge");
    }

    protected override void Start()
    {
        base.Start();

        fx = GetComponent<PlayerFX>();

        skill = SkillManager.instance;

        stateMachine.Initialize(idleState);

        // 保存默认速度（用于减速后恢复）
        defaultMoveSpeed = moveSpeed;
        defaultJumpForce = jumpForce;
        defaultDashSpeed = dashSpeed;
    }

    protected override void Update()
    {
        if (Time.timeScale == 0)
            return;

        base.Update();

        stateMachine.currentState.Update();

        CheckForDashInput();

        if (Input.GetKeyDown(KeyCode.F) && skill.crystal.crystalUnlocked)
            skill.crystal.CanUseSkill();


        if (Input.GetKeyDown(KeyCode.Alpha1))
            Inventory.instance.UseFlask();
    }

    // 减速
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        jumpForce = jumpForce * (1 - _slowPercentage);
        dashSpeed = dashSpeed * (1 - _slowPercentage);
        anim.speed = anim.speed * (1 - _slowPercentage);

        Invoke("ReturnDefaultSpeed", _slowDuration);// 减速过后恢复默认速度
    }

    // 恢复速度
    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    public void AssignNewSword(GameObject _newSword) // 技能物体（剑）初始化
    {
        sword = _newSword;
    }

    public void CatchTheSword() // 技能物体（剑）
    {
        stateMachine.ChangeState(catchSowrd);
        Destroy(sword);
    }

    // 协程：设置玩家忙碌状态
    public IEnumerator BusyFor(float _seconds)
    {
        isBusy = true;

        yield return new WaitForSeconds(_seconds); // 暂停协程，等待_seconds秒

        isBusy = false;
    }

    //触发当前状态的动画完成逻辑
    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();


    private void CheckForDashInput()
    {
        if (IsWallDetected())
            return;

        // 冲刺技能解锁了以后才能用
        if (skill.dash.dashUnlocked == false)
            return;

        if (Input.GetKeyDown(KeyCode.LeftShift) && SkillManager.instance.dash.CanUseSkill())
        {
            dashDir = Input.GetAxisRaw("Horizontal");

            if (dashDir == 0)
                dashDir = facingDir;

            stateMachine.ChangeState(dashState);
        }
            
    }

    // Player死亡
    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

    // 设置击退为零
    protected override void SetupZeroKnockbackPower()
    {
        knockbackPower = new Vector2(0, 0);
    }
}
