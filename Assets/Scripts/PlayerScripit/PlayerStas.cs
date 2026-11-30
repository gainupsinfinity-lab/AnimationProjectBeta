using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStas : MonoBehaviour
{

    #region vars

    [Header("Max Values")]
    [SerializeField] private float _maxHealth = 100;
    [SerializeField] private float _maxStamina = 100;
    [SerializeField] private float _maxMana = 100;

    [Header("Regen Settings")]
    [SerializeField] private float _healthRegenAmount;
    [SerializeField] private float _staminaRegenAmount;
    [SerializeField] private float _manaRegenAmount;
    [SerializeField] private float _regenDelay;

    public float CurrentHealth; //{ get; private set; }
    public float CurrentStamina { get; private set; }
    public float CurrentMana;//{ get; private set; }

    //public float _healthRegenTimer;
    //private float _staminaRegenTimer;
    //private float _manaRegenTimer;

    //properties
    public float MaxHealth => _maxHealth;
    public float MaxStamina => _maxStamina;

    public float MaxMana => _maxMana;

    public float HealthPercent => CurrentHealth / _maxHealth;
    public float StaminaPercent => CurrentStamina / _maxStamina;
    public float ManaPercent => CurrentMana / _maxMana;
    public bool staminaEnd = false; 
    public CanvasGroup finishStamina;
    private SaveManager _saveManager;

    #endregion

    #region behaviours

    // Start is called before the first frame update
    void Start()
    {
        _saveManager = SaveManager.Instance;

        _saveManager.SaveEvent += OnSave;
        _saveManager.LoadEvent += OnLoad;

        CurrentHealth = _maxHealth;
        CurrentStamina = _maxStamina;
        CurrentMana = _maxMana;
    }

    private void Update()
    {
        AttentionStamina();
       
        // _healthRegenTimer += Time.deltaTime;
        //_staminaRegenTimer += Time.deltaTime;
        //_manaRegenTimer += Time.deltaTime;

        //  if (_healthRegenTimer >= _regenDelay)
        //     GainHealth(_healthRegenAmount * Time.deltaTime);

        //  if (_staminaRegenTimer >= _regenDelay)
        //  GainStamina(_staminaRegenAmount * Time.deltaTime);

        //if (_manaRegenTimer >= _regenDelay)
        //   GainMana(_manaRegenAmount * Time.deltaTime);
    }

    #endregion

    #region modify methods

    public float RemoveHealth(float amount)
    {
        CurrentHealth -= amount;

        if (CurrentHealth < 0)
            CurrentHealth = 0;

        //_healthRegenTimer = 0;

        return CurrentHealth;
    }

    public float GainHealth(float amount)
    {
        CurrentHealth += amount;

        if (CurrentHealth > _maxHealth)
            CurrentHealth = _maxHealth;

        return CurrentHealth;
    }

    public float RemoveStamina(float amount)
    {
        CurrentStamina -= amount;

        if (CurrentStamina < 0)
            CurrentStamina = 0;

        //_staminaRegenTimer = 0;

        return CurrentStamina;
    }

    public float GainStamina(float amount)
    {
        CurrentStamina += amount;

        if (CurrentStamina > _maxStamina)
            CurrentStamina = _maxStamina;

        return CurrentStamina;
    }

    public float RemoveMana(float amount)
    {
        CurrentMana -= amount;

        if (CurrentMana < 0)
            CurrentMana = 0;

        // _manaRegenTimer = 0;

        return CurrentMana;
    }

    public float GainMana(float amount)
    {
        CurrentMana += amount;

        if (CurrentMana > _maxMana)
            CurrentMana = _maxMana;

        return CurrentMana;
    }


    #endregion
    private void AttentionStamina()
    {
        if (CurrentStamina < 2)
        {
            staminaEnd = true;
            finishStamina.alpha = 1;
            
        }
        if(StaminaPercent <= 0)
        {
            // finishStamina.alpha = 0;
            StartCoroutine(TimeAttention());
        }
        
    }
    private IEnumerator TimeAttention()
    {
        finishStamina.alpha = 0;
        yield return new WaitForSeconds(2);
        finishStamina.alpha = 0;
    }
    #region save callbacks

    public void OnSave()
    {
        //PlayerPrefs.SetFloat("PlayerHealth", CurrentHealth);
        //PlayerPrefs.SetFloat("PlayerMana", CurrentMana);

        _saveManager.Data.CurrentHealth = CurrentHealth;
        _saveManager.Data.CurrentStamina = CurrentStamina;
        _saveManager.Data.CurrentMana = CurrentMana;
    }

    public void OnLoad()
    {
        print("On Load");

        /*
        if(PlayerPrefs.HasKey("PlayerHealth")) 
            CurrentHealth = PlayerPrefs.GetFloat("PlayerHealth");
        
        if(PlayerPrefs.HasKey("PlayerMana"))
            CurrentMana = PlayerPrefs.GetFloat("PlayerMana");
            */

        CurrentHealth = _saveManager.Data.CurrentHealth;
        CurrentMana = _saveManager.Data.CurrentMana;
        CurrentStamina = _saveManager.Data.CurrentStamina;
    }

    #endregion
    
}
