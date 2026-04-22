using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CreateAssetMenu：在Unity编辑器创建该类型配置文件的菜单
[CreateAssetMenu(fileName = "Ice and Fire effect", menuName = "Data/Item effect/Ice and Fire")]
public class IceAndFire_Effect : ItemEffect
{
    [SerializeField] private GameObject iceAndFirePrefab; // 存储冰火特效的预制体
    [SerializeField] private float xVelocity; // 特效预制体的水平移动速度

    public override void ExecuteEffect(Transform _respondPosition)
    {
        Player player = PlayerManager.instance.player; // 获取Player组件，用于后续判断玩家状态和朝向

        bool thirdAttack = player.primaryAttack.comboCounter == 2; // 判断是否为第三次普攻

        if (thirdAttack)
        {
            // 实例化特效的预制体，因为该特效有左右之分，所以不像其他特效一样第三个参数用Quaternion.identity，而是要参照玩家方向
            GameObject newIceAndFire = Instantiate(iceAndFirePrefab, _respondPosition.position, player.transform.rotation); 
            newIceAndFire.GetComponent<Rigidbody2D>().velocity = new Vector2(xVelocity * player.facingDir, 0); // 设置特效水平速度（基于玩家方向）
            Destroy(newIceAndFire, 3); // 3秒后销毁特效对象
        }

        
    }
}
