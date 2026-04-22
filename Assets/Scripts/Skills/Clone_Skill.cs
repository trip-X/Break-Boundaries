using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clone_Skill : Skill
{
    [Header("Clone info")]
    [SerializeField] private float attackMultiplier; // 当前分身攻击倍率
    [SerializeField] private GameObject clonePrefab; // 分身预制体
    [SerializeField] private float cloneDuration; // 分身持续时间
    [Space]

    [Header("Clone attack")]
    [SerializeField] private UI_SkillTreeSlot cloneAttackUnlockButton;
    [SerializeField] private float cloneAttackMultiplier; // 分身攻击倍率
    [SerializeField] private bool canAttack; //分身是否攻击

    [Header("Aggresive clone")]
    [SerializeField] private UI_SkillTreeSlot aggresiveCloneUnlockButton;
    [SerializeField] private float aggresiveCloneAttackMultiplier; // 分身攻击倍率
    public bool canApplyOnHitEffect { get; private set; }

    [Header("Multiple clone")]
    [SerializeField] private UI_SkillTreeSlot multipleUnlockButton;
    [SerializeField] private float multiCloneAttackMultiplier; // 分身攻击倍率
    [SerializeField] private bool canDuplicateClone;// 分身攻击时是否创建多重分身攻击
    [SerializeField] private float chanceToDuplicate;//分身攻击时创建多重分身攻击的概率

    [Header("Crystal instead of clone")]
    [SerializeField] private UI_SkillTreeSlot crystalInsteadUnlockButton;
    public bool crystalInsteadOfClone; //用晶体攻击代替分身攻击

    protected override void Start()
    {
        base.Start();

        cloneAttackUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockCloneAttack);
        aggresiveCloneUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockAggresiveClone);
        multipleUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockMultiClone);
        crystalInsteadUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockCrystalInstead);
    }

    // 解锁技能检查
    protected override void CheckUnlock()
    {
        UnlockCloneAttack();
        UnlockAggresiveClone();
        UnlockMultiClone();
        UnlockCrystalInstead();
    }

    #region Unlock region

    private void UnlockCloneAttack()
    {
        if (cloneAttackUnlockButton.unlocked)
        { 
            canAttack = true;
            attackMultiplier = cloneAttackMultiplier;
        }
    }

    private void UnlockAggresiveClone()
    {
        if (aggresiveCloneUnlockButton.unlocked)
        { 
            canApplyOnHitEffect = true;
            attackMultiplier = aggresiveCloneAttackMultiplier;
        }
    }

    private void UnlockMultiClone()
    {
        if (multipleUnlockButton.unlocked)
        {
            canDuplicateClone = true;
            attackMultiplier = multiCloneAttackMultiplier;
        }
    }

    private void UnlockCrystalInstead()
    {
        if (crystalInsteadUnlockButton.unlocked)
            crystalInsteadOfClone = true;
    }

    #endregion

    public void CreateClone(Transform _clonePosition, Vector3 _offset)
    {
        if (crystalInsteadOfClone)
        {
            SkillManager.instance.crystal.CreateCrystal(); //用晶体攻击代替分身攻击
            return;
        }

        //Instantiate 是 Unity 引擎的内置核心方法，作用是根据传入的预制体（Prefab）模板，在游戏场景中创建一个全新的游戏对象（GameObject）
        // 最简形式：仅传预制体，新对象生成在世界坐标 (0,0,0)，旋转为默认值 (0,0,0)
        // Instantiate(clonePrefab);
        // 常用形式：指定生成位置 + 旋转角度（比如之前的 Sword 生成逻辑）
        // Instantiate(clonePrefab, 生成位置, 旋转角度);
        // 示例：在 spawnPoint 位置生成，继承 spawnPoint 的旋转
        // Instantiate(clonePrefab, spawnPoint.position, spawnPoint.rotation);

        GameObject newClone = Instantiate(clonePrefab);

        newClone.GetComponent<Clone_Skill_Controller>().SetupClone(_clonePosition, cloneDuration, canAttack, _offset, FindClosesEnemy(newClone.transform), canDuplicateClone, chanceToDuplicate, player, attackMultiplier);
    }

    //在反击后敌人僵直的位置创建分身攻击
    public void CreateCLoneWithDelay(Transform _enemyTransform)
    {
        StartCoroutine(CloneDelayCoroutine(_enemyTransform, new Vector3(1.2f * player.facingDir, 0))); 
    }

    //延迟创建分身攻击
    private IEnumerator CloneDelayCoroutine(Transform _transform, Vector3 _offset)
    {
        yield return new WaitForSeconds(.4f);
        CreateClone(_transform, _offset);
    }
}
