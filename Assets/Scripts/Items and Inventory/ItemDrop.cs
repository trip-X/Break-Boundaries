using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] private int possibleItemDrop; // 单次掉落的最大物品数量
    [SerializeField] private ItemData[] possibleDrop; // 存储所有可能掉落的物品数据数组
    private List<ItemData> dropList = new List<ItemData>(); // 存储本次判定后实际可以掉落的物品

    [SerializeField] private GameObject dropPrefab; // 物品掉落的预制体

    // 生成物品掉落
    public virtual void GenerateDrop()
    {
        // 遍历所有可能掉落的物品数组，判定每个物品是否触发掉落概率
        for (int i = 0; i < possibleDrop.Length; i++)
        {
            if (Random.Range(0, 100) <= possibleDrop[i].dropChance)
                dropList.Add(possibleDrop[i]);
        }

        // 若临时掉落列表为空，直接退出
        if (dropList.Count == 0)
            return;

        // 循环生成指定数量的物品掉落
        for (int i = 0; i < possibleItemDrop; i++)
        {
            if (dropList.Count == 0)
                return;

            ItemData randomItem = dropList[Random.Range(0, dropList.Count - 1)];

            dropList.Remove(randomItem);
            DropItem(randomItem);
        }

             

    }

    // 生成单个物品掉落实体的方法
    protected void DropItem(ItemData _itemData)
    {
        GameObject newDrop = Instantiate(dropPrefab, transform.position, Quaternion.identity);

        Vector2 randomVelocity = new Vector2(Random.Range(-5, 5), Random.Range(15, 20));

        newDrop.GetComponent<ItemObject>().SetupItem(_itemData, randomVelocity);
    }
}
