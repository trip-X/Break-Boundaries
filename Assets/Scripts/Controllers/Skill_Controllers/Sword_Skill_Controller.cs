using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class Sword_Skill_Controller : MonoBehaviour
{
    private Animator anim; // 动画控制器组件引用，用于控制剑的旋转动画
    private Rigidbody2D rb; // 2D刚体组件引用，用于控制剑的物理运动（速度、重力等）
    private CircleCollider2D cd; // 圆形碰撞体组件引用，用于检测剑的碰撞
    private Player player; // 玩家脚本/对象引用，用于关联剑的归属和返回目标

    private bool canRotate = true; // 控制剑是否可以跟随运动方向旋转的标记
    private bool isReturning;  // 控制剑是否进入"返回玩家"状态的标记

    private float returnSpeed; //技能物体（剑）返回玩家的移动速度
    private float freezeTimeDuration; // 敌人被飞剑攻击后的僵直时间

    [Header("Pierce info")] // 穿刺飞剑参数
    private float pierceAmount; // 穿刺数量

    [Header("Bounce info")] // 弹跳飞剑参数
    private float bounceSpeed; // 剑在敌人之间的弹跳速度
    private bool isBouncing; // 是否在弹跳
    private int bounceAmount; // 弹跳次数
    private List<Transform> enemyTarget; // 弹跳的敌人目标
    private int targetIndex; // 当前弹跳目标Index

    [Header("Spin info")] //旋转飞剑参数
    private float maxTravelDistance; // 飞剑旋转的最大移动距离
    private float spinDuration; // 飞剑旋转的持续时间
    private float spinTimer; // 飞剑旋转计时器
    private bool wasStopped;  // 标记飞剑旋转是否已停止移动
    private bool isSpinning; // 进入飞剑旋转的标志

    private float hitTimer;  // 飞剑旋转的攻击冷却计时器
    private float hitCooldown; // 飞剑旋转的冷却时间
    private float spinDirection; //飞剑旋转的移动方向


    private void Awake()
    {
        //初始化组件引用
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        cd = GetComponent<CircleCollider2D>();
    }

    private void DestroySword()
    {
        Destroy(gameObject);
    }

    // 剑的初始化方法，由Sword_Skill调用，设置飞行方向、重力和关联玩家
    // _dir: 剑的初始飞行速度向量;_gravityScale: 剑的重力缩放值;_player: 关联的玩家对象
    public void SetupSword(Vector2 _dir, float _gravityScale, Player _player, float _freezeTimeDuration, float _returnSpeed)
    {
        player = _player;
        rb.velocity = _dir;
        rb.gravityScale = _gravityScale;
        freezeTimeDuration = _freezeTimeDuration;
        returnSpeed = _returnSpeed;

        if (pierceAmount <= 0)
            anim.SetBool("Rotation", true); //开启剑的旋转动画

        spinDirection = Mathf.Clamp(rb.velocity.x, -1, 1); // 限制刚体速度的X轴范围为-1至1，作为旋转技能的移动方向基准

        Invoke("DestroySword", 7); //相隔一定时间销毁飞剑，以防止剑丢的太远回不来
    }

    //飞剑弹跳初始化
    public void SetupBounce(bool _isBouncing, int _amountOfBounce, float _bounceSpeed)
    {
        isBouncing = _isBouncing;
        bounceAmount = _amountOfBounce;
        bounceSpeed = _bounceSpeed;

        enemyTarget = new List<Transform>(); //由于enemyTarget时私有的，需要自行创建，如果时公有的则Unity会创建
    }

    //飞剑穿刺初始化
    public void SetupPierce(int _pierceAmount)
    {
        pierceAmount = _pierceAmount;
    }

    //飞剑旋转初始化
    public void SetupSpin(bool _isSpinning, float _maxTravelDistance, float _spinDuration, float _hitCooldown)
    {
        isSpinning = _isSpinning;
        maxTravelDistance = _maxTravelDistance;
        spinDuration = _spinDuration;
        hitCooldown = _hitCooldown;
    }

    // 触发剑返回玩家
    public void ReturnSword()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeAll; //固定剑的位置
        transform.parent = null; // 解除剑的父物体绑定（之前碰撞到敌人后父物体是敌人，需解除才能返回）
        isReturning = true; // 标记剑进入返回状态
    }

    private void Update()
    {
        if (canRotate)
            transform.right = rb.velocity; // 如果允许朝运动方向旋转, 将剑的右方向朝向运动速度方向（让剑始终指向飞行方向）

        if (isReturning)
        {
            // 逐帧移动剑到玩家位置：以returnSpeed的速度向玩家靠近（Time.deltaTime保证帧率无关）
            //MoveTowards(起点, 终点, 每帧允许移动的最大距离) 
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, returnSpeed * Time.deltaTime);

            // 检测剑与玩家的距离,如果小于接收距离，调用player的ClearTheSword方法回收技能物体(剑)
            if (Vector2.Distance(transform.position, player.transform.position) < 0.5)
                player.CatchTheSword();
        }

        if (isBouncing && enemyTarget.Count > 0)
        {
            BounceLogic();
        }

        if (isSpinning)
        {
            SpinLogic();
        }


    }


    // 飞剑选择逻辑
    private void SpinLogic()
    {
        // 如果剑与玩家的距离超过最大移动距离，且未停止移动（控制距离）
        if (Vector2.Distance(player.transform.position, transform.position) > maxTravelDistance && !wasStopped)
        {
            StopWhenSpinning();
        }

        if (wasStopped)
        {
            spinTimer -= Time.deltaTime;

            transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x + spinDirection, transform.position.y), 1.5f * Time.deltaTime);
            


            if (spinTimer < 0)
            {
                isReturning = true;
                isSpinning = false;
            }


            // 飞剑旋转攻击到敌人的伤害频率
            hitTimer -= Time.deltaTime;
            if (hitTimer < 0)
            {
                hitTimer = hitCooldown;

                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1);

                foreach (var hit in colliders)
                {
                    if (hit.GetComponent<Enemy>() != null)
                        SwordSkillDamage(hit.GetComponent<Enemy>());
                }
            }
        }
    }

    //飞剑旋转停止前进
    private void StopWhenSpinning()
    {
        wasStopped = true;
        rb.constraints = RigidbodyConstraints2D.FreezePosition;
        spinTimer = spinDuration;
    }

    // 剑的弹跳逻辑
    private void BounceLogic()
    {
        transform.position = Vector2.MoveTowards(transform.position, enemyTarget[targetIndex].position, bounceSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, enemyTarget[targetIndex].position) < .1f)
        {
            SwordSkillDamage(enemyTarget[targetIndex].GetComponent<Enemy>());

            targetIndex++;
            bounceAmount--;

            if (bounceAmount <= 0)
            {
                isBouncing = false;
                isReturning = true;
            }

            if (targetIndex >= enemyTarget.Count)
                targetIndex = 0;
        }
    }

    // 2D碰撞触发方法（当剑的碰撞体进入其他碰撞体时触发）
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isReturning) //防止在丢出剑中途召回的过程经过敌人时触发
            return;

        if (collision.GetComponent<Enemy>() != null)
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            SwordSkillDamage(enemy);
        }


        SetupTargetsForBounce(collision);

        StuckInto(collision);
    }

    // 敌人被飞剑击中后的伤害以及僵直
    private void SwordSkillDamage(Enemy enemy)
    {
        EnemyStats enemyStats = enemy.GetComponent<EnemyStats>();

        player.stats.DoDamage(enemyStats);

        if(player.skill.sword.timeStopUnlocked)
            enemy.FreezeTimerFor(freezeTimeDuration);  //击中敌人后，敌人短暂僵直

        if (player.skill.sword.vulnerableUnlocked)
            enemyStats.MakeVulnerableFor(freezeTimeDuration + 3); //击中敌人后，敌人进入易伤

        // 技能触发护身符效果
        ItemData_Equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);
        if (equipedAmulet != null)
            equipedAmulet.Effect(enemy.transform);
    }

    // 设置飞剑弹跳目标
    private void SetupTargetsForBounce(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            if (isBouncing && enemyTarget.Count <= 0)
            {
                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 10);

                foreach (var hit in colliders)
                {
                    if (hit.GetComponent<Enemy>() != null)
                        enemyTarget.Add(hit.transform);
                }
            }
        }
    }

    // 飞剑插进敌人身体
    private void StuckInto(Collider2D collision)
    {
        if (pierceAmount > 0 && collision.GetComponent<Enemy>() != null)
        {
            pierceAmount--;
            return;
        }

        if (isSpinning)
        {
            StopWhenSpinning();
            return;
        }
            

        canRotate = false; // 禁止剑继续随运动方向旋转
        cd.enabled = false; // 关闭碰撞体（避免重复碰撞）
        rb.isKinematic = true;  // 将刚体设为运动学
        rb.constraints = RigidbodyConstraints2D.FreezeAll; // 冻结刚体所有运动（位置、旋转），确保剑固定在碰撞位置
        GetComponentInChildren<ParticleSystem>().Play();

        if (isBouncing && enemyTarget.Count > 0) // 防止剑丢在Ground时还在旋转
            return;


        anim.SetBool("Rotation", false);// 关闭剑的旋转动画
        transform.parent = collision.transform; // 将剑的父物体设为碰撞到的对象（比如敌人），让剑跟随目标移动
    }
}
