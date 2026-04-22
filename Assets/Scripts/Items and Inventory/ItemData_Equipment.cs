using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
    Weapon, // 武器
    Armor,  // 护甲
    Amulet, // 护符
    Flask   // 药剂
}

// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Equipment")]

public class ItemData_Equipment : ItemData
{
    public EquipmentType equipmentType;     //装备种类

    [Header("Unique effect")]
    public float itemCooldown;          //物品使用冷却时间
    public ItemEffect[] itemEffects;    //物品效果队列

    [Header("Major stats")]     // 主要属性
    public int strength;        // 力量，1点力量增长1点伤害和1%暴击伤害
    public int agility;         // 敏捷，1点敏捷增长1%闪避和1%暴击率
    public int intelligence;    // 智力，一点智力增长1点魔法伤害和3点魔抗
    public int vitality;        // 活力，1点活力增长3-5点生命值

    [Header("Offensive stats")] // 进攻属性
    public int damage;          // 基础伤害
    public int critChance;      // 暴击率
    public int critPower;       // 暴击伤害，默认值150%

    [Header("Defensive stats")] // 防御属性
    public int health;          // 最大生命值
    public int armor;           // 护甲
    public int evasion;         // 闪避
    public int magicResistance; //魔抗

    [Header("Magic stats")]     // 魔法属性
    public int fireDamage;      // 灼烧伤害
    public int iceDamage;       // 冰冻伤害
    public int lightingDamage; // 电击伤害

    [Header("Craft requirements")] //制作所需材料
    public List<InventoryItem> craftingMaterials; // 制作该装备的材料列表

    private int descriptionLength; //描述文本行数

    // 执行装备特效
    public void Effect(Transform _enemyPosition)
    {
        foreach (var item in itemEffects)
        {
            item.ExecuteEffect(_enemyPosition);
        }
    }

    // 装备属性添加至数值
    public void AddModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.AddModifier(strength);
        playerStats.agility.AddModifier(agility);
        playerStats.intelligence.AddModifier(intelligence);
        playerStats.vitality.AddModifier(vitality);

        playerStats.damage.AddModifier(damage);
        playerStats.critChance.AddModifier(critChance);
        playerStats.critPower.AddModifier(critPower);

        playerStats.maxHealth.AddModifier(health);
        playerStats.armor.AddModifier(armor);
        playerStats.evasion.AddModifier(evasion);
        playerStats.magicResistance.AddModifier(magicResistance);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightingDamage.AddModifier(lightingDamage);

        playerStats.currentHealth = playerStats.GetMaxHealthValue(); //更新当前生命值

    }

    // 装备属性从数值中移除
    public void RemoveModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.RemoveModifier(strength);
        playerStats.agility.RemoveModifier(agility);
        playerStats.intelligence.RemoveModifier(intelligence);
        playerStats.vitality.RemoveModifier(vitality);

        playerStats.damage.RemoveModifier(damage);
        playerStats.critChance.RemoveModifier(critChance);
        playerStats.critPower.RemoveModifier(critPower);

        playerStats.maxHealth.RemoveModifier(health);
        playerStats.armor.RemoveModifier(armor);
        playerStats.evasion.RemoveModifier(evasion);
        playerStats.magicResistance.RemoveModifier(magicResistance);

        playerStats.fireDamage.RemoveModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightingDamage.RemoveModifier(lightingDamage);

        playerStats.currentHealth = playerStats.GetMaxHealthValue(); //更新当前生命值
    }

    // 获取装备信息
    public override string GetDescription()
    {
        sb.Length = 0;          // 清空字符串构建器
        descriptionLength = 0;  // 重置描述行数

        AddItemDescription(strength, "力量");
        AddItemDescription(agility, "敏捷");
        AddItemDescription(intelligence, "智力");
        AddItemDescription(vitality, "活力");

        AddItemDescription(damage, "伤害");
        AddItemDescription(critChance, "暴击率");
        AddItemDescription(critPower, "暴击伤害");

        AddItemDescription(health, "生命值");
        AddItemDescription(evasion, "闪避");
        AddItemDescription(armor, "护甲");
        AddItemDescription(magicResistance, "魔抗");

        AddItemDescription(fireDamage, "火伤");
        AddItemDescription(iceDamage, "冰伤");
        AddItemDescription(lightingDamage, "电伤");

        // 装备效果描述
        for (int i = 0; i < itemEffects.Length; i++)
        {
            if (itemEffects[i].effectDescription.Length > 0)
            {
                sb.AppendLine();
                sb.Append("唯一效果: " + itemEffects[i].effectDescription);
                descriptionLength++;
            }
        }

        // 如果描述行数不足5行，补充空行
        if (descriptionLength < 5)
        {
            for (global::System.Int32 i = 0; i < descriptionLength; i++)
            {
                sb.AppendLine();
                sb.Append("");
            }
        }

        // 返回拼接好的描述文本
        return sb.ToString();
    }

    // 添加单个属性的描述文本
    private void AddItemDescription(int _value, string _name)
    {
        if (_value != 0)
        {
            // 如果已有描述内容，先换行（保证每行一个属性）
            if (sb.Length > 0)
                sb.AppendLine();

            // 只显示正属性
            if (_value > 0)
                sb.Append("+ " + _value + " " + _name);

            descriptionLength++;
        }
    }
}


