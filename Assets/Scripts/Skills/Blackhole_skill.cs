using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Blackhole_skill : Skill
{
    [SerializeField] private UI_SkillTreeSlot blackHoleUnlockButton;
    public bool blackholeUnlocked { get; private set; }
    [SerializeField] private int amountOfAttacks; // 黑洞触发的克隆攻击总次数
    [SerializeField] private float cloneAttackCooldown; // 两次克隆攻击之间的冷却时间
    [SerializeField] private float blackholeDuration;
    [Space]
    [SerializeField] private GameObject blackHolePrefab; // 黑洞预制体
    [SerializeField] private float maxSize; // 黑洞放大的最大尺寸
    [SerializeField] private float growSpeed; // 黑洞的放大速度
    [SerializeField] private float shrinkSpeed; // 黑洞的缩小速度

    Blackhole_Skill_Controller currentBlackhole; // 当前激活的黑洞控制器引用

    private void UnlockBlackhole()
    {
        if (blackHoleUnlockButton.unlocked)
            blackholeUnlocked = true;
    }

    public override bool CanUseSkill()
    {
        return base.CanUseSkill();
    }

    public override void UseSkill()
    {
        
        base.UseSkill();

        GameObject newBlackHole = Instantiate(blackHolePrefab, player.transform.position, Quaternion.identity); // 在玩家当前位置实例化黑洞预制体，

        currentBlackhole = newBlackHole.GetComponent<Blackhole_Skill_Controller>(); // 获取新生成黑洞对象的控制器组件，用于初始化参数

        currentBlackhole.SetupBlackhole(maxSize, growSpeed, shrinkSpeed, amountOfAttacks, cloneAttackCooldown, blackholeDuration); // 调用黑洞控制器的初始化方法，传递配置参数

        AudioManager.instance.PlaySFX(7, player.transform);
;    }

    protected override void Start()
    {
        base.Start();

        blackHoleUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockBlackhole);
    }

    protected override void Update()
    {
        base.Update();
    }

    // 判断黑洞技能是否完成
    public bool SkillCompleted()
    {
        if (!currentBlackhole) // 无当前黑洞控制器：技能未激活
            return false;

        if (currentBlackhole.playerCanExitState) // 通过标记表示玩家进入可退出状态
        {
            currentBlackhole = null; // 清空黑洞控制器引用，避免重复检测
            return true;
        }

        return false;
    }

    //获取黑洞的范围
    public float GetBlackholeRadius()
    {
        return maxSize / 2;
    }

    // 解锁技能检查
    protected override void CheckUnlock()
    {
        UnlockBlackhole();
    }
}
