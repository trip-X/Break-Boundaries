using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    [SerializeField] private float xLimit = 960;
    [SerializeField] private float yLimit = 540;

    [SerializeField] private float xOffect = 150;
    [SerializeField] private float yOffect = 150;

    // 调整显示
    public virtual void AdjustPosition()
    {
        //根据鼠标位置显示技能描述框
        Vector2 mousePosition = Input.mousePosition;

        float newXOffset = 0;
        float newYOffset = 0;

        if (mousePosition.x > xLimit)
            newXOffset = -xOffect;
        else
            newXOffset = xOffect;

        if (mousePosition.y > yLimit)
            newYOffset = -yOffect;
        else
            newYOffset = yOffect;

        transform.position = new Vector2(mousePosition.x + newXOffset, mousePosition.y + newYOffset);
    }

    // 调整字体
    public void AdjustFontSize(TextMeshProUGUI _text)
    {
        if (_text.text.Length > 12)
            _text.fontSize = _text.fontSize * .8f;
    }
}
