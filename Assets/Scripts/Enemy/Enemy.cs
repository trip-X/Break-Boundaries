using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EntityFX))]
[RequireComponent(typeof(ItemDrop))]
public class Enemy : Entity
{
    [SerializeField] protected LayerMask whatIsPlayer;

    [Header("Stunned info")] //弹反僵直参数
    public float stunDuration = 1; // 僵直持续时间
    public Vector2 stunDirection = new Vector2(10, 12); // 僵直击退力度
    protected bool canBeStunned; // 进入僵直状态标志
    [SerializeField] protected GameObject counterImage; // 弹反提示信号

    [Header("Move info")] //移动参数
    public float moveSpeed; //移动速度
    public float idleTime; // 闲置状态持续时间
    public float battleTime; // 战斗状态超时时间
    private float defaultMoveSpeed; //用于暂时储存当前单位的移动速度

    [Header("Attack info")]// 攻击参数
    public float agroDistance = 2;
    public float attackDistance = 1.5f; // 攻击触发距离
    public float attackCooldown = .4f; // 攻击冷却时间
    public float minAttackCooldown = .3f; // 最短攻击冷却时间（快慢刀）
    public float maxAttackCooldown = .7f; // 最长攻击冷却时间（快慢刀）
    [HideInInspector] public float lastTimeAttacked; // 上次攻击时间

    public EntityFX fx { get; private set; } //效果
    public EnemyStateMachine stateMachine { get; private set; }
    public string lastAnimBoolName { get; private set; } //上一个状态Anim的标记

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();

        // 保存默认速度（用于减速后恢复）
        defaultMoveSpeed = moveSpeed;
    }

    protected override void Start()
    {
        base.Start();
        fx = GetComponent<EntityFX>();
    }

    protected override void Update()
    {
        base.Update();

        stateMachine.currentState.Update();
    }

    // 减速
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        anim.speed = anim.speed * (1 - _slowPercentage);

        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    // 恢复速度
    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defaultMoveSpeed;
    }

    public virtual void AssignLastAnimName(string _lastAnimBoolName) => lastAnimBoolName = _lastAnimBoolName;

    public virtual void FreezeTime(bool _timeFrozen) //僵直
    {
        if (_timeFrozen)
        {
            moveSpeed = 0;
            anim.speed = 0;
        }
        else
        {
            moveSpeed = defaultMoveSpeed;
            anim.speed = 1;
        }
    }

    // 敌人僵直外部调用方法
    public virtual void FreezeTimerFor(float _duration) => StartCoroutine(FreezeTimerCoroutine(_duration));

    protected virtual IEnumerator FreezeTimerCoroutine(float _seconds)
    {
        FreezeTime(true);

        yield return new WaitForSeconds(_seconds);

        FreezeTime(false);
    }

    #region Counter Attack Window
    public virtual void OpenCounterAttackWindow()
    {
        canBeStunned = true;
        counterImage.SetActive(true);
    }

    public virtual void CloseCounterAttackWindow()
    {
        canBeStunned = false;
        counterImage.SetActive(false);
    }
    #endregion

    public virtual bool CanBeStunned()
    {
        if (canBeStunned)
        {
            CloseCounterAttackWindow();
            return true;
        }

        return false;
    }

    public virtual void AnimationFinishTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    public virtual void AnimationSpecialAttackTrigger()
    { 
        
    }

    public virtual RaycastHit2D IsPlayerDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, 30, whatIsPlayer); // 检测是否发现Player

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + attackDistance * facingDir, transform.position.y)); // 绘制触发攻击检测范围
    }
}
