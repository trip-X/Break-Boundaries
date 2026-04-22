using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 接口类
public interface ISaveManager 
{
    void LoadData(GameData _data); // 加载数据

    void SaveData(ref GameData _data); // 保存数据
}
