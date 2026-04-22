using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_AnimationTriggers : MonoBehaviour
{
    private Enemy enemy => GetComponentInParent<Enemy>();

    // 动画触发器
    private void AnimationTrigger()
    {
        enemy.AnimationFinishTrigger();
    }

    // 攻击触发器
    private void AttckTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(enemy.attackCheck.position, enemy.attackCheckRadius); // 检测攻击半径内的单位

        foreach (var hit in colliders) // 使攻击范围内的单位收到伤害
        {
            if (hit.GetComponent<Player>() != null)
            {
                PlayerStats _target = hit.GetComponent<PlayerStats>(); // 获取玩家的状态组件PlayerStats
                enemy.stats.DoDamage(_target); // 调用敌人状态组件的DoDamage方法，对玩家造成伤害
            }
        }
    }

    // 特殊攻击触发器
    private void SpecialAttackTrigger()
    {
        enemy.AnimationSpecialAttackTrigger();
    }


    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}
