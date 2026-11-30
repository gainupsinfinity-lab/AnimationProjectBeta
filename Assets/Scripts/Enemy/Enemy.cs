using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]

public class Enemy : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float _DamageAmount;
    [SerializeField] private float _attackDelay; // no continuos
    [SerializeField] private float _attackRange; //distance Attack
    [Header("Movement")]
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _runSpeed;
    [SerializeField] private float distance;
    [SerializeField] private float lifeEnemy;
    [SerializeField] private float speedRot;

    //SerializeField] private float offset;
    [Header("Navigation")]
    [SerializeField] private List<Transform> _patrolPoints;
    private int _pointIndex = 0;
    [Header("Component")]
    private Animator _anim;
    public NavMeshAgent _agent;
    [Header("Attack")]
    public TrigAttackRun _attackRun;
    public TrigSword _sword;
    [Header("Player")]
    private Transform _playerTransform;
    public PlayerMovment playerMovment;
    private PlayerManager _playerManager;
    public PlayerStas playerStas;
    [Header("Life")]
    public EnemyLife enemyLife;
    [Header("Boolean")]
    public bool _isFollowingPlayer;
    public bool _canAttack = true;
    public bool _damage = false;
    public bool deathEnemy = false;
    public AudioSource swordSound;

    void Start()
    {
        _anim= GetComponent<Animator>();
        _agent = GetComponent<NavMeshAgent>();
        _playerTransform = GameObject.FindWithTag("Player").transform;
        _playerManager = PlayerManager.Instance;
        _agent.destination = _patrolPoints[_pointIndex].position;
        enemyLife = GetComponent<EnemyLife>();
       

    }
    public void EnableDeath(bool value)
    {
        deathEnemy = value;
    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (!_isFollowingPlayer)
        {
            _agent.speed = _walkSpeed;

            var animSpeed = _anim.GetFloat("Speed");
            _anim.SetFloat("Speed", Mathf.Lerp(animSpeed, 1, 0.5f));

            if (_agent.remainingDistance <= _agent.stoppingDistance)
            {
                _pointIndex++;
                if (_pointIndex >= _patrolPoints.Count)
                    _pointIndex = 0;
                _agent.destination = _patrolPoints[_pointIndex].position;

            }
        }
        else
        {
            _agent.speed = _runSpeed;
            var animSpeed = _anim.GetFloat("Speed");
            _anim.SetFloat("Speed", Mathf.Lerp(animSpeed, 2, 0.5f));
            _agent.destination = _playerTransform.position;
            distance = Vector3.Distance(transform.position, _playerTransform.position);

            if (distance <= _attackRange)
            {
                _agent.speed = 0;
                _agent.destination = _playerTransform.position;
                Vector3 Dir = _playerTransform.position - transform.position;
                Dir.y = 0;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Dir), (Time.deltaTime * speedRot));

                _anim.SetFloat("Speed", Mathf.Lerp(animSpeed, 0, 0.5f));

                if (_canAttack)
				{
                    _canAttack = false;
                    _anim.SetTrigger("Attack");
                    swordSound.Play();
                    StartCoroutine(AttackPlayer());
                    if (_sword.trig == true)
                    {
                        if (_canAttack == false) // qui era false
                        {
                            StartCoroutine(AttackPlayer());

                            if (_playerManager._AttackOne.action.ReadValue<float>() > 0)         ///canAttackEnemy==true
                            {
                                _playerManager.canAttackEnemy =true;
                                Debug.Log("DAMAGE ANIM?");
                                _agent.speed = 0;

                                _anim.SetTrigger("EnemyTake");
                                enemyLife.TakeDamageEnemy(20);

                            }
                            
                        }
                        

                    }
                    if (_attackRun.body == true)
                    {
                        if (_canAttack == false) // qui era false
                        {
                            StartCoroutine(AttackPlayer());

                            if (playerMovment._runIA.action.ReadValue<float>() > 0 && playerStas.CurrentStamina > 0)         ///canAttackEnemy==true
                            {
                                _playerManager.canAttackEnemy = true;
                                
                                _agent.speed = 0;

                                _anim.SetTrigger("EnemyTake");
                                enemyLife.TakeDamageEnemy(10);

                            }
                        }

                    }

                }
                if (_playerManager.death == true)
                {
                    _agent.destination = _patrolPoints[0].position;
                    _isFollowingPlayer = false;
                    _canAttack = false;
                    _attackRange = 0;
                    _agent.stoppingDistance = 50;

                }

            }
        }
        DeathEnemy();
        DeathPlayer();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            return;
        _isFollowingPlayer = true;
    }
    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
            return;
        _isFollowingPlayer = false;
        _agent.destination = _patrolPoints[_pointIndex].position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
        Gizmos.DrawWireSphere(Vector3.zero, _attackRange);
    }

    private IEnumerator AttackPlayer()
    {
       
        //Attack Routine
        
        yield return new WaitForSeconds(_attackDelay);

        _canAttack = true;
    }
   public void ApplyDamage()
	{
        if (_canAttack == false)
        {
            _damage = true;
            _playerManager.TakeDamage(_DamageAmount);
        }
       
        
        else
            return;
            
    }
    private void DeathEnemy()
    {
        lifeEnemy = enemyLife.CurrentHealthEnemy;

        if (lifeEnemy < 1)
        {
            deathEnemy = true;
            enemyLife.setDamageE1 = false;
            _anim.SetBool("DeathEnemy", true);
            _agent.speed = 0;
            _agent.SetDestination(Vector3.zero);
            _canAttack = false;
            _isFollowingPlayer = false;
           // _playerManager.canAttackEnemy = false;
            StartCoroutine(TimeDelete());



        }
    }
    private IEnumerator TimeDelete()
    {

        //Attack Routine

        yield return new WaitForSeconds(5);

        gameObject.SetActive(false);
    }



    private void DeathPlayer()
    {
        if (_playerManager.death == true)
        {
            _agent.SetDestination(Vector3.zero);
            _agent.stoppingDistance = 50;
            _anim.SetFloat("Speed", 0);
            _isFollowingPlayer = false;
            _agent.speed = _walkSpeed;
            _canAttack = false;
            _attackRange = 0;
            _agent.speed = 0;


        }
    }




}
