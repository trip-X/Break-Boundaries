using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class UI_StatSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private UI ui;

    [SerializeField] private string statName;   // 属性名，用于命名界面的GameObject和属性名文本
    [SerializeField] private StatType statType; // 属性类型
    [SerializeField] private TextMeshProUGUI statValueText; // 属性值文本
    [SerializeField] private TextMeshProUGUI statNameText;  // 属性名文本
    [SerializeField] private string statDescription; // 属性介绍文本
    [SerializeField] private GameObject AddBtn;
    [SerializeField] private GameObject ExitBtn;
    [SerializeField] private GameObject SaveBtn;

    private int bufferValue;    //暂存值
    private int realValue;      //实际值

    private PlayerStats playerStats;

    private bool inChange;      //加点标记

    private Player player;


    private void OnValidate()
    {
        gameObject.name = "Stat - " + statName; //命名GameObject

        if (statNameText != null)
            statNameText.text = statName; //命名属性名文本

    }

    private void Awake()
    {
        if(AddBtn != null)
            AddBtn.GetComponent<Button>().onClick.AddListener(() => AddPoint());
        if (ExitBtn != null)
            ExitBtn.GetComponent<Button>().onClick.AddListener(() => ExitAddPoint());
        if (SaveBtn != null)
            SaveBtn.GetComponent<Button>().onClick.AddListener(() => SavePoint());
    }

    void Start()
    {
        playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        ui = GetComponentInParent<UI>();

        realValue = playerStats.GetStat(statType).GetValue();
        bufferValue = realValue;

        inChange = false;

        player = PlayerManager.instance.player;
    }

    private void Update()
    {
        if (inChange)
        { 
            ExitBtn.SetActive(true);
            SaveBtn.SetActive(true);
        }

        UpdateStatValueUI();
    }

    // 更新属性界面的数值
    public void UpdateStatValueUI()
    {
        if (!inChange)
        {
            if (playerStats != null)
            {
                statValueText.text = realValue.ToString();

                // 详细计算部分属性
                if (statType == StatType.health)
                    statValueText.text = playerStats.GetMaxHealthValue().ToString();
                if (statType == StatType.damage)
                    statValueText.text = (playerStats.damage.GetValue() + playerStats.strength.GetValue()).ToString();
                if (statType == StatType.critPower)
                    statValueText.text = (playerStats.critPower.GetValue() + playerStats.strength.GetValue()).ToString();
                if (statType == StatType.critChance)
                    statValueText.text = (playerStats.critChance.GetValue() + playerStats.agility.GetValue()).ToString();
                if (statType == StatType.evasion)
                    statValueText.text = (playerStats.evasion.GetValue() + playerStats.agility.GetValue()).ToString();
                if (statType == StatType.magicResistance)
                    statValueText.text = (playerStats.magicResistance.GetValue() + playerStats.intelligence.GetValue() * 3).ToString();
                if (statType == StatType.fireDamage)
                    statValueText.text = playerStats.fireDamage.GetValue().ToString();
                if (statType == StatType.iceDamage)
                    statValueText.text = playerStats.iceDamage.GetValue().ToString();
                if (statType == StatType.lightingDamage)
                    statValueText.text = playerStats.lightingDamage.GetValue().ToString();
                if (statType == StatType.armor)
                    statValueText.text = Mathf.RoundToInt(playerStats.armor.GetValue() + playerStats.vitality.GetValue() * .2f).ToString();
            }
        }
        else
        {
            statValueText.text = bufferValue.ToString();
        }   
    }

    public void AddPoint()
    {
        inChange = true;
        ExitBtn.SetActive(true);
        SaveBtn.SetActive(true);
        bufferValue++;
        playerStats.addPointNumber++;
    }

    public void ExitAddPoint()
    {
        inChange = false;
        bufferValue = realValue;
        ExitBtn.SetActive(false);
        SaveBtn.SetActive(false);
    }

    public void SavePoint()
    {
        inChange = false;

        if (!PlayerManager.instance.HaveEnoughMoney(playerStats.addPointNumber * playerStats.pointPrice))
        {
            bufferValue = realValue;
        }
        else
        {
            if (bufferValue != realValue)
            {
                playerStats.AddPoint(statType, bufferValue - realValue);
                if (statType == StatType.strength)
                    player.stats.strength.AddModifier(bufferValue - realValue);
                if (statType == StatType.agility)
                    player.stats.agility.AddModifier(bufferValue - realValue);
                if (statType == StatType.intelligence)
                    player.stats.intelligence.AddModifier(bufferValue - realValue);
                if (statType == StatType.vitality)
                    player.stats.vitality.AddModifier(bufferValue - realValue);

                PlayerManager.instance.UpdateNowSoulsUI();
            }

            realValue = bufferValue;

            
        }
       
        
        inChange = false;
        ExitBtn.SetActive(false);
        SaveBtn.SetActive(false);
    }




    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.statToolTip.ShowStatToolTip(statDescription);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.statToolTip.HideStatToolTip();
    }
}
