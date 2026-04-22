using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftWindow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemName;          // 物品名称显示文本
    [SerializeField] private TextMeshProUGUI itemDescription;   // 物品描述显示文本
    [SerializeField] private Image itemIcon;                    // 物品图标显示图片
    [SerializeField] private Button craftButton;                // 制作按钮

    [SerializeField] private Image[] materialImage;             // 制作材料显示的图片数组

    // 设置制作窗口的显示内容
    public void SetupCraftWindow(ItemData_Equipment _data)
    {
        craftButton.onClick.RemoveAllListeners(); // 清空制作按钮原有所有监听事件（防止重复绑定）

        // 先清空所有材料槽的显示
        for (int i = 0; i < materialImage.Length; i++)
        {
            materialImage[i].color = Color.clear;
            materialImage[i].GetComponentInChildren<TextMeshProUGUI>().color = Color.clear;
        }

        // 遍历该装备所需的制作材料列表，显示每个材料
        for (int i = 0; i < _data.craftingMaterials.Count; i++)
        {
            //if(_data.craftingMaterials.Count > materialImage.Length)

            materialImage[i].sprite = _data.craftingMaterials[i].data.icon; // 设置图片
            materialImage[i].color = Color.white;   // 显示图片

            TextMeshProUGUI materialSlotText = materialImage[i].GetComponentInChildren<TextMeshProUGUI>();

            materialSlotText.text = _data.craftingMaterials[i].stackSize.ToString(); // 设置所需数量
            materialSlotText.color = Color.white;   // 显示数量
        }

        itemIcon.sprite = _data.icon;   // 设置制作窗口的物品图标为装备图标
        itemName.text = _data.itemName; // 设置物品名称为装备名称
        itemDescription.text = _data.GetDescription(); // 设置物品描述为装备的描述文本

        // 为制作按钮绑定点击事件：调用背包单例的CanCraft方法，传入要制作的装备和所需材料
        craftButton.onClick.AddListener(() => Inventory.instance.CanCraft(_data, _data.craftingMaterials)); 
    }
}
