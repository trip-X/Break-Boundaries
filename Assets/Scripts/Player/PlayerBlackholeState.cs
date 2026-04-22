using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBlackholeState : PlayerState
{
    private float flyTime = .4f; // 玩家使用黑洞技能时的浮空持续时间
    private bool skillUsed; // 黑洞技能触发标记
    private float defaultGravity; // 暂存玩家默认的重力缩放值，技能结束后恢复

    public PlayerBlackholeState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();

        defaultGravity = player.rb.gravityScale; // 暂存玩家当前的重力缩放值

        // 初始化状态：技能未使用、计时器设为浮空时间、关闭重力实现浮空
        skillUsed = false;
        stateTimer = flyTime;
        rb.gravityScale = 0;
    }

    public override void Exit()
    {
        base.Exit();

        player.rb.gravityScale = defaultGravity; // 恢复默认重力缩放值
        player.fx.MakeTransprent(false); // 玩家取消隐身
    }

    public override void Update()
    {
        base.Update();

        // 浮空阶段：设置玩家向上速度实现浮空
        if (stateTimer > 0)
            rb.velocity = new Vector2(0, 15);

        // 浮空结束后：缓慢下落，并触发黑洞技能
        if (stateTimer < 0)
        { 
            rb.velocity = new Vector2(0, -.1f);

            if (!skillUsed)
            {
                if(player.skill.blackhole.CanUseSkill())
                    skillUsed = true;
            }
        }

        //技能释放完以后，切换状态
        if (player.skill.blackhole.SkillCompleted())
            stateMachine.ChangeState(player.airState);
    }
}
