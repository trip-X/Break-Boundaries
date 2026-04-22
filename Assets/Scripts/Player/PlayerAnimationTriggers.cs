using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();

    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        AudioManager.instance.PlaySFX(0, null); // 播放打击音乐

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius); // 检测攻击半径内的单位

        foreach (var hit in colliders) // 使攻击范围内的单位收到伤害
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                EnemyStats _target = hit.GetComponent<EnemyStats>(); // 获取敌人的状态组件EnemyStats
                if(_target != null)
                    player.stats.DoDamage(_target);  // 调用玩家状态组件的DoDamage方法，使玩家造成伤害
                ItemData_Equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);// 获取已装备的武器数据
                if (weaponData != null) //要判定武器是否为空否则报错
                    weaponData.Effect(_target.transform);// 执行武器特效
            }
        }
    }

    private void ThrowSword()
    {
        SkillManager.instance.sword.CreateSword();
    }

    private void StartToJump() => player.meteotFall.startToJump = true;



}
