using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 可序列化的属性类（用于角色的力量、伤害、生命值等属性）
[System.Serializable]
public class Stat
{
    [SerializeField ]private int baseValue; //属性基础值

    public List<int> modifiers; //属性修正值

    // 获取属性值,基础值+修正值
    public int GetValue()
    {
        int finalValue = baseValue;

        foreach (int modifier in modifiers)
        {
            finalValue += modifier;
        }

        return finalValue;
    }

    //设定默认值
    public void SetDefaultValue(int _value)
    {
        baseValue = _value;
    }

    //添加属性修正值
    public void AddModifier(int _modifier)
    {
        modifiers.Add(_modifier);
    }

    //移除属性修正值
    public void RemoveModifier(int _modifier)
    {
        modifiers.Remove(_modifier);
    }
}
