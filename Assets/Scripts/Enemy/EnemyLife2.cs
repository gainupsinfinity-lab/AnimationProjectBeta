using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyLife2 : MonoBehaviour
{
    public static EnemyLife2 Instance { get; private set; }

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
    [SerializeField] private ParticleSystem _particleDamage;
    public AudioSource damageEnemyD2, finaleDamageD2;
    public bool setDamage2 = true;

    public void EnableSetDamage2(bool value)
    {
        setDamage2 = value;
    }

    public float CurrentHealthEnemy; // { get; private set; }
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
    public float TakeDamageEnemyD2(float amount)
    {
        if (setDamage2)
        {
            _anim.SetTrigger("EnemyTake");

            damageEnemyD2.PlayDelayed(0.5f);
            _particleDamage.Play();
            newHealtEnemy = RemoveHealth(amount);
            EnemyTookDamage?.Invoke(newHealtEnemy);
            FinaleSoundD2();

        }
        return newHealtEnemy;


    }
    private void FinaleSoundD2()
    {
        if (CurrentHealthEnemy <= 0)
        {
            damageEnemyD2.Stop();
            finaleDamageD2.PlayDelayed(1f);
            CurrentHealthEnemy = 0;
        }
    }
}
