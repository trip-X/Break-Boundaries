using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// 配置在仓库（非UI）
public class Inventory : MonoBehaviour, ISaveManager
{
    public static Inventory instance; // 仓库单例实例

    public List<ItemData> startingItems; // 初始拥有的物品列表

    public List<InventoryItem> equipment; // 装备种类列表，存储所有物品种类，同一种类算一个InventoryItem。
    public Dictionary<ItemData_Equipment, InventoryItem> equipmentDictionary; // 装备字典，以ItemData为键，同种类InventoryItem为值

    public List<InventoryItem> inventory; // 仓库物品种类列表，存储所有物品种类，同一种类算一个InventoryItem。
    public Dictionary<ItemData, InventoryItem> inventoryDictionary; // 仓库物品字典，以ItemData为键，同种类InventoryItem为值

    public List<InventoryItem> stash; // 物品箱物品种类列表，存储所有物品种类，同一种类算一个InventoryItem。
    public Dictionary<ItemData, InventoryItem> stashDictionary; // 物品箱物品字典，以ItemData为键，同种类InventoryItem为值

    [Header("Inventory UI")]
    [SerializeField] private Transform inventorySlotParent; // 仓库UI的父物体
    [SerializeField] private Transform stashSlotParent;     // 物品箱UI的父物体
    [SerializeField] private Transform equipmentSlotParent; //装备栏UI的父物体
    [SerializeField] private Transform statSlotParent;      //属性槽UI的父物体

    private UI_ItemSlot[] inventoryItemSlot; // 存储所有UI仓库插槽的数组
    private UI_ItemSlot[] stashItemSlot; // 存储所有UI物品箱插槽的数组
    private UI_EquipmentSlot[] equipmentItemSlot; // 存储所有UI装备栏插槽的数组
    private UI_StatSlot[] statItemSlot; // 存储所有UI属性槽的数组

    [Header("Items cooldowm")]
    private float lastTimeUsedFlask = float.MinValue; // 药剂冷却计时标记
    private float lastTimeUsedArmor = float.MinValue; // 盔甲冷却计时标记

    public float flaskCooldown { get; private set; }
    public float armorCooldown { get; private set; }

    [Header("Data base")]
    public List<ItemData> itemDataBase;
    public List<InventoryItem> loadedItems; // 从存档加载的物品列表，用于初始化背包
    public List<ItemData_Equipment> loadedEquipment; // 从存档加载的装备列表，用于初始化装备栏

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        inventory = new List<InventoryItem>();
        inventoryDictionary = new Dictionary<ItemData, InventoryItem>();

        stash = new List<InventoryItem>();
        stashDictionary = new Dictionary<ItemData, InventoryItem>();

        equipment = new List<InventoryItem>();
        equipmentDictionary = new Dictionary<ItemData_Equipment, InventoryItem>();

        inventoryItemSlot = inventorySlotParent.GetComponentsInChildren<UI_ItemSlot>(); // 获取父物体下所有UI_ItemSlot组件，赋值给仓库插槽数组
        stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>(); // 获取父物体下所有UI_ItemSlot组件，赋值给物品箱插槽数组
        equipmentItemSlot = equipmentSlotParent.GetComponentsInChildren<UI_EquipmentSlot>(); // 获取父物体下所有UI_EquipmentSlot组件，赋值给装备栏插槽数组
        statItemSlot = statSlotParent.GetComponentsInChildren<UI_StatSlot>(); // 获取父物体下所有UI_StatSlot组件，赋值给属性槽数组

        AddStartingItems(); //添加仓库初始有的物品

    }

    //加载各部分物品
    private void AddStartingItems()
    {
        foreach (ItemData_Equipment item in loadedEquipment)
        {
            EquipItem(item);
        }

        if (loadedItems.Count > 0)
        {
            foreach (InventoryItem item in loadedItems)
            {
                for (int i = 0; i < item.stackSize; i++)
                {
                    AddItem(item.data);
                }
            }
            return;
        }

        for (int i = 0; i < startingItems.Count; i++)
        {
            if (startingItems[i] != null)
                AddItem(startingItems[i]);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            ItemData newItem = inventory[inventory.Count - 1].data; // 获取库存列表最后一个物品的基础数据
            RemoveItem(newItem); // 移除物品
        }
    }

    // 装备物品
    public void EquipItem(ItemData _item)
    {
        ItemData_Equipment newEquipment = _item as ItemData_Equipment; // 将基础物品数据转换为装备物品数据（向下转型）

        InventoryItem newItem = new InventoryItem(newEquipment); // 创建新的装备物品实例

        ItemData_Equipment oldEquipment = null; // 用于存储被替换的旧装备

        // 遍历装备字典，查找同类型的已装备物品
        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> item in equipmentDictionary)
        {
            if (item.Key.equipmentType == newEquipment.equipmentType)
                oldEquipment = item.Key; // 找到同类型旧装备，赋值给oldEquipment
        }

        // 如果存在旧装备
        if (oldEquipment != null)
        { 
            UnequipItem(oldEquipment); // 卸下旧装备
            AddItem(oldEquipment); // 将旧装备添加回背包
        }

        equipment.Add(newItem); // 将新装备添加到装备列表
        equipmentDictionary.Add(newEquipment, newItem); // 将新装备添加到装备字典
        newEquipment.AddModifiers(); // 将装备数值添加至属性

        RemoveItem(_item); // 从背包/仓库中移除该装备（避免重复显示）

        UpdateSlotUI(); // 更新UI显示
    }

    // 卸下旧装备
    public void UnequipItem(ItemData_Equipment itemToRemove)
    {
        // 尝试从装备字典中获取该装备对应的物品实例
        if (equipmentDictionary.TryGetValue(itemToRemove, out InventoryItem value))
        {
            equipment.Remove(value); // 从装备列表中移除该物品实例
            equipmentDictionary.Remove(itemToRemove); // 从装备字典中移除该装备
            itemToRemove.RemoveModifiers(); // 将装备属性从数值中移除
        }

        //这里不能更新UI，因为更新UI以后会导致在选择一个装备卸下时，在UI_EquipmentSlot类中UnequipItem函数中获取得到item（此时装备还在装备槽）
        //然而在执行完UnequipItem函数以后，更新UI就会使装备槽空了，导致后面的AddItem函数无法获取到Item而报错。

    }

    // 更新UI
    private void UpdateSlotUI()
    {
        //先清空所有槽
        for (int i = 0; i < equipmentItemSlot.Length; i++)
        {
            equipmentItemSlot[i].CleanUpSlot();
        }


        for (int i = 0; i < inventoryItemSlot.Length; i++)
        {
            inventoryItemSlot[i].CleanUpSlot();
        }

        for (int i = 0; i < stashItemSlot.Length; i++)
        {
            stashItemSlot[i].CleanUpSlot();
        }

        // 遍历所有装备槽,将对应装备显示在对应的装备槽
        for (int i = 0; i < equipmentItemSlot.Length; i++)
        {
            foreach (KeyValuePair<ItemData_Equipment, InventoryItem> item in equipmentDictionary)
            {
                if (item.Key.equipmentType == equipmentItemSlot[i].slotType)
                    equipmentItemSlot[i].UpdateSlot(item.Value);
            }
        }

        for (int i = 0; i < inventory.Count; i++)
        {
            inventoryItemSlot[i].UpdateSlot(inventory[i]);
        }

        for (int i = 0; i < stash.Count; i++)
        {
            stashItemSlot[i].UpdateSlot(stash[i]);
        }

        UpdateStatsUI();
    }

    // 更新UI属性面板
    public void UpdateStatsUI()
    {
        for (int i = 0; i < statItemSlot.Length; i++)
        {
            statItemSlot[i].UpdateStatValueUI();
        }
    }

    // 向仓库添加物品
    public void AddItem(ItemData _item)
    {
        if (_item.itemType == ItemType.Equipment && CanAddItem())
            AddToInventory(_item);      // 添加武器至仓库
        else if (_item.itemType == ItemType.Material)
            AddToStash(_item);          // 添加材料至物品箱

        UpdateSlotUI(); // 更新UI
    }

    // 添加武器至仓库
    private void AddToInventory(ItemData _item)
    {
        // 尝试从字典中查找该物品：存在则堆叠+1，不存在则新建
        if (inventoryDictionary.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            inventory.Add(newItem);
            inventoryDictionary.Add(_item, newItem);
        }
    }

    // 添加材料至物品箱
    private void AddToStash(ItemData _item)
    {
        // 尝试从字典中查找该物品：存在则堆叠+1，不存在则新建
        if (stashDictionary.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            stash.Add(newItem);
            stashDictionary.Add(_item, newItem);
        }
    }

    // 从仓库删除物品
    public void RemoveItem(ItemData _item)
    {
        if (inventoryDictionary.TryGetValue(_item, out InventoryItem value)) // 尝试从字典中查找该物品
        {
            // 判断堆叠数量：≤1则移除整个物品，>1则仅减少堆叠
            if (value.stackSize <= 1)
            {
                inventory.Remove(value);
                inventoryDictionary.Remove(_item);
            }
            else
                value.RemoveStack();
        }

        if (stashDictionary.TryGetValue(_item, out InventoryItem stashValue)) // 尝试从字典中查找该物品
        {
            // 判断堆叠数量：≤1则移除整个物品，>1则仅减少堆叠
            if (stashValue.stackSize <= 1)
            {
                stash.Remove(stashValue);
                stashDictionary.Remove(_item);
            }
            else
                stashValue.RemoveStack();
        }

        UpdateSlotUI(); // 更新UI
    }

    //物品是否超出仓库插槽上限
    public bool CanAddItem()
    {
        if (inventory.Count >= inventoryItemSlot.Length)
            return false;
        else 
            return true;
    }

    // 验证材料是否足够，足够则扣除材料并添加装备
    public bool CanCraft(ItemData_Equipment _itemToCraft, List<InventoryItem> _requiredMaterials)
    {
        // 存储需要扣除的材料列表
        List<InventoryItem> materialsToRemove = new List<InventoryItem>();
        List<int> materialsToRemoveNumber = new List<int>();

        // 遍历所需材料，检查数量是否足够
        for (int i = 0; i < _requiredMaterials.Count; i++)
        {
            // 尝试从储物箱获取当前材料
            if (stashDictionary.TryGetValue(_requiredMaterials[i].data, out InventoryItem stashValue))
            {
                // 材料数量不足，返回制作失败
                if (stashValue.stackSize < _requiredMaterials[i].stackSize)
                {
                    Debug.Log("not enough materials");
                    return false;
                }
                else
                {
                    // 材料足够，加入待扣除列表
                    materialsToRemove.Add(stashValue);
                    materialsToRemoveNumber.Add(_requiredMaterials[i].stackSize);
                }
            }
            else
            {
                // 无该材料，返回制作失败
                Debug.Log("not enough materials");
                return false;
            }

        }

        // 扣除所有制作所需材料
        for (int i = 0; i < materialsToRemove.Count; i++)
        {
            for (int j = 0; j < materialsToRemoveNumber[i]; j++)
            { 
                RemoveItem(materialsToRemove[i].data);
            }
        }

        // 制作成功，将装备添加到背包
        AddItem(_itemToCraft);

        return true;
    }

    // 获取装备列表
    public List<InventoryItem> GetEquipmentList() => equipment;

    //获取物品箱列表
    public List<InventoryItem> GetStashList() => stash;

    // 根据装备类型获取已装备物品
    public ItemData_Equipment GetEquipment(EquipmentType _type)
    {
        ItemData_Equipment equipedItem = null; // 初始化已装备物品

        // 遍历装备字典，查找同类型的已装备物品
        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> item in equipmentDictionary)
        {
            if (item.Key.equipmentType == _type)
                equipedItem = item.Key; // 找到同类型旧装备，赋值给equipedItem
        }

        return equipedItem;

    }

    // 使用补剂
    public void UseFlask()
    {
        ItemData_Equipment currentFlask = GetEquipment(EquipmentType.Flask); // 获取当前装备的补剂

        if (currentFlask == null) // 没有装备补剂则返回
            return;

        flaskCooldown = currentFlask.itemCooldown; // 设置冷却时间
        bool canUseFlask = Time.time > lastTimeUsedFlask + currentFlask.itemCooldown; // 判断补剂是否冷却完毕

        if (canUseFlask) 
        {
            currentFlask.Effect(null); // 因为是回血，所以没有特效
            lastTimeUsedFlask = Time.time; // 进入冷却
        }
        else
            Debug.Log("Flask on cooldown");
    }

    // 使用盔甲效果
    public bool CanUseArmor()
    {
        ItemData_Equipment currentArmor = GetEquipment(EquipmentType.Armor);

        if (currentArmor == null) // 没有装备盔甲则返回
            return false;

        if (Time.time > lastTimeUsedArmor + currentArmor.itemCooldown)
        {
            lastTimeUsedArmor = Time.time;
            return true;
        }

        Debug.Log("Armor on cooldown");
        return false;
    }

    // 实现接口：加载数据
    public void LoadData(GameData _data)
    {
        foreach (KeyValuePair<string, int> pair in _data.inventory)
        {
            foreach (var item in itemDataBase)
            {
                if (item != null && item.itemId == pair.Key)
                {
                    InventoryItem itemToLoad = new InventoryItem(item);
                    itemToLoad.stackSize = pair.Value;

                    loadedItems.Add(itemToLoad);
                }
            }
        }

        foreach (string loadedItemId in _data.equipmentId)
        {
            foreach (var item in itemDataBase)
            {
                if (item != null && loadedItemId == item.itemId)
                {
                    loadedEquipment.Add(item as ItemData_Equipment);
                }
            }
        }
    }

    // 实现接口：存储数据
    public void SaveData(ref GameData _data)
    {
        _data.inventory.Clear();
        _data.equipmentId.Clear();

        foreach (KeyValuePair<ItemData, InventoryItem> pair in inventoryDictionary)
        {
            _data.inventory.Add(pair.Key.itemId, pair.Value.stackSize);
        }

        foreach (KeyValuePair<ItemData, InventoryItem> pair in stashDictionary)
        {
            _data.inventory.Add(pair.Key.itemId, pair.Value.stackSize);
        }

        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> pair in equipmentDictionary)
        {
            _data.equipmentId.Add(pair.Key.itemId);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Fill up item data base")]
    private void FillUpItemDataBase() => itemDataBase = new List<ItemData>(GetItemDataBase());

    // 获取物品数据库的私有方法
    private List<ItemData> GetItemDataBase()
    {
        List<ItemData> itemDataBase = new List<ItemData>();

        // string[] FindAssets(string filter, string[] searchInFolders);参数为限定条件和搜索的文件夹
        string[] assetNames = AssetDatabase.FindAssets("", new[] { "Assets/Data/Items" }); // 查找Assets/Data/Equipment路径下的所有资源（GUID）

        // 遍历所有资源GUID
        foreach (string SOName in assetNames)
        {
            var SOpath = AssetDatabase.GUIDToAssetPath(SOName); // 将GUID转换为资源路径
            var itemData = AssetDatabase.LoadAssetAtPath<ItemData>(SOpath);  // 加载路径下的ItemData资源
            itemDataBase.Add(itemData);
        }

        return itemDataBase;
    }
#endif
}
