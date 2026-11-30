using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using UnityEngine.UI;
public class PlayerManager : MonoBehaviour
{
    #region singleton

    public static PlayerManager Instance { get; private set; }

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
    }

    #endregion
    [Header("Input Attack")]
    [SerializeField] public InputActionReference _AttackOne;

    [Header("Distance Enemies")]
    [SerializeField] private float distanceEnemy;
    [SerializeField] private float distanceEnemy2;
    [SerializeField] private float distanceEnemyVholnus;
    [SerializeField] private float distanceEnemyD1;
    [SerializeField] private float distanceEnemyD3;
    [SerializeField] private float distanceEnemyScale;
    [Header("Behaviour Attack")]
    [SerializeField] private float _attackDelay;
    [SerializeField] public float attackRangeEnemy;
    [Header("Life/Damage")]
    [SerializeField] private float newHealt;
    [SerializeField] private float _DamageAmount;
    [SerializeField] private float life;
    [Header("Boolean")]
    public bool death = false;
    public bool canAttackEnemy = false;
    public bool applyDamage = true;
    [Space]
    [SerializeField] private ParticleSystem _particleDamage;
    private PlayerStas _playerStats;
    private PlayerInventory _playerInventory;
    private Animator _anim;
    public PlayerMovment _playerMovment;
    // private Transform enemyTranform;
    [Header("Enemy")]
    public Transform _enemyTranform;
    public Transform _Enemy2Transform;
    public Transform EnemyVholnusTransform;
    public Transform EnemyD1Transform;
    public Transform EnemyD3Transform;
    public Transform EnemyScaleTransform;
    public Enemy _enemy;
    public EnemyLife enemyLife;
    public Enemy2 _enemy2;
    public EnemyLife2 enemyLife2;
    public EnemyVholnus enemyVholnus;
    public EnemyLifeVholnus enemyLifeVholnus;
    public EnemyDoor1 enemyD1;
    public EnemyLifeDoor1 enemyLifeD1;
    public EnemyDoor3 enemyD3;
    public EnemyLifeD3 enemyLifeD3;
    public EnemyScale enemyScale;
    public EnemyLifeScale enemyLifeScale;
    public Collider _collider;
    public TrigSphereEnemy trigSphereEnemy;
    [Header("Canvas")]
    public CanvasGroup _gameOver, _currentLifeCanvas;
    [Header("GameManager/SceneMenu")]
    public GameManager gameManager;
    public UIMainMenu mainMenu;
    [Header("Audio")]
    public AudioSource sword, takeDamageSound, finaleAttack, soundGamplay, attentionLife, soundGameOver;






    public void EnableDeath(bool value)
    {
        death = value;
    }
    public void AttackEnemy(bool value)
    {
        canAttackEnemy = value;
    }
    public void ApplyDamage(bool value)
    {
        applyDamage = value;
    }



    public event Action<float> PlayerTookDamage;
    void Start()
    {
        _playerStats = GetComponent<PlayerStas>();
        _playerInventory = GetComponent<PlayerInventory>();
        _anim = GetComponent<Animator>();
        _playerMovment = GetComponent<PlayerMovment>();
        _collider = GetComponent<Collider>();
        // enemyTranform = GameObject.FindWithTag("Enemy").transform; // non va bene causa errori



    }

    // Update is called once per frame
    void Update()
    {

        AttackPlayer();
        AttackPlayerEnUpdate();
        AttackPlayerEnemyVholnus();
        AttackPlayerEnemyD1();
        AttackPlayerEnemyD3();
        AttackPlayerEnemyScale();
        Death();
        LifeTen();
        
    }
    /**/
    public float TakeDamage(float amount)
    {
        takeDamageSound.PlayDelayed(0.5f);
        _anim.SetTrigger("TakeHit");

        _particleDamage.Play();

        newHealt = _playerStats.RemoveHealth(amount);
        PlayerTookDamage?.Invoke(newHealt);
        if (newHealt <= 1.1)
        {
            takeDamageSound.Stop();
            soundGamplay.Stop();
            finaleAttack.PlayDelayed(0.5f);
            soundGameOver.Play();
            // _collider.enabled = false;
            _collider.isTrigger = false;
        }
        return newHealt;

    }

    public void Death()
    {
        life = _playerStats.CurrentHealth;
        

        if (life < 1)
        {

            death = true;
            _anim.SetBool("Death", true);
            _particleDamage.Stop();
            _playerMovment.EnableInput(false);
            _playerMovment.EnableRotation(false);
            _playerMovment.EnableMovement(false);
            _collider.isTrigger = false;
            gameManager.timerisrunning = true;
            StartCoroutine(TimeGameOver());
            StartCoroutine(TimeMenuScene());




        }
    }

    private void LifeTen()
    {
        if (life > 1  && life <= 20 )
        {
            attentionLife.Play();
            _currentLifeCanvas.alpha = 0;
            StartCoroutine(TimeLife());
           
            
        }
        else
            _currentLifeCanvas.alpha = 0;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
        Gizmos.DrawWireSphere(Vector3.zero, attackRangeEnemy);
    }



    private void AttackPlayer()
    {
        distanceEnemy = Vector3.Distance(transform.position, _enemyTranform.position);
        if (distanceEnemy < attackRangeEnemy)
        {


            if (_AttackOne.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;
                _playerMovment.transform.position = _enemy._agent.nextPosition;
                _enemy._agent.speed = 0;
                _anim.SetTrigger("Att");
                sword.Play();

                //    StartCoroutine(TimeAttack());              
            }
            else
                return;
        }
    }
    private void AttackPlayerEnUpdate()
    {
        distanceEnemy2 = Vector3.Distance(transform.position, _Enemy2Transform.position);
        if (distanceEnemy2 < attackRangeEnemy)
        {
            if (_AttackOne.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;

                _playerMovment.transform.position = _enemy2._agent.nextPosition;
                _enemy2._agent.speed = 0;
                _anim.SetTrigger("Att");
                //    StartCoroutine(TimeAttack());
            }
            else
                return;
        }
    }
    private void AttackPlayerEnemyVholnus()
    {
        distanceEnemyVholnus = Vector3.Distance(transform.position, EnemyVholnusTransform.position);
        if (distanceEnemyVholnus < attackRangeEnemy)
        {
            if (_AttackOne.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;

                _playerMovment.transform.position = enemyVholnus._agent.nextPosition;
                enemyVholnus._agent.speed = 0;
                _anim.SetTrigger("Att");
                //    StartCoroutine(TimeAttack());
            }
            else
                return;
        }
    }
    private void AttackPlayerEnemyD1()
    {
        distanceEnemyD1 = Vector3.Distance(transform.position, EnemyD1Transform.position);
        if (distanceEnemyD1 < attackRangeEnemy)
        {
            if (_AttackOne.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;

                _playerMovment.transform.position = enemyD1._agent.nextPosition;
                enemyD1._agent.speed = 0;
                _anim.SetTrigger("Att");
                sword.PlayDelayed(0.3f);
                //    StartCoroutine(TimeAttack());
            }
            else
                return;
        }
    }
    private void AttackPlayerEnemyD3()
    {
        distanceEnemyD3 = Vector3.Distance(transform.position, EnemyD3Transform.position);
        if (distanceEnemyD3 < attackRangeEnemy)
        {
            if (_AttackOne.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;
                _anim.SetTrigger("Att");
                _playerMovment.transform.position = enemyD3._agent.nextPosition;
                enemyD3._agent.speed = 0;
                //_anim.SetTrigger("Att");
                //    StartCoroutine(TimeAttack());
            }
            if (_playerMovment._runIA.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;
                _playerMovment.transform.position = enemyD3._agent.nextPosition;
                enemyD3._agent.speed = 0;
            }

        }
    }
    private void AttackPlayerEnemyScale()
    {
        distanceEnemyScale = Vector3.Distance(transform.position, EnemyScaleTransform.position);
        if (distanceEnemyScale < attackRangeEnemy)
        {
            if (_AttackOne.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;
                _anim.SetTrigger("Att");
                _playerMovment.transform.position = enemyScale._agent.nextPosition;
                enemyScale._agent.speed = 0;
                //_anim.SetTrigger("Att");
                //    StartCoroutine(TimeAttack());
            }
            if (_playerMovment._runIA.action.ReadValue<float>() > 0)
            {
                canAttackEnemy = true;
                _playerMovment.transform.position = enemyScale._agent.nextPosition;
                enemyScale._agent.speed = 0;
            }

        }
    }





    public IEnumerator TimeAttack()
    {


        yield return new WaitForSeconds(_attackDelay);
        canAttackEnemy = true;
        //enemy._damage = false;
    }
    public IEnumerator TimeGameOver()
    {


        yield return new WaitForSeconds(2);
        _gameOver.alpha = 1;

    }
    public IEnumerator TimeMenuScene()
    {


        yield return new WaitForSeconds(2.5f);
        
        mainMenu.GameOv();

    }
    public IEnumerator TimeLife()
    {
        yield return new WaitForSeconds(1.5f);
        _currentLifeCanvas.alpha = 1;
    }
   

    public void EnemyApplyDamage()
    {


        EnemyDamage1();
        EnemyDamage2();
        EnemyDamageV();
        EnemyDamageD3();
        EnemyDamageD1();
        EnemyDamageScale();





    }
    private void EnemyDamage1()
    {

        if (canAttackEnemy == false)
        {
            if (enemyLife.setDamageE1)
            {
                enemyLife.TakeDamageEnemy(_DamageAmount);
            }
            else if (!enemyLife.setDamageE1)
            {
                return;
            }

        }
    }
    private void EnemyDamage2()
    {

        if (canAttackEnemy == false)
        {
            if (enemyLife2.setDamage2)
            {
                enemyLife2.TakeDamageEnemyD2(_DamageAmount);
            }
            else if (!enemyLife2.setDamage2)
            {
                return;
            }

        }
    }
    private void EnemyDamageV()
    {

        if (canAttackEnemy == false)
        {
            if (enemyLifeVholnus.setDamageV)
            {
                enemyLifeVholnus.TakeDamageEnemyV(_DamageAmount);
            }
            else if (!enemyLifeVholnus.setDamageV)
            {
                return;
            }

        }
    }
    private void EnemyDamageD3()
    {

        if (canAttackEnemy == false)
        {
            if (enemyLifeD3.setDamageD3)
            {
                enemyLifeD3.TakeDamageEnemyD3(_DamageAmount);
            }
            else if (!enemyLifeD3.setDamageD3)
            {
                return;
            }

        }
    }
    private void EnemyDamageD1()
    {

        if (canAttackEnemy == false)
        {
            if (enemyLifeD1.setDamageD1)
            {
                enemyLifeD1.TakeDamageEnemyD1(_DamageAmount);
            }
            else if (!enemyLifeD1.setDamageD1)
            {
                return;
            }

        }
    }
    private void EnemyDamageScale()
    {

        if (canAttackEnemy == false)
        {
            if (enemyLifeScale.setDamageEscale)
            {
                enemyLifeScale.TakeDamageEnemyScale(_DamageAmount);
            }
            else if (!enemyLifeScale.setDamageEscale)
            {
                return;
            }

        }
    }
   
}
