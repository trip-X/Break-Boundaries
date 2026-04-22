using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// 实现IPointerDownHandler接口以处理鼠标按下事件
public class UI_CraftList : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Transform craftSlotParent;     // 可锻造装备槽位的父物体
    [SerializeField] private GameObject craftSlotPrefab;    // 可锻造装备槽位的预制体
    [SerializeField] private List<ItemData_Equipment> craftEquipment; // 可制作的装备列表


    void Start()
    {
        transform.parent.GetChild(0).GetComponent<UI_CraftList>().SetupCraftList();// 初始化整备制作列表,显示第一个装备类别页面
        SetupDefaultCraftWindow(); // 设置显示第一个装备的锻造信息
    }

    // 显示锻造列表
    public void SetupCraftList()
    {
        // 清空可锻造装备原有槽位
        for (int i = 0; i < craftSlotParent.childCount; i++)
        {
            Destroy(craftSlotParent.GetChild(i).gameObject);
        }

        // 遍历可制作装备列表，为每个装备生成一个制作槽位
        for (int i = 0; i < craftEquipment.Count; i++)
        {
            GameObject newSlot = Instantiate(craftSlotPrefab, craftSlotParent);
            newSlot.GetComponent<UI_CraftSlot>().SetupCraftSlot(craftEquipment[i]);
        }
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        SetupCraftList();
    }

    // 设置显示第一个装备的锻造信息
    public void SetupDefaultCraftWindow()
    {
        if(craftEquipment[0] != null)
            GetComponentInParent<UI>().craftWindow.SetupCraftWindow(transform.parent.GetChild(0).GetComponent<UI_CraftList>().craftEquipment[0]);
    }
}
