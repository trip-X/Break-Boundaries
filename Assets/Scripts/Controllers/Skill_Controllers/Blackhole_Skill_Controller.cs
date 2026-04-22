using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Blackhole_Skill_Controller : MonoBehaviour
{
    [SerializeField] private GameObject hotKeyPrefab; //热键预制体
    [SerializeField] private List<KeyCode> keyCodeList; //可用热键码列表

    private float maxSize; // 黑洞的最大缩放尺寸
    private float growSpeed; // 黑洞的放大速度
    private float shrinkSpeed; // 黑洞的缩小速度
    private float blackholeTimer; // 黑洞的持续时间计时器

    private bool canGrow = true; // 标记黑洞是否可以放大
    private bool canShrink;// 标记黑洞是否可以缩小
    private bool canCreateHotKeys = true; //防止放完技能以后还有敌人进入黑洞范围导致创建HotKey
    private bool playerCanDisapear = true; //玩家是否可进入隐身状态
    
    private bool cloneAttackReleased;   //  开始用分身进行攻击
    private int amountOfAttacks = 4; // 技能总共的打击次数
    private float cloneAttackCooldown = .3f; //技能中不同分身之间的攻击间隔
    private float cloneAttackTimer; //技能中不同分身之间的攻击间隔计时器
    private List<Transform> targets = new List<Transform>(); //存储被黑洞捕获的敌人Transform，用于后续统一处理
    private List<GameObject> createdHotKey = new List<GameObject>(); //存储创建的hotkey

    public bool playerCanExitState { get; private set; }

    public void SetupBlackhole(float _maxSize, float _growSpeed, float _shrinkSpeed, int _amountOfAttacks, float _cloneAttackCooldown, float _blackholeDuration)
    {
        maxSize = _maxSize;
        growSpeed = _growSpeed;
        shrinkSpeed = _shrinkSpeed;
        amountOfAttacks = _amountOfAttacks;
        cloneAttackCooldown = _cloneAttackCooldown;
        blackholeTimer = _blackholeDuration;

        if (SkillManager.instance.clone.crystalInsteadOfClone) //如果释放的是水晶而不是分身，Player就要现身
            playerCanDisapear = false;
    }

    private void Update()
    {
        cloneAttackTimer -= Time.deltaTime;
        blackholeTimer -= Time.deltaTime;

        if (blackholeTimer < 0) // 黑洞持续时间结束，如果有选中敌人则攻击，没有选中则直接结束技能
        {
            blackholeTimer = Mathf.Infinity;

            if (targets.Count > 0)
                ReleaseCloneAttack();
            else
                FinishBlackHoleAbility();
        }

        if (Input.GetKeyDown(KeyCode.R)) //按下R开始用分身进行攻击
        {
            ReleaseCloneAttack(); //进入分身攻击阶段
        }

        // 条件：冷却完成 + 攻击已释放 + 剩余攻击次数>0
        if (cloneAttackTimer < 0 && cloneAttackReleased && amountOfAttacks > 0)
        {
            CloneAttackLogic(); // 分身开始攻击
        }

        if (canGrow && !canShrink)
        {
            // 线性插值更新黑洞的本地缩放：
            // 1. 从当前缩放值向maxSize平滑过渡
            // 2. 乘以Time.deltaTime保证缩放速度与帧率无关
            // 3. Vector2.Lerp保证二维平面上的等比缩放
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime);
        }

        if (canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(-1, -1), shrinkSpeed * Time.deltaTime);

            if (transform.localScale.x < 0)
                Destroy(gameObject);
        }
    }

    // 
    private void ReleaseCloneAttack()
    {
        if (targets.Count <= 0)
            return;

        DestroyHotKeys(); // 防止在选中敌人但没有选择攻击的情况下HotKey没有删除
        cloneAttackReleased = true; // 开始用分身进行攻击
        canCreateHotKeys = false; // 防止放完技能以后还有敌人进入黑洞范围导致创建HotKey

        if (playerCanDisapear)// 防止在选中敌人但没有选择攻击的情况下技能结束以后Player还隐身
        {
            playerCanDisapear = false;
            PlayerManager.instance.player.fx.MakeTransprent(true); // 玩家进入隐身
        }
        
    }


    // 分身攻击
    private void CloneAttackLogic()
    {
        cloneAttackTimer = cloneAttackCooldown;

        int randomIndex = Random.Range(0, targets.Count); // 随机选取目标列表中的一个敌人索引

        float xOffset;
        if (Random.Range(0, 100) > 50) //随机从敌人的左右方位开始攻击
            xOffset = 1;
        else
            xOffset = -1;

        if (SkillManager.instance.clone.crystalInsteadOfClone)
        {
            SkillManager.instance.crystal.CreateCrystal();
            SkillManager.instance.crystal.CurrentCrystalChooseRandomTarget();
        }
        else
        { 
            SkillManager.instance.clone.CreateClone(targets[randomIndex], new Vector3(xOffset, 0));
        }

        amountOfAttacks--;

        if (amountOfAttacks <= 0)   //  攻击完了开始收缩黑洞
        {
            Invoke("FinishBlackHoleAbility", 1f);
        }
    }

    // 黑洞技能释放完毕
    private void FinishBlackHoleAbility()
    {
        DestroyHotKeys();
        playerCanExitState = true;
        canShrink = true;
        cloneAttackReleased = false;

    }

    // 销毁HotKey
    private void DestroyHotKeys()
    {
        if (createdHotKey.Count <= 0)
            return;
        for (int i = 0; i < createdHotKey.Count; i++)
        {
            Destroy(createdHotKey[i]);
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            collision.GetComponent<Enemy>().FreezeTime(true); //黑洞放大后敌人僵直

            CreateHotKey(collision);

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
            collision.GetComponent<Enemy>().FreezeTime(false); //黑洞缩小后敌人僵直取消
    }
    //private void OnTriggerExit2D(Collider2D collision) => collision.GetComponent<Enemy>()?.FreezeTime(false); //作用同上，但更简洁


    // 为指定敌人创建热键UI并分配按键
    private void CreateHotKey(Collider2D collision)
    {
        if (keyCodeList.Count <= 0)
        {
            Debug.Log("Not enough hot keys in a key code list!");
            return;
        }

        if (!canCreateHotKeys)
            return;

        // 实例化热键预制体：
        // 1. 生成位置 = 敌人位置 + 向上偏移2个单位（避免与敌人重叠）
        // 2. 旋转 = Quaternion.identity（无旋转，保持默认角度）
        GameObject newHotKey = Instantiate(hotKeyPrefab, collision.transform.position + new Vector3(0, 2), Quaternion.identity);
        createdHotKey.Add(newHotKey);

        KeyCode choosenKey = keyCodeList[Random.Range(0, keyCodeList.Count)]; // 从可用热键码列表中随机选择一个按键码：
        keyCodeList.Remove(choosenKey); //避免重复分配给其他敌人

        Blackhole_HotKey_Controller newHotKeyScript = newHotKey.GetComponent<Blackhole_HotKey_Controller>();

        newHotKeyScript.SetupHotKey(choosenKey, collision.transform, this);
    }

    // 将敌人的Transform添加到黑洞的目标列表中
    public void AddEnemyToList(Transform _enemyTransform) => targets.Add(_enemyTransform);
}
