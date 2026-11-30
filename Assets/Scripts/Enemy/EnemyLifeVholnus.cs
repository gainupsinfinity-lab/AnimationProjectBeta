using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyLifeVholnus : MonoBehaviour
{
    public static EnemyLifeVholnus Instance { get; private set; }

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
    public AudioSource damageEnemyV, finaleDamageV;
    public bool setDamageV = true;

    public void SetDamageV(bool value)
    {
        setDamageV = value;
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
    public float TakeDamageEnemyV(float amount)
    {
        if (setDamageV)
        {
            _anim.SetTrigger("EnemyTake");

            damageEnemyV.PlayDelayed(0.5f);
            _particleDamage.Play();
            newHealtEnemy = RemoveHealth(amount);
            EnemyTookDamage?.Invoke(newHealtEnemy);
            FinaleSoundV();
        }
        return newHealtEnemy;

    }
    private void FinaleSoundV()
    {
        if (CurrentHealthEnemy <= 0)
        {
            damageEnemyV.Stop();
            finaleDamageV.PlayDelayed(1f);
            CurrentHealthEnemy = 0;
        }
    }
}
