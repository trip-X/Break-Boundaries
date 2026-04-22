using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.T) && player.skill.blackhole.blackholeUnlocked)
        {
            if (player.skill.blackhole.cooldowmTimer > 0)
            {
                player.fx.CreatePopUpText("冷却中", Color.white);
                return;
            }
            stateMachine.ChangeState(player.blacHole);
        }

        if (Input.GetKeyDown(KeyCode.Mouse1) && HasNoSword() && player.skill.sword.swordUnlocked && player.skill.sword.CanUseSkill())
            stateMachine.ChangeState(player.aimSowrd);

        if (Input.GetKeyDown(KeyCode.Q) && player.skill.parry.parryUnlocked && player.skill.parry.CanUseSkill())
            stateMachine.ChangeState(player.counterAttack);
        
        if(Input.GetKeyDown(KeyCode.Mouse0)) //如果改为GetKey就是鼠标左键按住就可以连续攻击
            stateMachine.ChangeState(player.primaryAttack);

        if (!player.IsGroundDetected())
            stateMachine.ChangeState(player.airState);


        if (Input.GetKeyDown(KeyCode.Space) && player.IsGroundDetected())
            stateMachine.ChangeState(player.jumpState);

        if (Input.GetKeyDown(KeyCode.R) && player.skill.meteorFall.meteorFallUnlocked)
        {
            if (player.skill.meteorFall.cooldowmTimer > 0)
            {
                player.fx.CreatePopUpText("冷却中", Color.white);
                return;
            }

            stateMachine.ChangeState(player.meteotFall);
        }

        if (Input.GetKeyDown(KeyCode.E) && player.skill.powerAttack.powerAttackUnlocked)
        {
            if (player.skill.powerAttack.cooldowmTimer > 0)
            {
                player.fx.CreatePopUpText("冷却中", Color.white);
                return;
            }
            stateMachine.ChangeState(player.chargeAttack);
        }

    }

    private bool HasNoSword()
    {
        // 如果sword为空，则表示剑还没被丢出去，不要将剑返回
        if (!player.sword) 
        {
            return true;
        }
        // 不为空则表示要收回剑
        player.sword.GetComponent<Sword_Skill_Controller>().ReturnSword();
        return false;
    }
}
