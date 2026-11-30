using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]

public class EnemyLifeDoor1 : MonoBehaviour
{
    public static EnemyLifeDoor1 Instance { get; private set; }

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
    public AudioSource damageEnemyD1, finaleDamage;
    public bool setDamageD1 = true;
    public void EnableSetDamageD1(bool value)
    {
        setDamageD1 = value;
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
    public float TakeDamageEnemyD1(float amount)
    {
        if (setDamageD1)
        {
           
            _anim.SetTrigger("EnemyTake");
            damageEnemyD1.PlayDelayed(0.5f);
            _particleDamage.Play();
            newHealtEnemy = RemoveHealth(amount);
            EnemyTookDamage?.Invoke(newHealtEnemy);
            FinaleSound();
        }
        return newHealtEnemy;

    }
    private void FinaleSound()
    {
        if(CurrentHealthEnemy <= 0)
        {
            damageEnemyD1.Stop();
            finaleDamage.PlayDelayed(1f);
            CurrentHealthEnemy = 0;
        }
    }
}
