using UnityEngine;

public class Crystal_Skill_Controller : MonoBehaviour
{
    private Animator anim => GetComponent<Animator>();
    private CircleCollider2D cd => GetComponent<CircleCollider2D>();
    private Player player;

    private float crystalExistTimer; //水晶存在时间计时器
    private bool canExplode; //水晶是否爆炸
    private bool canMove; //水晶是否能移动
    private float moveSpeed; //水晶移动速度
    private bool canGrow; // 水晶爆炸是否变大
    private float growSpeed = 5; // 水晶爆炸变大速度

    private Transform closestTarget; //最近的敌人目标
    [SerializeField] private LayerMask whatIsEnemy; //水晶的目标

    //初始化水晶
    public void SetupCrystal(float _crystalDuration, bool _canExplode, bool _canMove, float _moveSpeed, Transform _closestTarget, Player _player)
    {
        player = _player;
        crystalExistTimer = _crystalDuration;
        canExplode = _canExplode;
        canMove = _canMove;
        moveSpeed = _moveSpeed;
        closestTarget = _closestTarget;
    }

    // 随机选择范围内的敌人进行水晶攻击
    public void ChooseRandomEnemy()
    {
        float radius = SkillManager.instance.blackhole.GetBlackholeRadius(); //获取黑洞的范围

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius, whatIsEnemy);//限制水晶的目标为敌人

        if (colliders.Length > 0)
            closestTarget = colliders[Random.Range(0, colliders.Length)].transform;
    }

    private void Update()
    {
        crystalExistTimer -= Time.deltaTime;

        if (crystalExistTimer < 0)
        {
            FinishCrystal();
        }

        // 水晶如果能移动，则向最近的敌人移动后使水晶销毁或者爆炸（面向单体）
        if (canMove)
        {
            if (closestTarget == null)
                return;

            transform.position = Vector2.MoveTowards(transform.position, closestTarget.position, moveSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, closestTarget.position) < 1)
            {
                FinishCrystal();
                canMove = false;
            }
        }

        if (canGrow)
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(3, 3), growSpeed * Time.deltaTime);

    }

    //动画事件回调,水晶爆炸照成伤害判定
    private void AnimationExplodeEvent()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, cd.radius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDir(transform); // 调整被击退的方向
                player.stats.DoMagicalDamage(hit.GetComponent<CharacterStats>());

                // 技能触发护身符效果
                ItemData_Equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);
                if (equipedAmulet != null)
                    equipedAmulet.Effect(hit.transform);
            }
        }
    }

    //结束水晶生命（爆炸/销毁）
    public void FinishCrystal()
    {
        if (canExplode)
        {
            canGrow = true;
            anim.SetTrigger("Explode");
        }
        else
            SelfDestroy();
    }

    //销毁水晶
    public void SelfDestroy() => Destroy(gameObject);



    // tips;当你勾选 Circle Collider 2D 的is trigger后，这个圆形碰撞体的行为会发生本质变化：
    // 取消物理阻挡：它不再是 “实心” 的碰撞体，不会阻挡其他带 2D 刚体 / 碰撞体的物体移动（比如角色不会被它挡住，子弹能直接穿过）；
    // 开启碰撞检测：它会变成一个 “检测区域”，能感知其他 2D 碰撞体是否进入、停留或离开这个圆形区域，并触发对应的回调函数（而非物理碰撞）。
}
