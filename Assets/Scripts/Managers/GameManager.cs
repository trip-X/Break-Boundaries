using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveManager
{
    public static GameManager instance;

    [SerializeField] private Checkpoint[] checkpoints;  // 检查点列表
    [SerializeField] private string closestCheckpointId;// 距离玩家最近的检查点id

    [Header("lost currency")]
    [SerializeField] private GameObject lostCurrencyPrefab; // 丢失灵魂预制体
    public int lostCurrencyAmount;                          // 丢失灵魂数量
    [SerializeField] private float lostCurrencyX;           // 丢失灵魂X轴
    [SerializeField] private float lostCurrencyY;           // 丢失灵魂Y轴

    private int enemyLevel;
    private int enemyLevelModify = 0;
    private int enemyTotal;

    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;

        checkpoints = FindObjectsOfType<Checkpoint>(); // 要放在Awake才能加载正确的checkpoint
    }

    private void Start()
    {
        
    }

    public int GetEnemyLevel() 
    {
        enemyLevel = Mathf.Max(1, (enemyTotal / 10) + 1 + enemyLevelModify);

        return enemyLevel;
    }

    public int EnemyAdd() => enemyTotal++;

    public void EnemyLevelUp() => enemyLevelModify++;

    public void EnemyLevelDown()
    {
        if (GetEnemyLevel() == 1)
            return;
        else
            enemyLevelModify--;
    }

    // 重启当前场景
    public void RestartScence()
    {
        SaveManager.instance.SaveGame();  // 重新开始游戏前要先保存游戏
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void LoadData(GameData _data)
    {
        LoadLostCurrency(_data);
        LoadCheckpoint(_data);
        LoadClosestCheckpoint(_data);

    }


    public void SaveData(ref GameData _data)
    {
        // 记录掉落灵魂信息
        _data.lostCurrencyAmount = lostCurrencyAmount;
        _data.lostCurrencyX = PlayerManager.instance.player.transform.position.x;
        _data.lostCurrencyY = PlayerManager.instance.player.transform.position.y;

        if (FindClosestCheckpoint())
            _data.closestCheckpointId = FindClosestCheckpoint().id;

        _data.checkpoints.Clear();

        foreach (Checkpoint checkpoint in checkpoints)
        {
            _data.checkpoints.Add(checkpoint.id, checkpoint.activationStatus);
        }
    }

    // 找出最近的点亮检查点
    private Checkpoint FindClosestCheckpoint()
    {
        float closestDistance = Mathf.Infinity;
        Checkpoint closestCheckpoint = null;

        foreach (var checkpoint in checkpoints)
        {
            float distanceToCheckpoint = Vector2.Distance(PlayerManager.instance.player.transform.position, checkpoint.transform.position);

            if (distanceToCheckpoint < closestDistance && checkpoint.activationStatus == true)
            {
                closestDistance = distanceToCheckpoint;
                closestCheckpoint = checkpoint;
            }
        }

        return closestCheckpoint;
    }

    // 加载掉落灵魂
    private void LoadLostCurrency(GameData _data)
    {
        lostCurrencyAmount = _data.lostCurrencyAmount;
        lostCurrencyX = _data.lostCurrencyX;
        lostCurrencyY = _data.lostCurrencyY;

        // 以lostCurrencyAmount判断玩家是否有掉落灵魂
        if (lostCurrencyAmount > 0)
        {
            GameObject newLostCurrency = Instantiate(lostCurrencyPrefab, new Vector3(lostCurrencyX, lostCurrencyY), Quaternion.identity);
            newLostCurrency.GetComponent<LostCurrencyController>().currency = lostCurrencyAmount;
        }

        lostCurrencyAmount = 0; // 玩家如果没有及时捡起灵魂则再次进入游戏清空掉落灵魂
    }

    // 加载检查点
    private void LoadCheckpoint(GameData _data)
    {
        // 点亮已经过的检查点
        foreach (KeyValuePair<string, bool> pair in _data.checkpoints)
        {
            foreach (Checkpoint checkpoint in checkpoints)
            {
                if (checkpoint.id == pair.Key && pair.Value == true)
                    checkpoint.ActivateCheckpoint();
            }
        }
    }

    // 加载最近检查点
    private void LoadClosestCheckpoint(GameData _data)
    {
        if (_data.closestCheckpointId == null)
            return;

        closestCheckpointId = _data.closestCheckpointId; // 获取记录的最近点亮的检查点

        // 将角色初始放置在最近点亮的检查点
        foreach (Checkpoint checkpoint in checkpoints)
        {
            if (closestCheckpointId == checkpoint.id)
            {
                PlayerManager.instance.player.transform.position = checkpoint.transform.position;
            }
        }
    }

    // 暂停游戏，true为暂停，false为继续
    public void PauseGame(bool _pause)
    {
        if (_pause)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }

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
}
