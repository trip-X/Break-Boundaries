using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PopUpTextFX : MonoBehaviour
{
    private TextMeshPro myText; // 文本组件

    [SerializeField] private float speed;   // 文本上浮速度
    [SerializeField] private float disappearingSpeed; // 文本消失速度
    [SerializeField] private float colorDisapperanceSpeed;  // 文本透明度消失速率
    [SerializeField] private float lifeTime; // 文本的存活时长

    private float textTimer; // 文本存活计时器

    void Start()
    {
        myText = GetComponent<TextMeshPro>();
        textTimer = lifeTime;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, transform.position.y + 1), speed * Time.deltaTime);  // 文本向上移动
        textTimer -= Time.deltaTime;

        if (textTimer < 0)
        {
            float alpha = myText.color.a - colorDisapperanceSpeed * Time.deltaTime;
            myText.color = new Color(myText.color.r, myText.color.g, myText.color.b, alpha); // 文本逐渐透明

            if (myText.color.a < 50)
                speed = disappearingSpeed;

            if (myText.color.a <= 0)
                Destroy(gameObject);
        }
            
    }
}
