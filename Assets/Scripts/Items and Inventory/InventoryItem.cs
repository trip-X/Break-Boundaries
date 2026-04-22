using System;

// 单种类物品算作一个InventoryItem
[Serializable]
public class InventoryItem
{
    public ItemData data; // 物品基础数据
    public int stackSize; // 物品堆叠数量

    // 初始化仓库物品
    public InventoryItem(ItemData _newItemData)
    {
        data = _newItemData;
        AddStack();
    }

    public void AddStack() => stackSize++; // 增加物品堆叠数量
    public void RemoveStack() => stackSize--; // 减少物品堆叠数量
}
