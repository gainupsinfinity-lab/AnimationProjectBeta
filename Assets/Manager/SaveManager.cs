using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SaveManager : MonoBehaviour
{

    #region singleton

    public static SaveManager Instance { get; private set; }

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
    }

    #endregion

    #region events
    [SerializeField] private string SceneName;
    public delegate void SaveLoadEventHandler();

    public event SaveLoadEventHandler SaveEvent;
    public event SaveLoadEventHandler LoadEvent;

    #endregion

    [Serializable]
    public class SaveData
    {
        public float CurrentHealth;
        public float CurrentMana;
        public float CurrentStamina;
        public Vector3 PlayerPosition;
        //public List<string> InventoryItemsIDs;
        public List<KeyValuePair<string, int>> InventoryItemsIDs = new List<KeyValuePair<string, int>>();
    }

    public SaveData Data { get; private set; }

    private void Start()
    {
        Data = new SaveData();

        DontDestroyOnLoad(gameObject);
    }

    public void Save()
    {
        SaveEvent?.Invoke();

        var path = Application.persistentDataPath + "/Data";

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        var filePath = path + "/game_saved.data";

        if (!File.Exists(filePath))
            File.Create(filePath);

        var settings = new JsonSerializerSettings();
        settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        string data = JsonConvert.SerializeObject(Data, Formatting.Indented, settings);

        //var fs = File.Open(filePath, FileMode.Open);
        File.WriteAllText(filePath, data);

        //PlayerPrefs.Save();
    }

    public void Load()
    {
        var path = Application.persistentDataPath + "/Data";

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        var filePath = path + "/game_saved.data";

        if (!File.Exists(filePath))
        {
            Data = new SaveData();
            return;
        }

        string data = File.ReadAllText(filePath);

        if (string.IsNullOrEmpty(data))
        {
            Data = new SaveData();
            return;
        }

        var settings = new JsonSerializerSettings();
        settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        Data = JsonConvert.DeserializeObject<SaveData>(data, settings);

        LoadEvent.Invoke();
    }

    public void ClearData()
    {
        PlayerPrefs.DeleteAll();
    }
}
