using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Blackhole_HotKey_Controller : MonoBehaviour
{
    private SpriteRenderer sr;
    private KeyCode myHotKey; // 当前热键对应的按键码
    private TextMeshProUGUI myText; //TMP文本组件，用于显示热键对应的按键文字

    private Transform meEnemy; //关联的敌人Transform组件，记录当前热键绑定的敌人对象
    private Blackhole_Skill_Controller blackHole;

    //_myNewHotKey 分配给当前热键的按键码; _myEnemy 热键绑定的敌人Transform; _myBlackhole 当前关联的黑洞技能控制器实例
    public void SetupHotKey(KeyCode _myNewHotKey, Transform _myEnemy, Blackhole_Skill_Controller _myBlackhole)
    {
        sr = GetComponent<SpriteRenderer>();
        myText = GetComponentInChildren<TextMeshProUGUI>();

        meEnemy = _myEnemy;
        blackHole = _myBlackhole;

        myHotKey = _myNewHotKey;
        myText.text = _myNewHotKey.ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(myHotKey))
        {
            blackHole.AddEnemyToList(meEnemy); // 调用黑洞控制器的AddEnemyToList方法，将当前热键绑定的敌人添加到黑洞目标列表
            myText.color = Color.clear; // 将热键文本颜色设为透明
            sr.color = Color.clear; // 将热键图标颜色设为透明
        }
    }
}
