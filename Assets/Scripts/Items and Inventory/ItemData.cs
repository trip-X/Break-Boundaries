using System.Text;
using UnityEditor;
using UnityEngine;

public enum ItemType
{ 
    Material, //材料
    Equipment //装备
}

// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Item")]


public class ItemData : ScriptableObject// 物品基础数据配置类（继承ScriptableObject）
{
    public ItemType itemType;    //物品种类
    public string itemName;     // 物品名称
    public Sprite icon;         // 物品图标
    public string itemId;       // 物品id

    [Range(0, 100)] // 掉落概率横条
    public float dropChance; // 掉落概率

    protected StringBuilder sb = new StringBuilder(); // 字符串构建器

    // 当资源修改/加载时自动执行
    private void OnValidate()
    {

#if UNITY_EDITOR //用这对预处理指令把代码包起来,那么在 Unity 编辑器里编辑物品时，执行这段代码生成 ID,游戏打包运行后，跳过这段代码，完全不执行，避免报错。
        string path = AssetDatabase.GetAssetPath(this); // 获取当前资源的路径
        itemId = AssetDatabase.AssetPathToGUID(path); // 将资源路径转换为GUID，作为物品唯一ID
#endif
    }

    // 获取物品描述
    public virtual string GetDescription()
    {
        return "";
    }
}

