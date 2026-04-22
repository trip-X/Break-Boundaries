using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : ItemDrop
{
    [Header("Player's drop")]
    [SerializeField] private float chanceToLoseItems; // 掉落已装备物品的概率
    [SerializeField] private float chanceToLoseMaterials; // 掉落仓库材料的概率

    public override void GenerateDrop()
    {
        Inventory inventory = Inventory.instance;

        List<InventoryItem> itemsToUnequip = new List<InventoryItem>(); // 掉落的装备
        List<InventoryItem> materialsToLose = new List<InventoryItem>(); // 掉落的材料

        // 遍历玩家装备栏中的所有装备物品以选取掉落装备
        foreach (InventoryItem item in inventory.GetEquipmentList())
        {
            if (Random.Range(0, 100) <= chanceToLoseItems)
            {
                DropItem(item.data);
                itemsToUnequip.Add(item);
            }
        }

        // 遍历待卸下的装备列表（通过索引遍历，避免遍历中修改原集合的问题）
        for (int i = 0; i < itemsToUnequip.Count; i++)
        {
            inventory.UnequipItem(itemsToUnequip[i].data as ItemData_Equipment);
        }

        // 遍历玩家物品箱中的所有材料以选取掉落材料
        foreach (InventoryItem item in inventory.GetStashList())
        {
            if (Random.Range(0, 100) <= chanceToLoseMaterials)
            {
                DropItem(item.data);
                materialsToLose.Add(item);
            }

        }

        // 遍历待移除的材料列表（通过索引遍历，避免遍历中修改原集合的问题）
        for (int i = 0; i < materialsToLose.Count; i++)
        {
            inventory.RemoveItem(materialsToLose[i].data);
        }
    }
}
