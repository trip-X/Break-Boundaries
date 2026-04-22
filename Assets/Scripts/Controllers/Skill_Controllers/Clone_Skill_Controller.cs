using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clone_Skill_Controller : MonoBehaviour
{
    private Player player;
    private SpriteRenderer sr;
    private Animator anim;
    [SerializeField] private float colorLoosingSpeed; // 分身透明度衰减速度

    private float cloneTimer; // 分身存活计时器
    private float attackMultiplier;
    [SerializeField] private Transform attackCheck; //攻击检测的中心点
    [SerializeField] private float attackCheckRadius = .8f; //攻击检测的半径
    private Transform closestEnemy; // 存储距离分身最近的敌人Transform，用于让分身面向敌人
    private int facingDir = 1; // 分身面向位置
    private bool canDuplicateClone; //分身攻击时是否创建多重分身攻击
    private float chanceToDuplicate; //分身攻击时创建多重分身攻击的概率

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    public void Update()
    {
        cloneTimer -= Time.deltaTime;

        if (cloneTimer < 0) // 存活计时器归0后，开始让分身透明
        {
            sr.color = new Color(1, 1, 1, sr.color.a - (Time.deltaTime * colorLoosingSpeed));

            if (sr.color.a <= 0) // 分身透明以后，删除gameObject，防止创建物体过多
                Destroy(gameObject);
        }
    }

    // 分身初始化方法：设置位置、存活时长、是否可攻击
    public void SetupClone(Transform _newTransform, float _cloneDuration, bool _canAttack, Vector3 _offset, Transform _closestEnemy, bool _canDuplicateClone, float _chanceToDuplicate, Player _player, float _attackMultiplier)
    {
        if (_canAttack)
            anim.SetInteger("AttackNumber", Random.Range(1, 3));

        player = _player;
        transform.position = _newTransform.position + _offset;

        cloneTimer = _cloneDuration;
        closestEnemy = _closestEnemy;
        canDuplicateClone = _canDuplicateClone;
        chanceToDuplicate = _chanceToDuplicate;
        attackMultiplier = _attackMultiplier;

        FaceClosestTarget();
    }

    private void AnimationTrigger()
    {
        cloneTimer = -.1f;
    }

    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDir(transform); // 调整被击退的方向

                PlayerStats playerStats = player.GetComponent<PlayerStats>();
                EnemyStats enemyStats = hit.GetComponent<EnemyStats>();

                playerStats.CloneDoDamage(enemyStats, attackMultiplier);  // 分身按攻击倍率造成伤害

                // 分身攻击附带武器特效
                if (player.skill.clone.canApplyOnHitEffect)
                {
                    ItemData_Equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);// 获取已装备的武器数据
                    if (weaponData != null) //要判定武器是否为空否则报错
                        weaponData.Effect(hit.transform);// 执行武器特效
                }

                // 分身攻击触发多次分身
                if (canDuplicateClone)
                {
                    if (Random.Range(0, 100) < chanceToDuplicate) //一旦有分身开始攻击，就会触发多重分身攻击
                    {
                        SkillManager.instance.clone.CreateClone(hit.transform, new Vector3(.5f * facingDir, 0)); // facingDir是为了让分身面向敌人
                    }
                }
            
            }
        }
    }

    // 让分身面向最近的敌人
    private void FaceClosestTarget()
    {
        if (closestEnemy != null)
        {
            if (transform.position.x > closestEnemy.position.x) // 敌人在分身左侧时，分身绕Y轴旋转180度（面向左侧）
            {
                facingDir = -1; // 让分身面向敌人
                transform.Rotate(0, 180, 0);
            }
        }
    }
}
