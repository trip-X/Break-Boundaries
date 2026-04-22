using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    private float afterImageTimer;

    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.skill.dash.CloneOnDash();//突进开始时释放分身攻击

        stateTimer = player.dashDuration;

        player.stats.MakeInvincible(true); // 突进过程中免伤
    }

    public override void Exit()
    {
        base.Exit();

        player.skill.dash.CloneOnArrival();//突进结束时释放分身攻击

        player.SetVelocity(0, rb.velocity.y);

        player.stats.MakeInvincible(false);// 突进结束免伤关闭
    }

    public override void Update()
    {
        base.Update();

        if (!player.IsGroundDetected() && player.IsWallDetected())
            stateMachine.ChangeState(player.wallSlide);

        player.SetVelocity(player.dashSpeed * player.dashDir, 0);

        if (stateTimer < 0)
            stateMachine.ChangeState(player.idleState);

        player.fx.CreateAfterImage();
    }
}
