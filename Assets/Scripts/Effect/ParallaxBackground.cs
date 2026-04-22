using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private GameObject cam;

    [SerializeField] private float parallaxEffect; // 取值 0=背景完全不随相机移动；1=背景与相机同步移动；

    private float xPosition; //记录背景初始的X轴位置，作为视差移动的基准
    private float length; //记录背景世界空间宽度，用于循环滚动判断

    void Start()
    {
        cam = GameObject.Find("Main Camera");

        length = GetComponent<SpriteRenderer>().bounds.size.x; // 获取当前对象的SpriteRenderer组件 → 取其包围盒（bounds）→ 取X轴尺寸（size.x）= 背景宽度
        xPosition = transform.position.x; // 记录背景初始的X轴位置，作为后续视差计算的基准值
    }

    void Update()
    {
        // 计算相机移动的"基准距离"(背景已经相对于相机移动的长度)：相机X轴位移 × (1 - 视差系数)，该值用于判断背景是否超出可视范围，需触发循环滚动
        float distanceMoved = cam.transform.position.x * (1 - parallaxEffect);
        // 计算背景需要移动的实际距离（背景需要移动的绝对距离）：相机X轴位移 × 视差系数，视差系数越小，背景移动距离越短，视觉上越"远"
        float distanceToMove = cam.transform.position.x * parallaxEffect;

        // 更新背景的世界位置：Y轴保持不变，X轴 = 初始X位置 + 背景应移动的距离，让背景随相机X轴移动
        transform.position = new Vector3(xPosition + distanceToMove, transform.position.y);

        // 当相机基准移动距离超过「初始X位置 + 背景宽度」时 → 背景向右滚动到边界，将背景初始X位置向后偏移一个宽度，实现背景循环（避免相机右移时露出空白）
        if (distanceMoved > xPosition + length)
            xPosition = xPosition + length;
        // 当相机基准移动距离小于「初始X位置 - 背景宽度」时 → 背景向左滚动到边界，将背景初始X位置向前偏移一个宽度，实现背景循环（避免相机左移时露出空白）
        else if (distanceMoved < xPosition - length)
            xPosition = xPosition - length;
    }
}
