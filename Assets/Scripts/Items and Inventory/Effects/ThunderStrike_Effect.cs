using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "Thunder strike effect", menuName = "Data/Item effect/Thunder strike")]
public class ThunderStrike_Effect : ItemEffect
{
    [SerializeField] private GameObject thunderStrikePrefab; // 雷击特效预制体


    public override void ExecuteEffect(Transform _respondPosition)
    {
        GameObject newThunderStrike = Instantiate(thunderStrikePrefab, _respondPosition.position, Quaternion.identity); // 在敌人位置实例化雷击预制体
        Destroy(newThunderStrike, 1); // 1秒后销毁特效

    }
}
