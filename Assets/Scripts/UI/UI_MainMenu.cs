using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_MainMenu : MonoBehaviour
{
    [SerializeField] private string sceneName = "MainScene";    // 要加载的游戏场景名称
    [SerializeField] private GameObject continueButton;         // 继续游戏按钮 
    [SerializeField] UI_FadeScreen fadeScreen;                  // 渐隐屏幕组件

    private void Start()
    {
        // 如果SaveManager检测到无存档数据，隐藏继续游戏按钮
        if (SaveManager.instance.HasSavedData() == false)
            continueButton.SetActive(false);
    }

    // 继续游戏
    public void ContinueGame()
    {
        StartCoroutine(LoadSceneWithFadeEffect(1.5f)); // 启动协程，带渐隐效果加载游戏场景（延迟1.5秒）
    }

    // 新建游戏
    public void NewGame()
    {
        SaveManager.instance.DeleteSaveData();          // 删除原有存档数据
        StartCoroutine(LoadSceneWithFadeEffect(1.5f));  // 启动协程，带渐隐效果加载游戏场景
    }

    // 退出游戏
    public void ExitGame()
    {
#if UNITY_EDITOR
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = false;
        }
#endif
        // 运行时（PC/移动端/主机等）：退出应用
#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS
        Application.Quit();
#endif
    }

    // 带渐隐效果加载场景的协程方法

    IEnumerator LoadSceneWithFadeEffect(float _delay)
    {
        fadeScreen.FadeOut();

        yield return new WaitForSeconds(_delay);

        SceneManager.LoadScene(sceneName);
    }
}
