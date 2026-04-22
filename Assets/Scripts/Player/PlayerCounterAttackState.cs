using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{
    private bool canCreateClone; // 是否能在反击时创建分身攻击

    public PlayerCounterAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        canCreateClone = true;
        stateTimer = player.counterAttackDuration;
        player.anim.SetBool("SuccessfulCounterAttack", false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        player.SetZeroVelocity();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Arrow_Controller>() != null)   // 如果格挡的是箭
            {
                hit.GetComponent<Arrow_Controller>().FlipArrow(); // 箭被反弹
                SuccesfulCounterAttack();
            }

            if (hit.GetComponent<Enemy>() != null)
            {
                if (hit.GetComponent<Enemy>().CanBeStunned())
                    {
                        SuccesfulCounterAttack();

                        player.skill.parry.UseSkill(); // 在招架时恢复生命值

                        if (canCreateClone)
                        {
                            canCreateClone = false; //为了让一次弹反只创建一个分身反击（一次可能弹反多名敌人）
                            player.skill.parry.MakeMirageOnParry(hit.transform);  //在反击后敌人僵直的位置创建分身攻击
                        }
                    }
                }
        }

        if (stateTimer < 0 || triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }

    private void SuccesfulCounterAttack()
    {
        stateTimer = 10; //大于1的任何值都可以，用于播放反击动画
        player.anim.SetBool("SuccessfulCounterAttack", true);
    }
}
