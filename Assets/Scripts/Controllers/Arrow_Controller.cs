using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow_Controller : MonoBehaviour
{
    [SerializeField] private int damage; // 造成的伤害值
    [SerializeField] private string targetLayerName = "Player"; // 目标层名称

    [SerializeField] private float xVelocity;   // X轴方向的移动速度
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private bool canMove;      // 箭头移动
    [SerializeField] private bool flipped;      // 箭头翻转

    private CharacterStats myStats;             // 属性

    private void Update()
    {
        if(canMove)
            rb.velocity = new Vector2(xVelocity, rb.velocity.y); // 设置刚体的2D速度
    }

    // 初始化弓箭
    public void SetupArrow(float _speed, CharacterStats _myStats)
    {
        xVelocity = _speed;
        myStats = _myStats;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayerName)) // 判断碰撞目标的层是否为设定的目标层
        {
            myStats.DoDamage(collision.GetComponent<CharacterStats>());

            StuckInto(collision); // 让箭头嵌入碰撞目标
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))  // 否则如果碰撞目标的层是Ground
            StuckInto(collision); // 让箭头嵌入地面
    }

    // 让箭头嵌入指定碰撞体
    private void StuckInto(Collider2D collision)
    {
        GetComponentInChildren<ParticleSystem>().Stop();    // 获取箭头子物体中的粒子系统组件，并停止粒子播放
        GetComponent<CapsuleCollider2D>().enabled = false;  // 禁用箭头自身的胶囊碰撞体
        canMove = false;                                    // 禁止箭头移动
        rb.isKinematic = true;                              // 将刚体设为运动学
        rb.constraints = RigidbodyConstraints2D.FreezeAll;  // 冻结刚体所有2D约束（位置、旋转都固定）
        transform.parent = collision.transform;             // 将箭头的父物体设为碰撞目标的transform，让箭头跟随目标移动

        Destroy(gameObject, Random.Range(4, 6));            // 销毁箭头游戏对象
    }

    // 翻转箭头朝向
    public void FlipArrow()
    {
        if (flipped) // 翻转过就返回
            return;

        xVelocity = xVelocity * -1;     // 将X轴速度取反
        flipped = true;                 // 标记箭头已翻转
        transform.Rotate(0, 180, 0);    // 绕Y轴旋转180度
        targetLayerName = "Enemy";      // 将目标层改为Enemy（敌人层）
    }
}
