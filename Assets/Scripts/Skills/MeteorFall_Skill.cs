using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MeteorFall_Skill : Skill
{
    [SerializeField] private UI_SkillTreeSlot meteorFallUnlockButton;
    public bool meteorFallUnlocked { get; private set; }


    [SerializeField] private List<GameObject>  meteorPrefabList;   // 流星预制体列表
    [SerializeField] private float skillDuration;       // 流星持续时间
    [SerializeField] private float meteorAmount;        // 流星数量
    [SerializeField] private float meteorSize;          // 流星大小
    [SerializeField] private float meteorSpeed;         // 流星下落速度
    [SerializeField] private float Xmax;           // 流星下落X轴范围
    [SerializeField] private float Xmin;
    [SerializeField] private float freezeTimeDuration; // 敌人僵直时间

    MeteorFall_Skill_Controller currentMeteorFall; // 当前激活的控制器

    public bool finish;    // 技能完成标记
    

    private void UnlockMeteorFall()
    {
        if (meteorFallUnlockButton.unlocked)
            meteorFallUnlocked = true;
    }

    public override bool CanUseSkill()
    {
        return base.CanUseSkill();
    }

    public override void UseSkill()
    {
        base.UseSkill();

        StartCoroutine(CreateMeteorFallCoroutine());
    }


    protected override void Start()
    {
        base.Start();
        meteorFallUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockMeteorFall);
    }


    private IEnumerator CreateMeteorFallCoroutine()
    {
        if (meteorAmount <= 0 || skillDuration <= 0)
            yield break;

        float spawnInterval = skillDuration / meteorAmount;
        int spawnedCount = 0;

        while (spawnedCount < meteorAmount)
        {
            int metorIndex = Random.Range(0, meteorPrefabList.Count);   

            GameObject randomMeteorPrefab = meteorPrefabList[metorIndex];   // 随机选择流星预制体

            Vector2 randomPos = new Vector2(player.transform.position.x + Random.Range(Xmin, Xmax), player.transform.position.y);   // 随机选择位置生成流星

            GameObject meteor = Instantiate(randomMeteorPrefab, randomPos, Quaternion.identity);

            currentMeteorFall = meteor.GetComponent<MeteorFall_Skill_Controller>();
            currentMeteorFall.setupMeteor(player, freezeTimeDuration, meteorSpeed);

            // 调整大小
            if (metorIndex == 1)
                meteor.transform.localScale = new Vector3(.5f, .5f, .5f) * meteorSize;
            else
                meteor.transform.localScale = new Vector3(3, 3, 3) * meteorSize;

            
            meteor.transform.Rotate(0, 0, 270); // 调整方向

            spawnedCount++;

            if (spawnedCount < meteorAmount)
            {
                yield return new WaitForSeconds(spawnInterval);
            }
        }

        finish = true;
    }


    
    public bool SkillCompleted()
    {
        if (!currentMeteorFall) // 无当前控制器：技能未激活
            return false;

        if (finish)
        {
            currentMeteorFall = null; // 清空控制器引用，避免重复检测
            return true;
        }

        return false;
    }


    protected override void CheckUnlock()
    {
        UnlockMeteorFall();
    }


}
