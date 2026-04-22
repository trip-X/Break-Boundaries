using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerChargeAttackState : PlayerState
{
    private bool skillUsed;         // 技能触发标记
    private float chargeTime;       // 蓄力时间

    private PowerAttack_Skill powerAttack;

    
    public PlayerChargeAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        powerAttack = player.skill.powerAttack;
        skillUsed = false;
        chargeTime = 0;
        powerAttack.chargeTime = 0;
        powerAttack.ChargeFX.SetActive(true);
        powerAttack.ChargeFX.transform.localScale = Vector3.one;
    }

    public override void Exit()
    {
        base.Exit();
        powerAttack = null;
        player.StartCoroutine("BusyFor", .6f); //技能僵直
        player.fx.PlayDustFX();
    }

    public override void Update()
    {
        chargeTime += Time.deltaTime;

        base.Update();

        player.SetZeroVelocity(); //防止移动时瞄准造成player滑行

        float chargeProgress = Mathf.Min(chargeTime, powerAttack.maxChargeTime) / powerAttack.maxChargeTime;

        powerAttack.ChargeFX.transform.localScale = new Vector3(3, 3, 3) * chargeProgress;

        if (Input.GetKeyUp(KeyCode.E))
        {
            if (!skillUsed)
            {
                powerAttack.chargeTime = chargeTime;
                powerAttack.ChargeFX.SetActive(false);

                if (powerAttack.CanUseSkill())
                {
                    powerAttack.cooldowmTimer -= chargeTime;
                    skillUsed = true;
                }
            }
            stateMachine.ChangeState(player.idleState);
        }
        else if (chargeTime > powerAttack.maxChargeTime + powerAttack.fullChargeTime)
        {
            if (!skillUsed)
            {
                powerAttack.chargeTime = powerAttack.maxChargeTime;
                powerAttack.ChargeFX.SetActive(false);

                if (powerAttack.CanUseSkill())
                {
                    powerAttack.cooldowmTimer -= chargeTime;
                    skillUsed = true;
                }
            }
            stateMachine.ChangeState(player.idleState);
        }
    }
}
