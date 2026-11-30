using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPlayerStat : MonoBehaviour
{
    [SerializeField] private PlayerStas _playerStats;
    [Space]
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private Slider _staminaSlider;
    [SerializeField] private Slider _manaSlider;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _healthSlider.value = _playerStats.HealthPercent;
        _staminaSlider.value = _playerStats.StaminaPercent;
        _manaSlider.value = _playerStats.ManaPercent;

    }
}
