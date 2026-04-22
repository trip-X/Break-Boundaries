using UnityEngine;

public class PlayerMeteorFallState : PlayerState
{
    private float defaultGravity;   // 暂存玩家默认的重力缩放值，技能结束后恢复
    public bool startToJump;        // 是否开始起跳(要比动画时间长)
    private float jumpTime = 1f;    // 起跳持续时间
    private bool skillUsed;         // 技能触发标记
    private float jumpTimer;        // 起跳计时器

    public PlayerMeteorFallState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        skillUsed = false;
        startToJump = false;
        defaultGravity = player.rb.gravityScale; // 暂存玩家当前的重力缩放值
        rb.gravityScale = 0;

        player.SFX.SetActive(true);

        jumpTimer = jumpTime;    // 初始化计时器
    }

    public override void Exit()
    {
        base.Exit();
        player.rb.gravityScale = defaultGravity;
        player.fx.MakeTransprent(false); // 玩家取消隐身
    }

    public override void Update()
    {
        base.Update();

        jumpTimer -= Time.deltaTime;

        if (startToJump && jumpTimer > 0)
        {
            player.SFX.SetActive(false);
            rb.velocity = new Vector2(0, 25);
        }
        else
            player.SetZeroVelocity(); //防止移动时瞄准造成player滑行

        if (!skillUsed && jumpTimer < 0)
        {
            if (player.skill.meteorFall.CanUseSkill())
            {
                player.fx.MakeTransprent(true); // 玩家取消隐身
                skillUsed = true;
            }
        }

        if (player.skill.meteorFall.SkillCompleted())
        {
            stateMachine.ChangeState(player.airState);
            player.skill.meteorFall.finish = false;
        }

    }
}
