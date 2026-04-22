using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] // 使数据能存能读能改
public class GameData
{
    public int currency; // 货币

    public SerializableDictionary<string, bool> skillTree;//可序列化字典-技能
    public SerializableDictionary<string, int> inventory; //可序列化字典-仓库物品
    public List<string> equipmentId; //已装备物品

    public SerializableDictionary<string, bool> checkpoints; // 可序列化字典-检查点
    public string closestCheckpointId;  // 最近的点亮检查点

    public SerializableDictionary<StatType, int> statsAddPoints; // 可序列化字典-加点数据

    public float lostCurrencyX; // 丢失灵魂标记X轴
    public float lostCurrencyY; // 丢失灵魂标记Y轴
    public int lostCurrencyAmount; // 丢失灵魂数量

    public SerializableDictionary<string, float> volumeSettings; //可序列化字典-音量设置

    // 初始化游戏数据
    public GameData()
    {
        lostCurrencyX = 0;
        lostCurrencyY = 0;
        lostCurrencyAmount = 0;

        currency = 0;
        skillTree = new SerializableDictionary<string, bool>();
        inventory = new SerializableDictionary<string, int>();
        equipmentId = new List<string>();

        closestCheckpointId = string.Empty;
        checkpoints = new SerializableDictionary<string, bool>();

        volumeSettings = new SerializableDictionary<string, float>();

        statsAddPoints = new SerializableDictionary<StatType, int>();
    }
}
