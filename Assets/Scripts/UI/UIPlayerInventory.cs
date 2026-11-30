using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
public class UIPlayerInventory : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private GameObject _listItemPrefab;
    [SerializeField] private Transform _listContainer;
    public List<GameObject> _spawnedItems = new List<GameObject>();
    [Header("Input")]
    [SerializeField] private InputActionReference _toggleInventoryIA;
    [Space]
    public PlayerInventory _playerInventory;
    private bool _isOpen;
    void Start()
    {
        _canvasGroup.alpha = 0;
        _toggleInventoryIA.action.started += ToggleInventory;
        _playerInventory = PlayerInventory.Instance;
    }

    // Update is called once per frame
    private void ToggleInventory(InputAction.CallbackContext ctx)
    {
        if (_isOpen)
            HideInventory();
        else
            ShowInventory();
    }
    private void ShowInventory()
    {
        foreach (var stack in _playerInventory.Inventory)
        {
            var itemGO = Instantiate(_listItemPrefab, _listContainer);
            _spawnedItems.Add(itemGO);
            Destroy(itemGO);


        }

            _isOpen = true;
        _canvasGroup.alpha = 1;

    }

    private void HideInventory()
    {
        _isOpen = false;
        _canvasGroup.alpha = 0;
    }
}
