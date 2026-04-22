using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour, ISaveManager
{
    public static PlayerManager instance;
    public Player player;

    public int currency; // 解锁技能的货币

    [Header("Souls info")]
    [SerializeField] private List<TextMeshProUGUI> currentSoul;   // 货币显示文本
    [SerializeField] private float soulsAmount;             // 灵魂（货币）数量
    [SerializeField] private float increaseRate = 100;      // 灵魂显示增长数量
    [SerializeField] private GameObject currencyTip;


    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }

    public bool CheckEnoughMoney(int _price)
    {
        if (_price > currency)
            return false;

        return true;
    }

    // 货币使用判定
    public bool HaveEnoughMoney(int _price)
    {
        if (_price > currency)
        {
            ShowCurrencyTip(2f);
            return false;
        }

        currency -= _price;

        return true;
        
    }

    // 获取货币数量
    public int GetCurrency() => currency;

    public void LoadData(GameData _data)
    {
        currency = _data.currency;
    }

    // 保存货币数量
    public void SaveData(ref GameData _data)
    {
        _data.currency = currency;
    }


    public void UpdateSoulsUI()
    {
        if (soulsAmount < GetCurrency())
            soulsAmount += Time.deltaTime * increaseRate;
        else
            soulsAmount = GetCurrency();

        foreach (TextMeshProUGUI item in currentSoul)
            item.text = ((int)soulsAmount).ToString();
    }

    public void UpdateNowSoulsUI()
    {
        foreach (TextMeshProUGUI item in currentSoul)
            item.text = GetCurrency().ToString();
    }


    // 出现提示框2秒
    public void ShowCurrencyTip(float _second)
    {
        CancelInvoke("HideCurrencyTip");

        if (currencyTip == null)
            return;

        currencyTip.SetActive(true);
        StartCoroutine(HideCurrencyTipAfterDelay(_second));
    }

    private IEnumerator HideCurrencyTipAfterDelay(float delay)
    {
        float start = Time.realtimeSinceStartup;
        while (Time.realtimeSinceStartup - start < delay)
        {
            yield return null;
        }
        currencyTip.SetActive(false);
    }
}
