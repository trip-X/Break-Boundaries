using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI skillText; // 技能描述
    [SerializeField] private TextMeshProUGUI skillName; // 技能名
    [SerializeField] private TextMeshProUGUI skillCost; // 技能花费
    [SerializeField] private float defaultNameFontSize; // 技能名字体大小

    // 显示技能描述
    public void ShowToolTip(string _skillDescription,string _skillName, int _price)
    {
        skillName.text = _skillName;
        skillText.text = _skillDescription;
        skillCost.text = "所需灵魂:" + _price.ToString();
        AdjustPosition();
        AdjustFontSize(skillName);
        gameObject.SetActive(true);
    }

    // 隐藏技能描述
    public void HideToolTip()
    {
        skillName.fontSize = defaultNameFontSize;
        gameObject.SetActive(false);
    } 
}
