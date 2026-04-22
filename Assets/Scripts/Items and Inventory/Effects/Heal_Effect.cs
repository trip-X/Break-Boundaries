using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "Heal effect", menuName = "Data/Item effect/Heal effect")]
public class Heal_Effect : ItemEffect
{
    [Range(0f, 1f)]
    [SerializeField] private float healPercent; // 回血比例

    public override void ExecuteEffect(Transform _respondPosition)
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>(); // 获取角色属性

        int healAmount = Mathf.RoundToInt(playerStats.GetMaxHealthValue() * healPercent); // 计算回血数量

        playerStats.IncreaseHealthBy(healAmount); // 角色回血
    }
}
