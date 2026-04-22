using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class FileDataHandler
{
    private string dataDirPath = "";    // 存档数据的目录路径
    private string dataFileName = "";   // 存档数据的文件名

    private bool encryptData = false;       // 是否加密保存数据的开关
    private string codeWord = "alexdev";    // 加密解密的密钥

    // 初始化存档目录和文件名
    public FileDataHandler(string _dataDirPath, string _dataFileName, bool _encryptData)
    {
        dataDirPath = _dataDirPath;
        dataFileName = _dataFileName;
        encryptData = _encryptData;
    }

    // 保存数据到文件
    public void Save(GameData _data)
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName); // 拼接完整的存档文件路径

        try
        { 
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)); // 创建目录（如果目录不存在），确保文件路径有效

            string dataToStore = JsonUtility.ToJson(_data, true); // 将GameData对象序列化为格式化的JSON字符串,同时写入变量名和值

            // 如果开启加密，对JSON字符串进行异或加密
            if (encryptData)
                dataToStore = EncryptDecrypt(dataToStore);

            using (FileStream stream = new FileStream(fullPath, FileMode.Create)) // 创建文件流（覆盖模式），用于写入文件
            {
                using (StreamWriter writer = new StreamWriter(stream)) // 创建流写入器，基于文件流写入文本
                {
                    writer.Write(dataToStore); // 将JSON字符串写入文件
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Error on trying to save data to file" + fullPath + "\n" + e);
        }
    }

    // 从文件加载数据
    public GameData Load()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);  // 拼接完整的存档文件路径
        GameData loadData = null;

        if (File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";

                using (FileStream stream = new FileStream(fullPath, FileMode.Open)) // 创建文件流（打开模式），用于读取文件
                {
                    using (StreamReader reader = new StreamReader(stream)) // 创建流读取器，基于文件流读取文本
                    {
                        dataToLoad = reader.ReadToEnd(); // 读取文件全部内容到字符串
                    }
                }
                // 如果数据加密过，先解密
                if (encryptData)
                    dataToLoad = EncryptDecrypt(dataToLoad);

                loadData = JsonUtility.FromJson<GameData>(dataToLoad); // 将JSON字符串反序列化为GameData对象
            }
            catch (Exception e)
            {
                Debug.LogError("Error on trying to load data from file:" + fullPath + "\n" + e);
            }
        }
        return loadData;
    }

    // 删除数据文件
    public void Delete()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    // 异或加密/解密方
    private string EncryptDecrypt(string _data)
    {
        // 存储处理后的字符串
        string modifiedData = "";

        // 遍历输入字符串的每个字符
        for (int i = 0; i < _data.Length; i++)
        {
            // 异或运算：当前字符 ^ 密钥对应位置的字符（i % codeWord.Length确保密钥循环使用）
            // 转换为char类型后拼接到结果字符串
            modifiedData += (char)(_data[i] ^ codeWord[i % codeWord.Length]);
        }

        // 返回加密/解密后的字符串
        return modifiedData;
    }
}
