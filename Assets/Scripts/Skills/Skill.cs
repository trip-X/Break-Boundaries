using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    public float cooldown; // 技能冷却
    public float cooldowmTimer; // 技能冷却计时器

    protected Player player;


    protected virtual void Start()
    {
        player = PlayerManager.instance.player;

        CheckUnlock();
    }

    protected virtual void Update()
    {
        cooldowmTimer -= Time.deltaTime;
    }

    // 解锁技能检查
    protected virtual void CheckUnlock()
    { 
        
    }

    public virtual bool CanUseSkill()
    {
        if (cooldowmTimer < 0)
        {
            UseSkill();
            cooldowmTimer = cooldown;
            return true;
        }

        player.fx.CreatePopUpText("冷却中", Color.white);
        return false;
    }

    public virtual void UseSkill()
    { 
        
    }

    // 找最近的敌人
    protected virtual Transform FindClosesEnemy(Transform _checkTransform)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_checkTransform.position, 25); // 以分身为中心、25米为半径，检测范围内所有2D碰撞体

        float closeDistance = Mathf.Infinity; // 初始化最近距离为无穷大，用于后续比较
        Transform closestEnemy = null;

        foreach (var hit in colliders) // 遍历所有检测到的碰撞体
        {
            if (hit.GetComponent<Enemy>() != null) // 筛选出敌人对象
            {
                float distanceToEnemy = Vector2.Distance(_checkTransform.position, hit.transform.position); // 计算分身到当前敌人的2D距离

                if (distanceToEnemy < closeDistance) // 如果当前敌人距离更近，更新最近距离和目标
                {
                    closeDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }

            }
        }

        return closestEnemy;
    }
}
