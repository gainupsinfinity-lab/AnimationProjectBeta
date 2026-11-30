using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class UIListItems : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _amountText;

    public void Setups(string name, int amount)
    {
        _nameText.text = name;
        _amountText.text = $"({amount})";
    }
  
   
}
