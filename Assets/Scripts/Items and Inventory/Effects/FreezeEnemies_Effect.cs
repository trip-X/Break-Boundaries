using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "Freeze enemies effect", menuName = "Data/Item effect/Freeze enemies")]

public class FreezeEnemies_Effect : ItemEffect
{
    [SerializeField] private float duration; // 冻结效果时间

    public override void ExecuteEffect(Transform _respondPosition)
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        if (playerStats.currentHealth > playerStats.GetMaxHealthValue() * .1f) //在角色生命百分之十以下触发
            return;

        if (!Inventory.instance.CanUseArmor()) // 判断是否在冷却时间
            return;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(_respondPosition.position, 2);

        foreach (var hit in colliders)
        {
            hit.GetComponent<Enemy>()?.FreezeTimerFor(duration); //周围有敌人则冻结
        }
    }
}
