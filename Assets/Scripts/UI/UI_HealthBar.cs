using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UI_HealthBar : MonoBehaviour
{
    private Entity entity => GetComponentInParent<Entity>(); // 引用挂载该血条的实体
    private CharacterStats myStats => GetComponentInParent<CharacterStats>(); // 引用实体的属性统计
    private RectTransform myTransform; // 血条UI的矩形变换组件，用于控制UI旋转
    private Slider slider;  // 血条的滑动条组件，用于显示血量数值

    [SerializeField] private TextMeshProUGUI level;

    private void Awake()
    {
        myTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        //myTransform = GetComponent<RectTransform>();
        slider = GetComponentInChildren<Slider>();

        UpdateHealthUI(); // 初始化时立即更新一次血条UI，确保初始血量显示正确
    }

    // 更新血条UI的核心方法，同步滑动条的最大值和当前值
    private void UpdateHealthUI()
    {
        slider.maxValue = myStats.GetMaxHealthValue(); // 设置滑动条最大值为实体的最大生命值
        slider.value = myStats.currentHealth; // 设置滑动条当前值为实体的当前生命值
    }

    private void OnEnable()
    {
        entity.onFlipped += FlipUI; // 订阅实体翻转事件：当实体翻转时，执行FlipUI方法，即血条再翻转，使血条视觉上不翻转
        myStats.onHealthChanged += UpdateHealthUI; // 订阅血量变化事件：当血量改变时，视觉上血条UI变化执行UpdateHealthUI方法
    }

    // 翻转血条UI的方法，使UI跟随实体朝向
    private void FlipUI() => myTransform.Rotate(0, 180, 0);

    // 组件禁用时调用，取消事件订阅
    private void OnDisable()
    {
        if (entity != null)
            entity.onFlipped -= FlipUI; // 取消实体翻转事件的订阅
        if (myStats != null)
            myStats.onHealthChanged -= UpdateHealthUI;// 取消血量变化事件的订阅
    }

    public void LevelUpdate(int _level)
    {
        level.text = "LV." + _level.ToString();
    }
}



// 事件订阅
// 核心三角色
// 发布者：定义、触发事件
// 订阅者：订阅、响应、解绑事件
// 事件：基于System.Action（无返回值委托）实现跨组件通信

// 发布者：定义事件
// 无参数事件（常用）
// public System.Action 事件名;

// 发布者：触发事件
// 判空后调用（两种等价写法）
// if(事件名 != null) 事件名(); // 传统写法
// 事件名?.Invoke(); // 简洁写法（推荐）

// 订阅者：订阅 + 响应 + 解绑
// private 发布者类型 发布者实例;
// void Start()
// {
// 1. 获取发布者实例
// 发布者实例 = GetComponentInParent<发布者类型>();
// 2. 订阅事件（+= 绑定响应方法）
// 发布者实例.事件名 += 响应方法名;
// }

// 响应方法（签名与事件匹配）
// private void 响应方法名()
// {
// 事件触发后执行的逻辑
// }

// void OnDisable()
// {
// 3. 解绑事件（-= 必须成对，防止内存泄漏）
//发布者实例.事件名 -= 响应方法名;
// }