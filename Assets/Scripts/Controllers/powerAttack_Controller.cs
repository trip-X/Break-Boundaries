using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerAttack_Controller : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    private Player player;  // 属性
    private float speed;    // 降落速度
    private float freezeTimeDuration; // 僵直时间
    private float damageRatio;      // 蓄力伤害比例

    public void setupPowerAttack(Player _player, float _freezeTimeDuration, float _speed, float _damageRatio)
    {
        player = _player;
        freezeTimeDuration = _freezeTimeDuration;
        speed = _speed;
        damageRatio = _damageRatio;

        rb.velocity = new Vector2(speed, 0);
        rb.gravityScale = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        EnemyStats enemyStats = collision.GetComponent<EnemyStats>();

        if (enemy != null && enemyStats != null)
        {
            player.stats.DoDamage(collision.GetComponent<EnemyStats>(), damageRatio);// 按蓄力程度造成伤害
            enemy.FreezeTimerFor(freezeTimeDuration); //敌人僵直
        }
    }
}
