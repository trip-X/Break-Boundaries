using System.Collections;
using System.Collections.Generic;
using System.Net;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public enum StatType
{
    strength,
    agility,
    intelligence,
    vitality,
    damage,
    critChance,
    critPower,
    health,
    armor,
    evasion,
    magicResistance,
    fireDamage,
    iceDamage,
    lightingDamage
}


// 角色状态基类
public class CharacterStats : MonoBehaviour
{
    private EntityFX fx;

    [Header("Major stats")]   // 主要属性
    public Stat strength;     // 力量，1点力量增长1点伤害和1%暴击伤害
    public Stat agility;      // 敏捷，1点敏捷增长1%闪避和1%暴击率
    public Stat intelligence; // 智力，1点智力增长1点魔法伤害和3点魔抗
    public Stat vitality;     // 活力，1点活力增长5点生命值

    [Header("Offensive stats")] // 进攻属性
    public Stat damage;         // 基础伤害
    public Stat critChance;     // 暴击率
    public Stat critPower;      // 暴击伤害，默认值150%


    [Header("Defensive stats")]  // 防御属性
    public Stat maxHealth;       // 最大生命值
    public Stat armor;           // 护甲
    public Stat evasion;         // 闪避
    public Stat magicResistance; //魔抗

    [Header("Magic stats")]      // 魔法属性
    public Stat fireDamage;      // 灼烧伤害
    public Stat iceDamage;       // 冰冻伤害
    public Stat lightingDamage; // 电击伤害

    public bool isIgnited; // 灼烧判定，持续造成伤害
    public bool isChilled; // 冰冻判定，减少护甲20%
    public bool isShocked; // 电击判定，降低命中20%

    [SerializeField] private float ailmentsDuration = 4; //异常状态持续时间

    // Debuff状态持续计时器
    private float ignitedTimer;
    private float chilledTimer;
    private float shockedTimer;

    //// 加点保存
    //public Dictionary<StatType, int> saveAddPointDictionary;
    //public int addPointNumber;
    //public int pointPrice;


    private float ignitedDamageCooldown = .3f; // 灼烧伤害间隔
    private float ignitedDamageTimer; // 灼烧伤害计时器（控制持续伤害触发频率）
    private int igniteDamage; // 灼烧的单次持续伤害值

    [SerializeField] private GameObject shockStrikePrefab; // 电击预制体
    private int shockDamage; // 电击伤害

    public int currentHealth; // 当前生命值

    public System.Action onHealthChanged; // 生命值变化事件委托：血量改变时触发（通知UI更新）

    public bool isDead { get; private set; } // 是否死亡的标记
    public bool isInvincible { get; private set; } // 是否免伤的标记
    private bool isVulnerable; // 易伤标记


    protected virtual void Start()
    {
        critPower.SetDefaultValue(150);      // 设置暴击伤害默认值为150（150%）
        currentHealth = GetMaxHealthValue(); // 初始当前生命值为最大生命值（动态计算）

        fx = GetComponent<EntityFX>();
    }

    private void Update()
    {
        // 元素状态计时器计时
        ignitedTimer -= Time.deltaTime;
        chilledTimer -= Time.deltaTime;
        shockedTimer -= Time.deltaTime;

        // 灼烧伤害计时器
        ignitedDamageTimer -= Time.deltaTime;

        if (ignitedTimer < 0)
            isIgnited = false;

        if (chilledTimer < 0)
            isChilled = false;

        if (shockedTimer < 0)
            isShocked = false;

        if(isIgnited)
            ApplyIgniteDamage(); // 触发持续灼烧伤害

    }

    // 易伤
    public void MakeVulnerableFor(float _duration) => StartCoroutine(VulnerableForCoroutine(_duration));

    // 易伤协程
    private IEnumerator VulnerableForCoroutine(float _duration)
    {
        isVulnerable = true;
        yield return new WaitForSeconds(_duration);
        isVulnerable = false;
    }

    // 提升属性的外部调用方法
    public virtual void IncreaseStatBy(int _modifier, float _duration, Stat _statToModify)
    {
        StartCoroutine(StatModCoroutine(_modifier, _duration, _statToModify)); // 启动协程
    }

    // 提升属性的协程
    private IEnumerator StatModCoroutine(int _modifier, float _duration, Stat _statToModify)
    {
        _statToModify.AddModifier(_modifier);
        yield return new WaitForSeconds(_duration);
        _statToModify.RemoveModifier(_modifier);
    }

    // 对目标造成伤害
    public virtual void DoDamage(CharacterStats _targetStats, float _damageRatio = 1)
    {
        bool criticalStrike = false;

        if (_targetStats.isInvincible)
            return;

        if (TargetCanAvoidAttack(_targetStats)) // 闪避判定
            return;

        _targetStats.GetComponent<Entity>().SetupKnockbackDir(transform); // 调整被击退的方向

        int totalDamage = Mathf.RoundToInt((damage.GetValue() + strength.GetValue()) * _damageRatio); // 伤害计算

        if (CanCrit())
        {
            totalDamage = CalculateCriticalDamage(totalDamage); // 暴击伤害计算
            criticalStrike = true;
        }

        fx.CreateHitFx(_targetStats.transform, criticalStrike);

        totalDamage = CheckTargetArmor(_targetStats, totalDamage); // 护甲减伤判定
         _targetStats.TakeDamage(totalDamage); // 目标承受伤害

        DoMagicalDamage(_targetStats, _damageRatio); // 将魔法伤害附加到普通攻击上
    }

    #region Magical damage and ailments
    // 对目标造成魔法伤害
    public virtual void DoMagicalDamage(CharacterStats _targetStats, float _damageRatio = 1)
    {
        // 获取各元素伤害值
        int _fireDamage = fireDamage.GetValue();
        int _iceDamage = iceDamage.GetValue();
        int _lightingDamage = lightingDamage.GetValue();

        int totalMagicalDamage = Mathf.RoundToInt((_fireDamage + _iceDamage + _lightingDamage + intelligence.GetValue()) * _damageRatio); // 总魔法伤害
        totalMagicalDamage = CheckTargetResistance(_targetStats, totalMagicalDamage); // 魔抗减伤判定

        _targetStats.TakeDamage(totalMagicalDamage); // 目标承受魔法伤害

        if (Mathf.Max(_fireDamage, _iceDamage, _lightingDamage) <= 0) // 如果所有元素伤害都≤0 则不触发元素状态，直接返回
            return;

        // 哪种元素伤害最高，就触发对应状态
        bool canApplyIgnite = _fireDamage > _iceDamage && _fireDamage > _lightingDamage;
        bool canApplyChill = _iceDamage > _fireDamage && _iceDamage > _lightingDamage;
        bool canApplyShock = _lightingDamage > _fireDamage && _lightingDamage > _iceDamage;

        // 如果没有优先级最高的元素（比如多种种元素伤害相等）则随机选一个触发
        while (!canApplyIgnite && !canApplyChill && !canApplyShock)
        {
            if (Random.value < .33f && _fireDamage > 0)
            {
                canApplyIgnite = true;
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }

            if (Random.value < .5f && _iceDamage > 0)
            {
                canApplyChill = true;
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }

            if (Random.value < 1f && _lightingDamage > 0)
            {
                canApplyShock = true;
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
        }

        if (canApplyIgnite)
            _targetStats.SetupIgniteDamage(Mathf.RoundToInt(_fireDamage * .2f)); // 设置目标的灼烧持续伤害值（20%灼烧伤害）

        if (canApplyShock)
            _targetStats.SetupShockStrikeDamage(Mathf.RoundToInt(_lightingDamage * .1f));

        _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock); // 给目标应用元素状态
    }

    // 给目标施加元素异常状态
    public void ApplyAilments(bool _ignite, bool _chill, bool _shock)
    {
        // 异常状态互斥规则：点燃/冰冻/电击 三者互相互斥；但电击可叠加触发闪电链
        bool canApplyIgnite = !isIgnited && !isChilled && !isShocked;
        bool canApplyChill = !isIgnited && !isChilled && !isShocked;
        bool canApplyShock = !isIgnited && !isChilled;

        // 施加点燃
        if (_ignite && canApplyIgnite)
        { 
            isIgnited = _ignite;
            ignitedTimer = ailmentsDuration;

            fx.IgniteFxFor(ailmentsDuration);// 灼烧特效
        }

        // 施加冰冻
        if (_chill && canApplyChill)
        {
            isChilled = _chill;
            chilledTimer = ailmentsDuration;

            float slowPercentage = .2f;
            GetComponent<Entity>().SlowEntityBy(slowPercentage, ailmentsDuration); // 减速20%
            fx.ChillFxFor(ailmentsDuration);// 冰冻特效
        }

        // 施加电击
        if (_shock && canApplyShock)
        {
            // 首次电击
            if (!isShocked)
            {
                ApplyShock(_shock);
            }
            // 叠加电击
            else
            {
                if (GetComponent<Player>() != null)
                    return;

                HitNearestTargetWithShockStrike(); // 叠加电击：触发闪电链
            }

        }

        
       
    }

    // 施加电击
    public void ApplyShock(bool _shock)
    {
        if (isShocked)
            return;

        isShocked = _shock;
        shockedTimer = ailmentsDuration;

        fx.ShockFxFor(ailmentsDuration); // 电击特效
    }

    //电击最近的敌人
    private void HitNearestTargetWithShockStrike()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25); // 以分身为中心、25米为半径，检测范围内所有2D碰撞体

        float closeDistance = Mathf.Infinity; // 初始化最近距离为无穷大，用于后续比较
        Transform closestEnemy = null;

        foreach (var hit in colliders) // 遍历所有检测到的碰撞体
        {
            if (hit.GetComponent<Enemy>() != null && Vector2.Distance(transform.position, hit.transform.position) > 1) // 筛选出敌人对象
            {
                float distanceToEnemy = Vector2.Distance(transform.position, hit.transform.position); // 计算分身到当前敌人的2D距离

                if (distanceToEnemy < closeDistance) // 如果当前敌人距离更近，更新最近距离和目标
                {
                    closeDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }

            }

            // 如果附近没有敌人则继续电击该单位
            if (closestEnemy == null)
                closestEnemy = transform;
        }

        // 生成闪电链预制体
        if (closestEnemy != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);

            newShockStrike.GetComponent<ShockStrike_Controller>().Setup(shockDamage, closestEnemy.GetComponent<CharacterStats>());
        }
    }

    // 触发持续灼烧伤害
    private void ApplyIgniteDamage()
    {

        if (ignitedDamageTimer < 0)
        {
            DecreaseHealthBy(igniteDamage); // 扣除点燃伤害值的生命值

            if (currentHealth < 0 && !isDead)
                Die();

            ignitedDamageTimer = ignitedDamageCooldown;  // 重置灼烧伤害计时器
        }
    }

    // 设置灼烧持续伤害值
    public void SetupIgniteDamage(int _damage) => igniteDamage = _damage;

    public void SetupShockStrikeDamage(int _damage) => shockDamage = _damage;
    #endregion

    // 承受伤害
    public virtual void TakeDamage(int _damage)
    {
        if (isInvincible)
            return;

        DecreaseHealthBy(_damage);

        GetComponent<Entity>().DamageImpact();
        fx.StartCoroutine("FlashFX");
        if (currentHealth <= 0 && !isDead)
            Die();
    }

    public virtual void IncreaseHealthBy(int _amount)
    {
        currentHealth += _amount;

        if (currentHealth > GetMaxHealthValue())
            currentHealth = GetMaxHealthValue();

        if (onHealthChanged != null)
            onHealthChanged();
    }

    // 扣除生命值
    protected virtual void DecreaseHealthBy(int _damage)
    {
        if (isVulnerable)
            _damage = Mathf.RoundToInt(_damage * 1.5f); // 易伤会增加单位受到的伤害

        currentHealth -= _damage;

        if (_damage > 0)
            fx.CreatePopUpText(_damage.ToString(), Color.red);     // 显示伤害

        // 如果生命值变化事件有订阅者则触发事件（通知UI更新血条）
        if (onHealthChanged != null)
            onHealthChanged();
    }

    // 角色死亡
    protected virtual void Die()
    {
        isDead = true;
    }

    // 外部调用的角色死亡
    public void killEntity()
    {
        if (!isDead)
            Die();
    }

    // 免伤
    public void MakeInvincible(bool _invincible) => isInvincible = _invincible;

    #region Stats calculation
    // 闪避后触发
    public virtual void OnEvasion()
    { 
        
    }

    // 闪避判定
    protected bool TargetCanAvoidAttack(CharacterStats _targetStats)
    {
        int totalEvasion = _targetStats.evasion.GetValue() + _targetStats.agility.GetValue();

        if (isShocked)
            totalEvasion += 20;

        if (Random.Range(0, 100) <= totalEvasion)
        {
            _targetStats.OnEvasion();
            return true;
        }

        return false;
    }

    // 护甲减伤判定
    protected int CheckTargetArmor(CharacterStats _targetStats, int totalDamage)
    {
        if(_targetStats.isChilled)
            totalDamage -= Mathf.RoundToInt(_targetStats.armor.GetValue() * .8f + _targetStats.vitality.GetValue() * .2f );
        else
            totalDamage -= _targetStats.armor.GetValue();
        totalDamage = Mathf.Clamp(totalDamage, 0, int.MaxValue); // 把伤害限制在正数
        return totalDamage;
    }

    // 魔抗判定
    private int CheckTargetResistance(CharacterStats _targetStats, int totalMagicalDamage)
    {
        totalMagicalDamage -= _targetStats.magicResistance.GetValue() + (_targetStats.intelligence.GetValue() * 3);
        totalMagicalDamage = Mathf.Clamp(totalMagicalDamage, 0, int.MaxValue);// 把伤害限制在正数
        return totalMagicalDamage;
    }

    // 暴击判定
    protected bool CanCrit()
    {
        int totalCriticalChance = critChance.GetValue() + agility.GetValue();
        if (Random.Range(0, 100) <= totalCriticalChance)
            return true;
        return false;
    }

    // 计算暴击伤害
    protected int CalculateCriticalDamage(int _damage)
    {
        float totalCritPower = (critPower.GetValue() + strength.GetValue()) * .01f;
        float critDamage = _damage * totalCritPower;
        return Mathf.RoundToInt(critDamage);


    }

    // 计算最大生命值
    public int GetMaxHealthValue()
    { 
        return maxHealth.GetValue() + vitality.GetValue() * 5;
    }

    #endregion

    // 获取某项属性
    public Stat GetStat(StatType _statType)
    {
        if (_statType == StatType.strength) return strength;
        else if (_statType == StatType.agility) return agility;
        else if (_statType == StatType.intelligence) return intelligence;
        else if (_statType == StatType.vitality) return vitality;
        else if (_statType == StatType.damage) return damage;
        else if (_statType == StatType.critChance) return critChance;
        else if (_statType == StatType.critPower) return critPower;
        else if (_statType == StatType.health) return maxHealth;
        else if (_statType == StatType.armor) return armor;
        else if (_statType == StatType.evasion) return evasion;
        else if (_statType == StatType.magicResistance) return magicResistance;
        else if (_statType == StatType.fireDamage) return fireDamage;
        else if (_statType == StatType.iceDamage) return iceDamage;
        else if (_statType == StatType.lightingDamage) return lightingDamage;

        return null;
    }

}
