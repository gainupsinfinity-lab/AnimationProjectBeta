using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResourcesManager : MonoBehaviour
{
    // Start is called before the first frame update
    #region singleton

    public static ResourcesManager Instance { get; private set; }

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
    }

    #endregion

    public List<ItemData> ItemsData { get; private set; } = new List<ItemData>();
   

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        ItemsData = Resources.LoadAll<ItemData>("Data/Items").ToList();
        print(ItemsData.Count);
    }
    private void Update()
    {
       
    }

    public ItemData GetItemFromID(string id)
    {
        
        var stringId= ItemsData.Find(data => data.ItemID == id);
       
        return stringId;
      

    }
    
}
