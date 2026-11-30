using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyLifeScale : MonoBehaviour
{
    public static EnemyLifeScale Instance { get; private set; }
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
    public AudioSource damageEnemyScale, finaleDamageScale;
    public bool setDamageEscale = true;

    public void EnableSetDamage(bool value)
    {
        setDamageEscale = value;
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
    public float TakeDamageEnemyScale(float amount)
    {


        if (setDamageEscale)
        {
            _anim.SetTrigger("EnemyTake");

            damageEnemyScale.PlayDelayed(0.5f);
            _particleDamage.Play();
            newHealtEnemy = RemoveHealth(amount);
            EnemyTookDamage?.Invoke(newHealtEnemy);
            FinaleSoundScale();
        }
        return newHealtEnemy;

    }
    private void FinaleSoundScale()
    {
        if (CurrentHealthEnemy <= 0)
        {
            damageEnemyScale.Stop();
            finaleDamageScale.PlayDelayed(1f);
            CurrentHealthEnemy = 0;
        }
    }
}
