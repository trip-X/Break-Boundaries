using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorFall_Skill_Controller : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    private Player player;  // 属性
    private float speed;    // 降落速度
    private float freezeTimeDuration; // 僵直时间

    public void setupMeteor(Player _player, float _freezeTimeDuration, float _speed)
    {
        player = _player;
        freezeTimeDuration = _freezeTimeDuration;
        speed = _speed;

        rb.velocity = new Vector2(0, -speed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        EnemyStats enemyStats = collision.GetComponent<EnemyStats>();

        if (enemy != null && enemyStats != null)
        {
            player.stats.DoDamage(collision.GetComponent<EnemyStats>());// 造成伤害
            enemy.FreezeTimerFor(freezeTimeDuration); //敌人僵直
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
            Destroy(gameObject);
    }
}
