using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 配置在仓库中的物品槽（UI部分），实现IPointerDownHandler接口以处理鼠标点击事件，实现IPointerEnterHandler接口以处理鼠标进入事件，实现IPointerExitHandler接口以处理鼠标移出事件，
public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler 
{
    [SerializeField] protected Image itemImage; // 用于存放物品图标组件
    [SerializeField] protected TextMeshProUGUI itemText; // 用于物品堆叠数量显示的文本组件

    protected UI ui; //UI界面
    public InventoryItem item; // 当前插槽绑定的库存物品种类

    protected virtual void Start()
    {
        ui = GetComponentInParent<UI>();
    }

    // 更新槽
    public void UpdateSlot(InventoryItem _newItem)
    {
        item = _newItem;

        itemImage.color = Color.white;

        if (item != null)
        {
            itemImage.sprite = item.data.icon; // 设置插槽图标为物品数据中的图片

            // 大于1时显示数字，否则隐藏数字文本
            if (item.stackSize > 1)
            {
                itemText.text = item.stackSize.ToString();
            }
            else
            {
                itemText.text = "";
            }
        }
    }

    // 清空槽
    public void CleanUpSlot()
    {
        item = null;

        itemImage.sprite = null;
        itemImage.color = Color.clear;
        itemText.text = "";

    }

    // 实现IPointerDownHandler接口的方法，处理鼠标指针按下事件
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        // 防止点击空槽报错
        if (item == null)
            return;

        // 按住左control丢弃物品
        if (Input.GetKey(KeyCode.LeftControl))
        {
            Inventory.instance.RemoveItem(item.data);
            return;
        }

        // 如果当前物品是装备类型，则调用背包的装备物品方法
        if (item.data.itemType == ItemType.Equipment)
            Inventory.instance.EquipItem(item.data);

        ui.itemToolTip.HideToolTip();
    }

    // 实现IPointerEnterHandler接口的方法，处理鼠标进入事件
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null) 
            return;

        ui.itemToolTip.ShowToolTip(item.data as ItemData_Equipment);
    }

    // 实现IPointerExitHandler接口的方法，处理鼠标移出事件
    public void OnPointerExit(PointerEventData eventData)
    {
        if (item == null) return;

        ui.itemToolTip.HideToolTip();
    }
}
