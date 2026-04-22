using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ItemEffect : ScriptableObject
{
    [TextArea]
    public string effectDescription; // 效果描述文本
    public virtual void ExecuteEffect(Transform _respondPosition)
    {

    }
}
