using UnityEngine;
using UnityEngine.UI;


public enum SwordType // 飞剑技能的类型
{ 
    Regular,    // 普通，直接插在敌人身上
    Bounce,     // 弹跳，在多名敌人之间弹跳后返回
    Pierce,     // 穿刺，可穿刺多名敌人
    Spin        // 选择，飞出后持续旋转打击 
}
public class Sword_Skill : Skill
{
    public SwordType swordType = SwordType.Regular;

    [Header("Bounce info")]
    [SerializeField] private UI_SkillTreeSlot bounceUnlockButton;
    [SerializeField] private int bounceAmount;   // 飞剑弹跳次数
    [SerializeField] private float bounceGravity;// 重力
    [SerializeField] private float bounceSpeed; // 剑在敌人之间的弹跳速度

    [Header("Pierce info")]
    [SerializeField] private UI_SkillTreeSlot pierceUnlockButton;
    [SerializeField] private int pierceAmount;  //飞剑穿刺数量
    [SerializeField] private float pierceGravity;// 重力

    [Header("Spin info")]
    [SerializeField] private UI_SkillTreeSlot spinUnlockButton;
    [SerializeField] private float hitCooldown = .3f;   // 飞剑旋转
    [SerializeField] private float maxTravelDistance;   // 飞剑旋转的最大移动距离
    [SerializeField] private float spinDuration;// 飞剑旋转的持续时间
    [SerializeField] private float spinGravity;// 重力


    [Header("Skill info")] // 技能参数
    [SerializeField] private UI_SkillTreeSlot swordUnlockButton;
    public bool swordUnlocked { get; private set; }
    [SerializeField] private GameObject swordPrefab; //技能物体(剑)的预制体
    [SerializeField] private Vector2 launchForce; //剑的初始发射力向量
    [SerializeField] private float swordGravity; // 重力
    [SerializeField] private float freezeTimeDuration; //敌人被飞剑攻击的僵直时间
    [SerializeField] private float returnSpeed; //技能物体（剑）返回玩家的移动速度

    [Header("Aim dots")] // 瞄准点参数
    [SerializeField] private int numberOfDots; // 轨迹点的数量
    [SerializeField] private float spaceBetweenDots; // 轨迹点之间的间距
    [SerializeField] private GameObject dotPrefab; // 轨迹点的预制体
    [SerializeField] private Transform dotsParent; // 轨迹点的父物体(用于定位Player)

    [Header("Passive skills")]
    [SerializeField] private UI_SkillTreeSlot timeStopUnlockButton;
    public bool timeStopUnlocked { get; private set; }
    [SerializeField] private UI_SkillTreeSlot vulnerableUnlockButton;
    public bool vulnerableUnlocked { get; private set; }

    private Vector2 finalDir; // 最终的剑发射方向向量（由瞄准方向和launchForce计算得出）
    private GameObject[] dots; // 存储所有轨迹点对象的数组

    protected override void Start()
    {
        base.Start();

        GenerateDots();

        SetupGravity();

        swordUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockSword);
        timeStopUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockTimeStop);
        vulnerableUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockVulnerable);
        bounceUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockBounceSword);
        pierceUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockPierceSword);
        spinUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockSpinSword);
        
    }

    // 解锁技能检查
    protected override void CheckUnlock()
    {
        UnlockSword();
        UnlockBounceSword();
        UnlockSpinSword();
        UnlockPierceSword();
        UnlockTimeStop();
    }

    private void SetupGravity()
    {
        if (swordType == SwordType.Bounce)
            swordGravity = bounceGravity;
        else if (swordType == SwordType.Pierce)
            swordGravity = pierceGravity;
        else if (swordType == SwordType.Spin)
            swordGravity = spinGravity;
    }

    protected override void Update()
    {
        base.Update();

        // 由于AimDirection() 返回的是带长度的原始向量，如果直接乘以 launchForce，
        // 则导致鼠标离玩家越远 → 向量长度越长 → 飞剑初速度越大（飞的越快、越远）
        // 则导致鼠标离玩家越近 → 向量长度越短 → 飞剑初速度越小（飞的越慢、越近）；
        // AimDirection().normalized 都是「长度 = 1」的单位向量，只保留「方向」，消除了 “鼠标距离” 对发射力度的干扰。
        // 拆分 x/y 轴分别乘以 launchForce.x/y,使得可以独立调整「水平发射力度」和「垂直发射力度」。
        if (Input.GetKeyUp(KeyCode.Mouse1)) // 检测鼠标右键抬起：确定最终的发射方向
            finalDir = new Vector2(
                AimDirection().normalized.x * launchForce.x,  // 水平方向：归一化方向 × 水平发射力度
                AimDirection().normalized.y * launchForce.y); // 垂直方向：归一化方向 × 垂直发射力度

        // 检测鼠标右键按住：实时更新轨迹点位置
        if (Input.GetKey(KeyCode.Mouse1))
        {
            // 计算并设置每个轨迹点的位置（基于时间步长i * spaceBetweenDots）
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].transform.position = DotsPosition(i * spaceBetweenDots);
            }
        }
    }

    public void CreateSword()
    {
        GameObject newSword = Instantiate(swordPrefab, player.transform.position, transform.rotation);// 在玩家位置实例化剑预制体，保持当前旋转
        Sword_Skill_Controller newSwordScript = newSword.GetComponent<Sword_Skill_Controller>();  // 获取新生成剑的控制器脚本引用

        if (swordType == SwordType.Bounce)
            newSwordScript.SetupBounce(true, bounceAmount, bounceSpeed);
        else if (swordType == SwordType.Pierce)
            newSwordScript.SetupPierce(pierceAmount);
        else if (swordType == SwordType.Spin)
            newSwordScript.SetupSpin(true, maxTravelDistance, spinDuration, hitCooldown);

        newSwordScript.SetupSword(finalDir, swordGravity, player, freezeTimeDuration, returnSpeed);// 调用剑控制器的初始化方法，设置发射方向、重力、关联玩家

        player.AssignNewSword(newSword);// 调用player的AssignNewSword方法，将新生成的剑绑定给玩家

        DotsActive(false);  // 关闭轨迹点显示
    }

    #region Unlock region
    private void UnlockTimeStop()
    {
        if (timeStopUnlockButton.unlocked)
            timeStopUnlocked = true;
    }

    private void UnlockVulnerable()
    {
        if (vulnerableUnlockButton.unlocked)
            vulnerableUnlocked = true;
    }

    private void UnlockSword()
    {

        if (swordUnlockButton.unlocked)
        {
            swordType = SwordType.Regular;
            swordUnlocked = true;
        }
    }

    private void UnlockBounceSword()
    {
        if (bounceUnlockButton.unlocked)
            swordType = SwordType.Bounce;
    }

    private void UnlockPierceSword()
    {
        if (pierceUnlockButton.unlocked)
            swordType = SwordType.Pierce;
    }

    private void UnlockSpinSword()
    {
        if (spinUnlockButton.unlocked)
            swordType = SwordType.Spin;
    }
    #endregion

    #region Aim region
    public Vector2 AimDirection()
    {
        Vector2 playerPosition = player.transform.position; // 获取玩家的世界坐标
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); // 将鼠标屏幕坐标转换为世界坐标
        Vector2 direction = mousePosition - playerPosition;// 计算鼠标与玩家的方向向量

        return direction;
    }

    // 控制轨迹点显示/隐藏
    public void DotsActive(bool _isActive)
    {
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].SetActive(_isActive);
        }
    }

    // 轨迹点初始化
    private void GenerateDots()
    {
        // 初始化轨迹点数组，长度为设定的numberOfDots
        dots = new GameObject[numberOfDots];


        for (int i = 0; i < numberOfDots; i++)
        {
            dots[i] = Instantiate(dotPrefab, player.transform.position, Quaternion.identity, dotsParent);// 在玩家位置实例化轨迹点预制体，设置父物体为dotsParent，初始隐藏
            dots[i].SetActive(false);// 初始状态隐藏轨迹点
        }
    }

    // 计算单个轨迹点位置的方法,t为时间步长
    private Vector2 DotsPosition(float t)
    {
        // 抛物线公式：位置 = 初始位置 + 初速度*时间 + 0.5*重力*时间^2
        // 此处初速度 = 瞄准方向归一化 * 发射力；重力 = Physics2D.gravity * 剑的重力缩放
        Vector2 position = (Vector2)player.transform.position + new Vector2(
            AimDirection().normalized.x * launchForce.x,
            AimDirection().normalized.y * launchForce.y) * t + .5f * (Physics2D.gravity * swordGravity) * (t * t);

        return position;
    }
    #endregion 
}
