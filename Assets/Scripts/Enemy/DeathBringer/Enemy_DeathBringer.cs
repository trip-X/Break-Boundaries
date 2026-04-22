using UnityEngine;

public class Enemy_DeathBringer : Enemy
{
    public bool bossFightBegun; // 战斗开始标志

    [Header("Spell cast details")]
    [SerializeField] private GameObject spellPrefab;    // 法术预制体
    public int amountOfSpells;  // 单次施法的法术数量
    public float spellCooldown; // 单个法术之间的冷却时间
    public float lastTimeCast;  // 上次施法的时间戳
    [SerializeField] private float spellStateCooldown;  // 施法状态整体冷却
    [SerializeField] private Vector2 spellOffSet;       // 法术生成位置相对玩家的偏移量

    [Header("Teleport details")]
    [SerializeField] private BoxCollider2D area;            // 瞬移范围
    [SerializeField] private Vector2 surroundingCheckSize;  // 瞬移位置周围检测盒大小
    public float chanceToTeleport;                          // 瞬移触发概率
    public float defaultChanceToTeleport = 25;              // 默认瞬移概率


    #region States

    public DeathBringerIdelState idleState { get; private set; }
    public DeathBringerBattleState battleState { get; private set; }
    public DeathBringerAttackState attackState { get; private set; }
    public DeathBringerDeadState deadState { get; private set; }
    public DeathBringerTeleportState teleportState { get; private set; }
    public DeathBringerSpellCastState spellCastState { get; private set; }

    #endregion

    protected override void Awake()
    {
        base.Awake();

        SetupDefaultFacingDir(-1);

        idleState = new DeathBringerIdelState(this, stateMachine, "Idle", this);
        battleState = new DeathBringerBattleState(this, stateMachine, "Move", this);
        attackState = new DeathBringerAttackState(this, stateMachine, "Attack", this);
        deadState = new DeathBringerDeadState(this, stateMachine, "Idle", this);
        teleportState = new DeathBringerTeleportState(this, stateMachine, "Teleport", this);
        spellCastState = new DeathBringerSpellCastState(this, stateMachine, "SpellCast", this);
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }

    // Boss死亡
    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }

    // BOSS施法
    public void CastSpell()
    {
        Player player = PlayerManager.instance.player;
        float xOffset = 0;

        // 法术X轴偏移
        if (player.rb.velocity.x != 0)
            xOffset = player.facingDir * spellOffSet.x;

        // 计算法术生成最终位置,玩家位置 + 偏移量
        Vector3 spellPosition = new Vector3(player.transform.position.x + xOffset, player.transform.position.y + spellOffSet.y);

        GameObject newSpell = Instantiate(spellPrefab, spellPosition, Quaternion.identity);

        newSpell.GetComponent<DeathBringerSpell_Controller>().SetupSpell(stats);
    }

    // BOSS瞬移位置查找
    public void FindPosition()
    {
        float x = Random.Range(area.bounds.min.x + 3, area.bounds.max.x - 3);
        float y = Random.Range(area.bounds.min.y + 3, area.bounds.max.y - 3);

        transform.position = new Vector3(x, y); // 先将敌人位置设为随机坐标
        transform.position = new Vector3(transform.position.x, transform.position.y - GroundBelow().distance + (cd.size.y / 2));// 修正Y轴位置：将敌人对齐到地面（+碰撞体半高防止穿墙）

        // 如果检测不到地面 或 位置周围有障碍物 → 递归重新查找位置
        if (!GroundBelow() || SomethingIsAround())
        {
            FindPosition();
        }
    }

    // 向下射线检测地面
    private RaycastHit2D GroundBelow() => Physics2D.Raycast(transform.position, Vector2.down, 100, whatIsGround);

    // 检测瞬移位置周围是否有障碍物
    private bool SomethingIsAround() => Physics2D.BoxCast(transform.position, surroundingCheckSize, 0, Vector2.zero, 0, whatIsGround);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y - GroundBelow().distance));
        Gizmos.DrawWireCube(transform.position, surroundingCheckSize);
    }

    // 检查是否触发瞬移
    public bool CanTeleport()
    {
        if (Random.Range(0, 100) <= chanceToTeleport)
        {
            chanceToTeleport = defaultChanceToTeleport;
            return true;
        }
        return false;
    }

    // 检查是否可以进入施法状态
    public bool CanDoSpellCast()
    {
        if (Time.time >= lastTimeCast + spellStateCooldown)
        {
            return true;
        }
        return false;
    }

   

}
