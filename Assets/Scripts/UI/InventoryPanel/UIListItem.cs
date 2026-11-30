using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class UIListItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler , IPointerClickHandler
{

    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _amountText;
    private ItemData _itemData;
    [SerializeField] private Color _defaultColor = Color.white;
    [SerializeField] private Color _hoverColor = Color.white;
    [SerializeField] private float _defaultFontSize = 24;
    [SerializeField] private float _hoverFontSize = 32;

    /* public void Setup(string name, int amount)
     {
         _nameText.text = name;
         _amountText.text = $"({amount})";
     }*/
    #region events

    public delegate void ItemClickEventHandler(ItemData data);

    public event ItemClickEventHandler ItemClicked;

    #endregion
    public void Setup(PlayerInventory.ItemStack stack)
	{
        _itemData = stack.ItemData;
        _nameText.text = _itemData.ItemName;
        _amountText.text = $"({stack.StackAmount})";


    }
    public void OnButtonClicked()
    {
        print($"click on item {_itemData.ItemName}");
        Debug.Log("Click");

        ItemClicked?.Invoke(_itemData);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        _nameText.color = _hoverColor;
        _amountText.color = _hoverColor;

        _nameText.fontSize = _hoverFontSize;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _nameText.color = _defaultColor;
        _amountText.color = _defaultColor;

        _nameText.fontSize = _defaultFontSize;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ItemClicked?.Invoke(_itemData);
        print("iTEM click");
    }
}
