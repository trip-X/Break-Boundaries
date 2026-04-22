using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "Buff effect", menuName = "Data/Item effect/Buff effect")]
public class Buff_Effect : ItemEffect
{
    private PlayerStats stats;
    [SerializeField] private StatType buffType;     //buff 提升的属性类型
    [SerializeField] private int buffAmount;        // buff提升的数值
    [SerializeField] private float buffDuration;    // buff持续时间

    public override void ExecuteEffect(Transform _respondPosition)
    {
        stats = PlayerManager.instance.player.GetComponent<PlayerStats>();
        stats.IncreaseStatBy(buffAmount, buffDuration, stats.GetStat(buffType)); //提升某项属性值
    }

}
