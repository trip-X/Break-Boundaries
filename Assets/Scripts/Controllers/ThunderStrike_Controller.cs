using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderStrike_Controller : MonoBehaviour
{
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>(); // 获取玩家状态组件
            EnemyStats enemyTarget = collision.GetComponent<EnemyStats>(); // 获取敌人状态组件
            playerStats.DoMagicalDamage(enemyTarget); // 对敌人造成魔法伤害
        }
    }

}
