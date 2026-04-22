using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Crystal_Skill : Skill
{
    [SerializeField] private float crystalDuration; //水晶存在的持续时间
    [SerializeField] private GameObject crystalPrefab; //水晶预制体
    private GameObject currentCrystal; // 生成的水晶对象

    [Header("Crystal simple")]
    [SerializeField] private UI_SkillTreeSlot unlockCrystalButton;
    public bool crystalUnlocked { get; private set; }

    [Header("Crystal mirage")]
    [SerializeField] private UI_SkillTreeSlot unlockCloneInsteadButton;
    [SerializeField] private bool cloneInsteadOfCrystal; // 是否在与水晶体互换时创建分身攻击敌人

    [Header("Explosive crystal")]
    [SerializeField] private UI_SkillTreeSlot unlockExplosiveButton;
    [SerializeField] private float explisoveCooldown;
    [SerializeField] private bool canExplode; // 水晶体是否爆炸

    [Header("Moving crystal")]
    [SerializeField] private UI_SkillTreeSlot unlockMovingCrystalButton;
    [SerializeField] private bool canMoveToEnemy; // 水晶体是否能移动（配合水晶体爆炸）
    [SerializeField] private float moveSpeed;  // 水晶体移动速度

    [Header("Multi stacking crystal")]
    [SerializeField] private UI_SkillTreeSlot unlockMultiStackButton;
    [SerializeField] private bool canUseMultiStacks; // 是否一次释放多水晶
    [SerializeField] private int amountOfStacks; // 一次释放多水晶的数量
    [SerializeField] private float multiStackCooldown; // 多水晶的冷却时间
    [SerializeField] private float useTimeWindow; // 多水晶的使用时间窗口（超过时间窗口则进入冷却）
    [SerializeField] private List<GameObject> crystalLeft = new List<GameObject>();  // 多水晶中存放还没用水晶

    protected override void Start()
    {
        base.Start();

        unlockCrystalButton.GetComponent<Button>().onClick.AddListener(UnlockCrystal);
        unlockCloneInsteadButton.GetComponent<Button>().onClick.AddListener(UnlockCrystalMirage);
        unlockExplosiveButton.GetComponent<Button>().onClick.AddListener(UnlockExplosiveCrystal);
        unlockMovingCrystalButton.GetComponent<Button>().onClick.AddListener(UnlockMovingCrystal);
        unlockMultiStackButton.GetComponent<Button>().onClick.AddListener(UnlockMultiStack);
    }

    // 解锁技能检查
    protected override void CheckUnlock()
    {
        UnlockCrystal();
        UnlockCrystalMirage();
        UnlockExplosiveCrystal();
        UnlockMovingCrystal();
        UnlockMultiStack();
    }

    #region Unlock skill region
    private void UnlockCrystal()
    {
        if (unlockCrystalButton.unlocked)
            crystalUnlocked = true;
    }

    private void UnlockCrystalMirage()
    {
        if (unlockCloneInsteadButton.unlocked)
            cloneInsteadOfCrystal = true;
    }

    private void UnlockExplosiveCrystal()
    {
        if (unlockExplosiveButton.unlocked)
        { 
            canExplode = true;
            cooldown = explisoveCooldown;
        }
    }

    private void UnlockMovingCrystal()
    {
        if (unlockMovingCrystalButton.unlocked)
            canMoveToEnemy = true;
    }

    private void UnlockMultiStack()
    {
        if (unlockMultiStackButton.unlocked)
            canUseMultiStacks = true;
    }
    #endregion

    public override bool CanUseSkill()
    {
        if (currentCrystal == null)
        {
            if (cooldowmTimer < 0)
            {
                UseSkill();
                cooldowmTimer = cooldown;
                return true;
            }
            else
            {
                player.fx.CreatePopUpText("冷却中", Color.white);
                return false;
            }
        }
        UseSkill();
        return true;
    }

    public override void UseSkill()
    {
        // 检查是否可以使用多堆叠水晶，若可以则直接返回（不走单水晶逻辑）
        if (CanUseMultiCrystal())
            return;

        // 单水晶逻辑：当前无水晶时生成新水晶
        if (currentCrystal == null)
        {
            CreateCrystal();
        }
        else
        {
            // 若水晶可移动，则不执行后续换位逻辑（避免冲突）
            if (canMoveToEnemy)
                return;

            // 玩家与水晶换位
            Vector2 playerPos = player.transform.position;
            player.transform.position = currentCrystal.transform.position;
            currentCrystal.transform.position = playerPos;

            // 若启用幻影功能（水晶体互换时创建分身攻击敌人）
            if (cloneInsteadOfCrystal)
            {
                SkillManager.instance.clone.CreateClone(currentCrystal.transform, Vector3.zero);
                Destroy(currentCrystal);
            }
            // 未启用幻影功能时，结束水晶生命周期（爆炸/销毁）
            else
            { 
                currentCrystal.GetComponent<Crystal_Skill_Controller>()?.FinishCrystal();
            }
        }
    }

    // 生成新水晶
    public void CreateCrystal()
    {
        currentCrystal = Instantiate(crystalPrefab, player.transform.position, Quaternion.identity); // 在玩家位置实例化水晶预制体
        Crystal_Skill_Controller currentCrystalScript = currentCrystal.GetComponent<Crystal_Skill_Controller>(); // 获取水晶控制器脚本
        currentCrystalScript.SetupCrystal(crystalDuration, canExplode, canMoveToEnemy, moveSpeed, FindClosesEnemy(currentCrystal.transform), player); // 初始化水晶参数
        
    }

    // 水晶随机攻击范围内的敌人
    public void CurrentCrystalChooseRandomTarget() => currentCrystal.GetComponent<Crystal_Skill_Controller>().ChooseRandomEnemy();

    //多水晶逻辑
    private bool CanUseMultiCrystal()
    {
        if (canUseMultiStacks)
        {
            if (crystalLeft.Count > 0)
            {
                // 这边是==的理由是因为在发射第一个水晶的时候，先执行这行语句，然后再执行发射水晶的代码，对crystalLeft进行移除。
                // 所以就是当发射第一个时就要执行ResetAbility函数了，如果是<的话就说明已经发射第二颗才开始执行ResetAbility函数。
                if (crystalLeft.Count == amountOfStacks) 
                    Invoke("ResetAbility", useTimeWindow);

                //多水晶连续发射逻辑
                cooldown = 0;  //防止还有crystal剩余时，想要连续发射结果进入冷却了
                GameObject crystalToSpawn = crystalLeft[crystalLeft.Count - 1]; // 获取列表最后一个水晶预制体
                GameObject newCrystal = Instantiate(crystalToSpawn, player.transform.position, Quaternion.identity); // 在玩家位置实例化该水晶预制体
                crystalLeft.Remove(crystalToSpawn);// 从剩余列表中移除已使用的水晶预制体
                newCrystal.GetComponent<Crystal_Skill_Controller>().SetupCrystal(crystalDuration, canExplode, canMoveToEnemy, moveSpeed, FindClosesEnemy(newCrystal.transform), player);// 初始化新生成水晶的参数

                if (crystalLeft.Count <= 0) //水晶发射完了
                {
                    cooldown = multiStackCooldown; //触发冷却
                    RefilCrystal(); //装填水晶
                }
            return true;

            }
        }

        return false;
    }

    //装填水晶
    private void RefilCrystal()
    {
        int amountToAdd = amountOfStacks - crystalLeft.Count;

        for (int i = 0; i < amountToAdd; i++)
        {
            crystalLeft.Add(crystalPrefab);
        }
    }

    //重置技能
    private void ResetAbility()
    {
        if (cooldowmTimer > 0) // 防止技能已经在冷却状态下再次冷却
            return;

        cooldowmTimer = multiStackCooldown;
        RefilCrystal();
    }
}
