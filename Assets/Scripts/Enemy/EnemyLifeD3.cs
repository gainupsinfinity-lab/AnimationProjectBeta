using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]

public class EnemyLifeD3 : MonoBehaviour
{
    public static EnemyLifeD3 Instance { get; private set; }

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
    }

    [Header("Max Values")]
    [SerializeField] private float maxHealthEnemy = 100;
    [SerializeField] private float newHealtEnemy;
    [SerializeField] public ParticleSystem _particleDamage;
    public AudioSource damageEnemyD3, finalDamageD3;
    public bool setDamageD3 = true;
    public void EnableSetDamageD3(bool value)
    {
        setDamageD3 = value;
    }

    public float CurrentHealthEnemy; //{ get; private set; }
    public float MaxHealtEnemy => maxHealthEnemy;
    public float HealthPercent => CurrentHealthEnemy / maxHealthEnemy;
    private Animator _anim;
    public event Action<float> EnemyTookDamage;
    void Start()
    {
        CurrentHealthEnemy = maxHealthEnemy;
        _anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public float RemoveHealth(float amount)
    {
        CurrentHealthEnemy -= amount;

        if (CurrentHealthEnemy < 0)
            CurrentHealthEnemy = 0;

        return CurrentHealthEnemy;
    }
    public float TakeDamageEnemyD3(float amount)
    {
        if (setDamageD3)
        {
            _anim.SetTrigger("EnemyTake");
            damageEnemyD3.PlayDelayed(0.5f);

            _particleDamage.Play();
            newHealtEnemy = RemoveHealth(amount);
            EnemyTookDamage?.Invoke(newHealtEnemy);
            FinaleSoundD3();
        }
        return newHealtEnemy;

    }
    private void FinaleSoundD3()
    {
        if (CurrentHealthEnemy <= 0)
        {
            damageEnemyD3.Stop();
            finalDamageD3.PlayDelayed(1f);
            CurrentHealthEnemy = 0;
        }
    }
}
