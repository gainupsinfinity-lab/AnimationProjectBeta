using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class UIPlayerItemInventory : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private GameObject _listItemPrefab;
    [SerializeField] private RectTransform _listContainer;
    [Space]
    [SerializeField] private RectTransform _detailContent; //obj contento in Panel Details
    [SerializeField] private Image _detailImage;
    [SerializeField] private TextMeshProUGUI _detailNameText;
    [SerializeField] private TextMeshProUGUI _detailDescriptionText;


    [Header("Input")]
    [SerializeField] private InputActionReference _toggleInventoryIA;

    private bool _isOpen;
    private List<GameObject> _spawnedItems = new List<GameObject>();
    private PlayerInventory _playerInventory;
    private PlayerMovment _playerMovement;
    private CamSmhoot _cameraFollow;
    public AudioSource soundInventory;
    void Start()
    {
       
        _canvasGroup.alpha = 0;
        _playerInventory = PlayerInventory.Instance;
        _playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovment>();
        _cameraFollow = FindObjectOfType<CamSmhoot>();
        _toggleInventoryIA.action.started += ToggleInventory;
        _playerInventory.InventoryChanged += OnInventoryChanged;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void ShowInventory()
    {
        _playerMovement.EnableInput(false);
        _cameraFollow.EnableInput(false);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        CheckFirstItem();
        _canvasGroup.alpha = 1;
        _isOpen = true;
        Time.timeScale = 0.25f;
        soundInventory.Play();
    }

    private void HideInventory()
    {
        _playerMovement.EnableInput(true);
        _cameraFollow.EnableInput(true);
        Cursor.lockState = CursorLockMode.Locked;
        _canvasGroup.alpha = 0;
        _isOpen = false;
        Time.timeScale = 1;
        soundInventory.Play();
    }
    private void ToggleInventory(InputAction.CallbackContext ctx)
    {
        if (_isOpen)
            HideInventory();
        else
            ShowInventory();
    }
    private void OnInventoryChanged()
    {
        foreach (var item in _spawnedItems)
        {
            Destroy(item);
            
        }

        foreach (var stack in _playerInventory.Inventory)
        {
            var itemGO = Instantiate(_listItemPrefab, _listContainer);

           // itemGO.GetComponent<UIListItem>().Setup(stack);
            var listItem = itemGO.GetComponent<UIListItem>();
            listItem.Setup(stack);
            listItem.ItemClicked += UpdateDetails;
            //OnItemClicked(stack.ItemData);
           _spawnedItems.Add(itemGO);
        }
        CheckFirstItem();
    }
    
    private void CheckFirstItem()
    {
        if (_spawnedItems.Count == 0)
            _detailContent.gameObject.SetActive(false);
        else
        {
            _detailContent.gameObject.SetActive(true);
            UpdateDetails(_playerInventory.Inventory[0].ItemData);
        }
    }

    private void UpdateDetails(ItemData data)
    {
        _detailImage.sprite = data.ItemIcon;
        _detailNameText.text = data.ItemName;
        _detailDescriptionText.text = data.ItemDescription;
    }
   

}
