using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject_Trigger : MonoBehaviour
{
    private ItemObject myItemObject => GetComponentInParent<ItemObject>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检测玩家拾取，将物品加入库存并销毁自身外观
        if (collision.GetComponent<Player>() != null)
        {
            //玩家死亡则无法捡起物品
            if (collision.GetComponent<CharacterStats>().isDead)
                return;

            myItemObject.PickupItem(); // 完成物品收集
        }
    }
}
