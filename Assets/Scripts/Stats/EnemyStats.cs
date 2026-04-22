using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;
    private ItemDrop myDropSystem;
    public Stat soulDropAmount;  // 击败敌人后掉落的灵魂数量

    [Header("Level details")]
    [SerializeField] private int level = 1; // 敌人等级

    [Range(0f, 1f)]
    [SerializeField] private float percentageModifier = .4f; // 等级对属性的加成百分比

    protected override void Start()
    {
        soulDropAmount.SetDefaultValue(1000); // 灵魂数量基础掉落数量为100， 按等级增加
        ApplyLevelModifiers();

        base.Start();

        enemy = GetComponent<Enemy>();
        myDropSystem = GetComponent<ItemDrop>();

    }

    // 根据敌人等级调整属性值
    private void ApplyLevelModifiers()
    {
        Modify(strength);
        Modify(agility);
        Modify(intelligence);
        Modify(vitality);

        Modify(damage);
        Modify(critChance);
        Modify(critPower);

        Modify(maxHealth);
        Modify(armor);
        Modify(evasion);
        Modify(magicResistance);

        Modify(fireDamage);
        Modify(iceDamage);
        Modify(lightingDamage);

        Modify(soulDropAmount);
    }

    // 计算属性以及等级加成
    private void Modify(Stat _stat)
    {
        for (int i = 0; i < level; i++)
        {
            float modifier = _stat.GetValue() * percentageModifier;

            _stat.AddModifier(Mathf.RoundToInt(modifier));
        }

    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    protected override void Die()
    {
        base.Die();
        enemy.Die();

        PlayerManager.instance.currency += soulDropAmount.GetValue();   // 敌人死亡后玩家获取灵魂数量
        myDropSystem.GenerateDrop(); // 物品掉落

        Destroy(gameObject, 5f); // 敌人死亡后5秒清理
    }

    public void SetLevel(int _level) => level = _level;

    public int GetLevel() => level;

}
