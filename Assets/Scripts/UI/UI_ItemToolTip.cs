using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI itemNameText;      // 物品名称文本组件
    [SerializeField] private TextMeshProUGUI itemTypeText;      // 物品类型文本组件
    [SerializeField] private TextMeshProUGUI itemDescription;   // 物品描述文本组件
    [SerializeField] private int itemNameFontSize = 35;         // 物品名称默认字体大小

    // 显示装备提示框
    public void ShowToolTip(ItemData_Equipment item)
    {
        if (item == null)
            return;

        itemNameText.text = item.itemName;


        if(item.equipmentType == EquipmentType.Weapon)
            itemTypeText.text = "武器";
        if (item.equipmentType == EquipmentType.Armor)
            itemTypeText.text = "护甲";
        if (item.equipmentType == EquipmentType.Amulet)
            itemTypeText.text = "护符";
        if (item.equipmentType == EquipmentType.Flask)
            itemTypeText.text = "药剂";

        itemDescription.text = item.GetDescription();

        AdjustPosition();
        AdjustFontSize(itemNameText);

        gameObject.SetActive(true); // 显示提示框
    }

    // 隐藏装备提示框
    public void HideToolTip()
    {
        itemNameText.fontSize = itemNameFontSize;
        gameObject.SetActive(false); // 隐藏提示框
    }
}
