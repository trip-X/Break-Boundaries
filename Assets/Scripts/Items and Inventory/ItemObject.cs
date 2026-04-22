using UnityEngine;

// 配置在掉落物品上
public class ItemObject : MonoBehaviour
{
    private SpriteRenderer sr; // 渲染器组件

    [SerializeField] private Rigidbody2D rb; // 渲染器组件
    [SerializeField] private ItemData ItemData; // 物品基础数据

    // 初始化物品视觉表现的方法
    private void SetupVisuals()
    {
        if (ItemData == null)
            return;

        GetComponent<SpriteRenderer>().sprite = ItemData.icon;
        gameObject.name = "Item object - " + ItemData.itemName;
    }

    // 公开的物品初始化方法, 参数为物品数据和掉落速度
    public void SetupItem(ItemData _itemData, Vector2 _velocity)
    {
        ItemData = _itemData; // 将传入的物品数据赋值给当前组件的ItemData变量
        rb.velocity = _velocity; // 设置刚体的2D速度，让物品产生弹射/掉落的物理运动

        SetupVisuals(); // 调用视觉初始化方法，更新物品的显示图标和名称
    }

    public void PickupItem()
    {
        if (!Inventory.instance.CanAddItem() && ItemData.itemType == ItemType.Equipment) // 如果仓库装备已到达上限，则不会捡起物品
        {
            rb.velocity = new Vector2(0, 7);
            PlayerManager.instance.player.fx.CreatePopUpText("背包已满", Color.white);
            return;
        }
        AudioManager.instance.PlaySFX(6, transform);
        Inventory.instance.AddItem(ItemData); // 调用Inventory单例的AddItem方法，将当前物品数据添加到玩家背包
        Destroy(gameObject); // 销毁当前物品游戏对象，移除场景中的物品实体
    }
}
