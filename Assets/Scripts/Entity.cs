using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{

    #region Components
    public Animator anim { get; private set; } //动画
    public Rigidbody2D rb { get; private set; } //碰撞体
    public SpriteRenderer sr { get; private set; }//渲染器
    public CharacterStats stats { get; private set; } //角色属性
    public CapsuleCollider2D cd { get; private set; } // 碰撞器
    #endregion

    [Header("Knockback info")] //击退参数
    [SerializeField] protected Vector2 knockbackPower = new Vector2(15, 12);  // 击退力度
    [SerializeField] protected Vector2 knockbackOffset = new Vector2(.5f, 2); // 击退偏移
    [SerializeField] protected float knockbackDuration = .1f; // 击退时间
    protected bool isKnocked; //击退标志

    [Header("Collision info")] //碰撞参数
    public Transform attackCheck; // 碰撞检测Transform
    public float attackCheckRadius = 1;// 攻击检测半径
    [SerializeField] protected Transform groundCheck; // 地面检测Transform
    [SerializeField] protected float groundCheckDistance = 1;  //检查物体是否在地面上的辅助线长度
    [SerializeField] protected Transform wallCheck; // 墙壁检测Transform
    [SerializeField] protected float wallCheckDistance = 1; //检查物体是否撞墙的辅助线长度
    [SerializeField] protected LayerMask whatIsGround; //检测地面图层

    public int konckbackDir { get; private set; } // 被击退方向
    public int facingDir { get; private set; } = 1; //物体面对的方向
    protected bool facingRight = true; //物体是否面向右边

    public System.Action onFlipped; // 翻转事件委托：当实体翻转时触发（用于通知UI等外部逻辑）

    protected virtual void Awake()
    {

    }

    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider2D>();
    }

    protected virtual void Update()
    {

    }

    // 实体减速
    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {

    }

    // 恢复默认速度
    protected virtual void ReturnDefaultSpeed()
    {
        anim.speed = 1;
    }

    //受到伤害的视觉效果
    public virtual void DamageImpact() => StartCoroutine("HitKnockback");

    // 击退方向
    public virtual void SetupKnockbackDir(Transform _damageDirection)
    {
        if (_damageDirection.position.x > transform.position.x)
            konckbackDir = -1;
        else if (_damageDirection.position.x < transform.position.x)
            konckbackDir = 1;
    }

    public void SetupKnockbackPower(Vector2 _knockbackPower) => knockbackPower = _knockbackPower;

    // 击退协程
    protected virtual IEnumerator HitKnockback()
    {
        isKnocked = true;

        float xOffset = Random.Range(knockbackOffset.x, knockbackOffset.y);

        rb.velocity = new Vector2((knockbackPower.x + xOffset) * konckbackDir, knockbackPower.y);

        yield return new WaitForSeconds(knockbackDuration);
        isKnocked = false;
        SetupZeroKnockbackPower();
    }

    // 设置击退为零
    protected virtual void SetupZeroKnockbackPower()
    {

    }

    #region Velocity
    public void SetZeroVelocity()
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector2(0, 0);
    }

    // 设置物体速度
    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector2(_xVelocity, _yVelocity);

        FlipController(_xVelocity);
    }
    #endregion

    #region Collision
    //RaycastHit2D Raycast(
    //Vector2 origin,        // 射线起点
    //Vector2 direction,     // 射线方向
    //float distance,        // 射线长度
    //int layerMask         // 检测的图层
    //)
    public virtual bool IsGroundDetected() => Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround); // 检测是否在地面上
    public virtual bool IsWallDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround); // 检测是否撞到墙壁

    //在Scene视图中绘制辅助图形（只在编辑器中可见，游戏运行时不可见）
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance)); // 绘制地面检测射线
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckDistance * facingDir, wallCheck.position.y)); // 绘制墙壁检测射线
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius); // 绘制攻击命中检测范围
    }
    #endregion

    #region Flip
    // 物体方向翻转
    public virtual void Flip()
    {
        facingDir = facingDir * -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);

        // 如果翻转事件有订阅者，触发事件（通知UI等翻转）
        if (onFlipped != null)
            onFlipped(); //等价onFlipped().Invoke();
    }

    // Player方向翻转控制器
    public virtual void FlipController(float _x)
    {
        if (_x > 0 && !facingRight)
            Flip();
        else if (_x < 0 && facingRight)
            Flip();
    }

    public virtual void SetupDefaultFacingDir(int _direction)
    {
        facingDir = _direction;

        if (facingDir == -1)
            facingRight = false;
    }

    #endregion

    // 角色死亡
    public virtual void Die()
    {

    }

}
