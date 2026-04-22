using UnityEngine.EventSystems;

public class UI_EquipmentSlot : UI_ItemSlot
{
    public EquipmentType slotType;  // 用于匹配对应类型的装备

    // OnValidate方法：Unity编辑器中当脚本被加载/参数被修改时自动调用，用于验证/更新数据
    private void OnValidate()
    {
        gameObject.name = "Equipmnet slot -" + slotType.ToString();  // 将装备槽游戏物体的名称设置为“装备槽-装备类型”
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (item == null || item.data == null)
            return;

        Inventory.instance.UnequipItem(item.data as ItemData_Equipment);
        Inventory.instance.AddItem(item.data as ItemData_Equipment);

        ui.itemToolTip.HideToolTip(); //点击装备穿上以后要隐藏装备信息框

        CleanUpSlot();
    }
}
