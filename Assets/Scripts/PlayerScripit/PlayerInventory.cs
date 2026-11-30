using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    #region singleton

    public static PlayerInventory Instance { get; private set; }
    

    private void Awake()
    {
        if (!Instance)
            Instance = this;
    }

    #endregion
    #region events

    public event Action InventoryChanged;

    #endregion


    [Serializable]
    public class ItemStack
    {
        public ItemData ItemData;
        public ItemData ItemName;
        public int StackAmount = 1;
    }
    

    [SerializeField] private List<ItemStack> _inventory = new List<ItemStack>();

   
    public List<ItemStack> Inventory => _inventory;
    private SaveManager _saveManager;
    private void Start()
    {
        _saveManager = SaveManager.Instance;

        _saveManager.SaveEvent += OnSave;
        _saveManager.LoadEvent += OnLoad;
       
    }
    public bool IsThereItem(ItemData data)
    {
        return _inventory.Any(stack => stack.ItemData.ItemID == data.ItemID);

    }
    


    public void AddItem(ItemData data)
    {
        if (!data.CanStack || !IsThereItem(data))
        {
            _inventory.Add(new ItemStack { ItemData = data });

            InventoryChanged?.Invoke();
          
            return;
        }
        var freeStack = GetFirstAvailableStack(data);

        if (freeStack == null)
        {
            _inventory.Add(new ItemStack { ItemData = data });

            InventoryChanged?.Invoke();
           
            return;
        }
        freeStack.StackAmount++;
        InventoryChanged?.Invoke();
       


    }
    public void RemoveItem(ItemData data)
    {
        if (!IsThereItem(data))
            return;

        var firstStack = _inventory.Find(stack => stack.ItemData.ItemID == data.ItemID);
        firstStack.StackAmount--;

        if (firstStack.StackAmount == 0)
            _inventory.Remove(firstStack);
        InventoryChanged?.Invoke();
    }
    private ItemStack GetFirstAvailableStack(ItemData data)
    {
        var retVal = _inventory.Find(stack =>
        stack.ItemData.ItemID == data.ItemID && stack.StackAmount < data.MaxStackAmount);
        return retVal;
    }
    

    #region save callbacks

    private void OnSave()
    {
        _saveManager.Data.InventoryItemsIDs =
            _inventory.Select(stack => new KeyValuePair<string, int>(stack.ItemData.ItemID, stack.StackAmount)).ToList();
    }

    private void OnLoad()
    {
        var itemsIDs = _saveManager.Data.InventoryItemsIDs;

        _inventory = itemsIDs.Select(kv =>
            new ItemStack
            {
                ItemData = ResourcesManager.Instance.GetItemFromID(kv.Key),
                StackAmount = kv.Value
            }).ToList();

        InventoryChanged?.Invoke();
    }
   
    #endregion

}

