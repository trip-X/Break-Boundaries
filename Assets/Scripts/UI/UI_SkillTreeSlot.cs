using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour,  IPointerEnterHandler, IPointerExitHandler, ISaveManager
{
    private UI ui;
    private Image skillImage; // 技能图片

    [SerializeField] private int skillPrice; // 技能解锁所需货币
    [SerializeField] private string skillName; // 技能名
    [TextArea]
    [SerializeField] private string skillDescription; // 技能描述
    [SerializeField] private Color lockedSkillColor;  // 技能锁定状态下的显示颜色

    public bool unlocked; // 技能解锁标记

    [SerializeField] private UI_SkillTreeSlot[] shouldBeUnlocked; // 解锁当前技能需要先解锁的前置技能插槽数组
    [SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;   // 解锁当前技能需要保持锁定的互斥技能插槽数组



    private void OnValidate()
    {
        gameObject.name = "SkillTreeSlot_UI - " + skillName;
    }

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => UnlockSkillSlot()); // 为Button组件绑定点击事件：点击时调用UnlockSkillSlot方法解锁技能
        // 要先在UI里初始化（即最开始就要初始化，不能等打开技能面板时在初始化）
        // 只有该组件激活了以后才会执行这部分代码，要用Awake的原因是因为改该代码要比其他Skill代码Start函数里安装监听器的代码先行执行才能保证技能按钮能准确获取到是否解锁
    }

    private void Start()
    {
        skillImage = GetComponent<Image>(); 

        ui = GetComponentInParent<UI>();

        skillImage.color = lockedSkillColor; // 初始设置技能图片为锁定颜色

        if (unlocked)
            skillImage.color = Color.white;

    }

    // 解锁技能插槽
    public void UnlockSkillSlot()
    {
        if (!unlocked)
        {
            // 检查解锁技能所需货币是否足够
            if (!PlayerManager.instance.HaveEnoughMoney(skillPrice))
                return;

            // 遍历所有需要前置解锁的技能插槽
            for (int i = 0; i < shouldBeUnlocked.Length; i++)
            {
                if (shouldBeUnlocked[i].unlocked == false)
                {
                    Debug.Log("cannot unlock");
                    return;
                }
            }

            // 遍历所有需要保持锁定的互斥技能插槽
            for (int i = 0; i < shouldBeLocked.Length; i++)
            {
                if (shouldBeLocked[i].unlocked == true)
                {
                    Debug.Log("cannot unlock");
                    return;
                }
            }

            unlocked = true;  // 所有解锁条件满足：标记当前技能为已解锁
            skillImage.color = Color.white; // 将技能图片颜色设为白色
            PlayerManager.instance.UpdateNowSoulsUI();
        }
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(skillDescription, skillName, skillPrice);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.HideToolTip();
    }

    public void LoadData(GameData _data)
    {
        if (_data.skillTree.TryGetValue(skillName, out bool value))
        {
            unlocked = value;
        }
    }

    public void SaveData(ref GameData _data)
    {
        if (_data.skillTree.TryGetValue(skillName, out bool value))
        {
            _data.skillTree.Remove(skillName);
            _data.skillTree.Add(skillName, unlocked);
        }
        else
            _data.skillTree.Add(skillName, unlocked);
        
    }
}
