using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockStrike_Controller : MonoBehaviour
{
    [SerializeField] private CharacterStats targetStats; // 目标角色属性
    [SerializeField] private float speed; // 移动速度
    private int damage; // 电击链伤害值

    private Animator anim; // 电击链动画控制器
    private bool triggered; // 触发伤害的标记


    void Start()
    {
        anim = GetComponentInChildren <Animator>();
    }

    // 初始化
    public void Setup(int _damage, CharacterStats _targetStats)
    {
        damage = _damage;
        targetStats = _targetStats;
    }

    void Update()
    {
        // 无目标则返回
        if (!targetStats)
            return;

        // 已触发则返回
        if (triggered)
            return;

        transform.position = Vector2.MoveTowards(transform.position, targetStats.transform.position, speed * Time.deltaTime); // 向目标移动（平滑插值）
        transform.right = transform.position - targetStats.transform.position;  // 朝向目标（旋转自身）

        // 距离目标<0.1时触发伤害
        if (Vector2.Distance(transform.position, targetStats.transform.position) < .1f)
        {
            // 视觉优化
            anim.transform.localPosition = new Vector3(0, .5f);
            anim.transform.localRotation = Quaternion.identity;
            transform.localRotation = Quaternion.identity;
            transform.localScale = new Vector3(3, 3);

            
            Invoke("DamageAndSelfDestroy", .2f); // 延迟0.2秒触发伤害+自毁
            triggered = true; // 标记为已触发
            anim.SetTrigger("Hit"); // 播放击中动画

        }
    }

    // 触发伤害+自毁
    private void DamageAndSelfDestroy()
    {
        targetStats.ApplyShock(true);
        targetStats.TakeDamage(damage);
        Destroy(gameObject, .4f);
    }
}
