using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;          // 静态单例实例

    [SerializeField] private string fileName;   // 存档文件的名称
    [SerializeField] private string filePath = "Data/GameData";
    [SerializeField] private bool encryptData;  // 是否对保存的数据进行加密

    private GameData gameData;                  // 存档数据对象
    private List<ISaveManager> saveManagers;    // 存储所有实现了ISaveManager接口的对象列表，统一管理其存档/读档
    private FileDataHandler dataHandler;        // 文件数据处理器


    [ContextMenu("Delete save file")] // 在Inspector面板的该组件右键菜单中添加选项，点击执行该方法
    // 删除数据文件
    public void DeleteSaveData()
    {
        dataHandler = new FileDataHandler(filePath, fileName, encryptData);
        //dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        dataHandler.Delete();
    }


    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;

        dataHandler = new FileDataHandler(filePath, fileName, encryptData);
        saveManagers = FindAllSaveManagers(); // 查找所有实现了ISaveManager接口的对象
        LoadGame(); // 由于Inventory类加载比SaveManager类早，所以LoadGame()要放在Awake里
        //Debug.Log(Application.persistentDataPath);
    }

    private void Start()
    {

    }

    // 新建游戏
    public void NewGame()
    {
        gameData = new GameData();
    }

    // 加载游戏
    public void LoadGame()
    {
        gameData = dataHandler.Load();

        if (gameData == null)
        {
            NewGame();
        }

        // 遍历所有可存档对象，调用其LoadData方法同步存档数据
        foreach (ISaveManager saveManager in saveManagers)
        {
            saveManager.LoadData(gameData);
        }
    }

    // 保存游戏
    public void SaveGame()
    {
        // 遍历所有可存档对象，调用其SaveData方法收集当前状态到gameData
        foreach (ISaveManager saveManager in saveManagers)
        {
            saveManager.SaveData(ref gameData);
        }

        dataHandler.Save(gameData);
    }

    // 退出程序
    private void OnApplicationQuit()
    {
        SaveGame();
    }

    // 查找所有实现了ISaveManager接口的MonoBehaviour对象
    private List<ISaveManager> FindAllSaveManagers()
    {
        // 查找所有MonoBehaviour组件，并筛选出实现了ISaveManager接口的对象
        IEnumerable<ISaveManager> saveManagers = FindObjectsOfType<MonoBehaviour>().OfType<ISaveManager>();

        return new List<ISaveManager>(saveManagers);
    }

    // 是否有保存记录
    public bool HasSavedData()
    {
        if (dataHandler.Load() != null)
        {
            return true;
        }

        return false;
    }
}
