using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfterImageFX : MonoBehaviour
{
    private SpriteRenderer sr;      // 渲染器组件
    private float colorLooseRate;   // 残影消失速率

    // 初始化残影
    public void SetupAfterImage(float _loosingSpeed, Sprite _spriteImage)
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = _spriteImage;
        colorLooseRate = _loosingSpeed;
    }

    private void Update()
    {
        float alpha = sr.color.a - colorLooseRate * Time.deltaTime;         // 计算当前透明度
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);    // 重新设置残影颜色

        // 当完全透明时，销毁游戏物体释放资源
        if (sr.color.a <= 0)
            Destroy(gameObject);
    }
}
