using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PowerAttack_Skill : Skill
{
    [SerializeField] private UI_SkillTreeSlot powerAttackUnlockButton;

    [SerializeField] private List<GameObject> powerPrefabList;
    [SerializeField] private float powerSpeed;          // 能量波速度      
    [SerializeField] private float powerSize;           // 能量波大小
    [SerializeField] private float freezeTimeDuration; // 敌人僵直时间

    public GameObject ChargeFX;              //蓄力条
    public float maxChargeTime;       // 最大蓄力时间
    public float fullChargeTime;  // 最大蓄力持续时间
    public float chargeTime;          // 蓄力时间
    private float chargeRatio;        // 蓄力伤害比例

    public bool powerAttackUnlocked { get; private set; }

    powerAttack_Controller currentPowerAttack; // 当前激活的控制器

    private void UnlockPowerAttack()
    {
        if (powerAttackUnlockButton.unlocked)
            powerAttackUnlocked = true;
    }

    public override bool CanUseSkill()
    {
        return base.CanUseSkill();
    }

    public override void UseSkill()
    {
        base.UseSkill();
        PowerAttack();
    }

    protected override void Start()
    {
        base.Start();
        powerAttackUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockPowerAttack);
    }

    public void PowerAttack()
    {
        chargeRatio = chargeTime / maxChargeTime;

        if (chargeTime < maxChargeTime / 2)
        {
            GameObject powerAttackPrefab = Instantiate(powerPrefabList[0], player.transform.position, player.transform.rotation);
            currentPowerAttack = powerAttackPrefab.GetComponent<powerAttack_Controller>();
            currentPowerAttack.setupPowerAttack(player, freezeTimeDuration, powerSpeed * player.facingDir, chargeRatio);
            powerAttackPrefab.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f) * powerSize * (.5f + chargeRatio);
            Destroy(powerAttackPrefab, 1.5f);
        }
        else
        {
            GameObject powerAttackPrefab = Instantiate(powerPrefabList[1], player.transform.position, player.transform.rotation);
            currentPowerAttack = powerAttackPrefab.GetComponent<powerAttack_Controller>();
            currentPowerAttack.setupPowerAttack(player, freezeTimeDuration, powerSpeed * player.facingDir * 1.3f, chargeRatio);
            powerAttackPrefab.transform.localScale = new Vector3(1f, 1.5f, 1f) * powerSize * (.5f + chargeRatio);
            Destroy(powerAttackPrefab, 1.5f);
        }

    }

    protected override void CheckUnlock()
    {
        UnlockPowerAttack();
    }
}
