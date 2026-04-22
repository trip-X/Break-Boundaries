using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : CharacterStats, ISaveManager
{
    private Player player;

    // 加点保存
    public Dictionary<StatType, int> saveAddPointDictionary;
    public int addPointNumber;
    public int pointPrice;

    [SerializeField] private GameObject ExitBtn;

    private void Awake()
    {
        saveAddPointDictionary = new Dictionary<StatType, int>();
    }

    protected override void Start()
    {
        base.Start();

        player = GetComponent<Player>();
        addPointNumber = 0;
    }

    private void Update()
    {
        if (!ExitBtn.activeSelf)
            addPointNumber = 0;
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    protected override void Die()
    {
        base.Die();
        player.Die();

        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.currency;  // 玩家死亡后掉落所有灵魂 
        PlayerManager.instance.currency = 0;    // 玩家灵魂数量置零

        GetComponent<PlayerItemDrop>()?.GenerateDrop(); // 死亡掉落
    }

    // 角色在扣血时调用盔甲效果
    protected override void DecreaseHealthBy(int _damage)
    {
        base.DecreaseHealthBy(_damage);

        if (_damage > GetMaxHealthValue() * .3f)
        {
            player.SetupKnockbackPower(new Vector2(10, 6));
            player.fx.ScreenShake(player.fx.shakeHighDamage);
        }

        ItemData_Equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);

        if (currentArmor != null)
            currentArmor.Effect(player.transform);
    }

    // 闪避后制造分身
    public override void OnEvasion()
    {
        player.skill.dodge.CreateMirageOnDodge();
    }

    // 分身造成的伤害
    public void CloneDoDamage(CharacterStats _targetStats, float _multiplier)
    {
        if (TargetCanAvoidAttack(_targetStats)) // 闪避判定
            return;

        int totalDamage = damage.GetValue() + strength.GetValue(); // 伤害计算

        if (_multiplier > 0)
            totalDamage = Mathf.RoundToInt(totalDamage * _multiplier);

        if (CanCrit())
            totalDamage = CalculateCriticalDamage(totalDamage); // 暴击伤害计算

        totalDamage = CheckTargetArmor(_targetStats, totalDamage); // 护甲减伤判定
        _targetStats.TakeDamage(totalDamage); // 目标承受伤害

        DoMagicalDamage(_targetStats); // 将魔法伤害附加到普通攻击上
    }



    public void AddPoint(StatType _statType, int _value)
    {
        if (saveAddPointDictionary.ContainsKey(_statType))
            saveAddPointDictionary[_statType] += _value;
        else
            saveAddPointDictionary.Add(_statType, _value);
    }


    public void LoadData(GameData _data)
    {
        foreach (KeyValuePair<StatType, int> pair in _data.statsAddPoints)
        {
            if (pair.Key == StatType.strength)
                strength.AddModifier(pair.Value);
            if (pair.Key == StatType.agility)
                agility.AddModifier(pair.Value);
            if (pair.Key == StatType.intelligence)
                intelligence.AddModifier(pair.Value);
            if (pair.Key == StatType.vitality)
                vitality.AddModifier(pair.Value);

            AddPoint(pair.Key, pair.Value);
        }
    }

    public void SaveData(ref GameData _data)
    {
        _data.statsAddPoints.Clear();

        foreach (KeyValuePair<StatType, int> pair in saveAddPointDictionary)
        {
            _data.statsAddPoints.Add(pair.Key, pair.Value);
        }
    }

}
