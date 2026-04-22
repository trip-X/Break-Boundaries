using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] // 使数据能存能读能改
// 由于字典不能被序列化，所以创建自定义字典类，把字典拆成列表再去序列化。
// 自定义字典类,并继承 C# 自带的普通字典，ISerializationCallbackReceiver为序列化回调接口。
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
// 自定义字典类,并继承 C# 自带的普通字典，ISerializationCallbackReceiver为序列化回调接口。
{
    [SerializeField] private List<TKey> keys = new List<TKey>(); // 存储字典的键列表
    [SerializeField] private List<TValue> values = new List<TValue>(); // 存储字典的值列表

    // 序列化（写数据）前的回调方法
    public void OnBeforeSerialize()
    {
        keys.Clear();
        values.Clear();

        // 遍历字典，将键和值分别存入列表,由于继承了字典，this本身是字典了
        foreach (KeyValuePair<TKey, TValue> pair in this)
        {
            keys.Add(pair.Key);
            values.Add(pair.Value);
        }
    }

    // 反序列化（读数据）后的回调方法
    public void OnAfterDeserialize()
    {
        this.Clear();

        // 键列表和值列表数量不一致则打印警告
        if (keys.Count != values.Count)
        {
            Debug.Log("keys count is not equal to values count");
        }

        // 遍历列表，将键值对重新添加到字典
        for (int i = 0; i < keys.Count; i++)
        {
            this.Add(keys[i], values[i]);
        }
    }


}
