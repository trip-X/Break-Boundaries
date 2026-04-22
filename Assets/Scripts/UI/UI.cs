using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI : MonoBehaviour, ISaveManager
{
    [Header("End screen")]
    [SerializeField] private UI_FadeScreen fadeScreen;  // 渐隐屏幕的UI_FadeScreen组件（用于场景切换/结束界面的渐隐效果）
    [SerializeField] private GameObject endText;        // 游戏结束文本的GameObject
    [SerializeField] private GameObject restartButton;  // 重新开始按钮的GameObject
    [Space]

    [SerializeField] private GameObject characterUI;    // 角色UI面板
    [SerializeField] private GameObject skillTreeUI;    // 技能树面板
    [SerializeField] private GameObject craftUI;        // 锻造台面板
    [SerializeField] private GameObject optionUI;       // 选项界面
    [SerializeField] private GameObject inGameUI;       // 游戏界面

    public UI_ItemToolTip itemToolTip;  // 物品信息面板
    public UI_StatToolTip statToolTip;  // 属性信息面板
    public UI_CraftWindow craftWindow;  // 锻造台界面
    public UI_SkillToolTip skillToolTip;// 技能信息面板

    [SerializeField] private UI_VolumeSilder[] volumeSettings;

    private void Awake()
    {
        SwitchTo(skillTreeUI);
        // 要先在初始加载skillTreeUI，因为如果不加载，则Skill部分代码里的Start函数里为按钮安装监听器会先执行，
        // 导致所有技能按钮的unlocked判定为空（即为false），导致后续技能效果无法生效。

        fadeScreen.gameObject.SetActive(true); // 要先激活fadeScreen，否则会在player死亡时报错
    }

    void Start()
    {
        SwitchTo(inGameUI);

        itemToolTip.gameObject.SetActive(false);
        statToolTip.gameObject.SetActive(false);
        skillToolTip.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
            SwitchWithKeyTo(characterUI);

        if (Input.GetKeyDown(KeyCode.B))
            SwitchWithKeyTo(craftUI);

        if (Input.GetKeyDown(KeyCode.K))
            SwitchWithKeyTo(skillTreeUI);

        if (Input.GetKeyDown(KeyCode.O))
            SwitchWithKeyTo(optionUI);
    }

    // 点击切换UI面板
    public void SwitchTo(GameObject _menu)
    {
        // 遍历当前UI组件所在游戏对象的所有子对象,将所有菜单隐藏
        for (int i = 0; i < transform.childCount; i++)
        {
            bool fadeScreen = transform.GetChild(i).GetComponent<UI_FadeScreen>() != null; // 需要此行代码使fade screen 激活

            if (!fadeScreen)
                transform.GetChild(i).gameObject.SetActive(false);
        }

        // 检查目标菜单对象是否不为空
        if (_menu != null)
        {
            _menu.SetActive(true); // 不为空则将目标菜单显示出来
            AudioManager.instance.PlaySFX(8, null);
        }

        if (GameManager.instance != null)
        {
            if (_menu == inGameUI)
                GameManager.instance.PauseGame(false);
            else
                GameManager.instance.PauseGame(true);
        }
    }

    // 按键切换UI面板
    public void SwitchWithKeyTo(GameObject _menu)
    {
        if (_menu != null && _menu.activeSelf)
        {
            _menu.SetActive(false);
            CheckForInGameUI(); // 如果关闭菜单则显示游戏内信息
            return;
        }

        SwitchTo(_menu);
    }

    // 所有面板关闭时自动显示界面UI
    private void CheckForInGameUI()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf && transform.GetChild(i).GetComponent<UI_FadeScreen>() == null)
                return;
        }

        SwitchTo(inGameUI);
    }

    // 切换到游戏结束界面的公共方法
    public void SwitchOnEndScreen()
    {
        fadeScreen.FadeOut(); // 调用渐隐屏幕的FadeOut方法
        StartCoroutine(EndScreenCoroutine()); // 启动协程，分步显示结束界面元素
    }

    // 游戏结束界面的协程
    IEnumerator EndScreenCoroutine()
    {
        yield return new WaitForSeconds(2);
        endText.SetActive(true);
        yield return new WaitForSeconds(1);
        restartButton.SetActive(true);
    }

    // 重新开始按钮的点击事件方法
    public void RestartGameButton() => GameManager.instance.RestartScence();

    // 退出游戏按钮
    public void ExitGameButton() => GameManager.instance.ExitGame();

    public void LoadData(GameData _data)
    {
        foreach (KeyValuePair<string, float> pair in _data.volumeSettings)
        {
            foreach (UI_VolumeSilder item in volumeSettings)
            {
                if (item.parameter == pair.Key)
                    item.LoadSlider(pair.Value);
            }
        }
    }

    public void SaveData(ref GameData _data)
    {
        _data.volumeSettings.Clear();

        foreach (UI_VolumeSilder item in volumeSettings)
        {
            _data.volumeSettings.Add(item.parameter, item.slider.value);
        }
    }
}
