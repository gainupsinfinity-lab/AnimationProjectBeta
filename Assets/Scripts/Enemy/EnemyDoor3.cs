using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class EnemyDoor3 : MonoBehaviour
{

    [Header("Attack")]
    [SerializeField] private float _DamageAmount;
    [SerializeField] private float _attackDelay; // no continuos
    [SerializeField] private float _attackRange; //distance Attack
    [Header("Movement")]
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _runSpeed;
    [SerializeField] private float distance;
    [SerializeField] private float setDistance;
    [SerializeField] private float lifeEnemyD3;
    [SerializeField] private float speedRot;
    [Header("LIFE")]
    public EnemyLifeD3 enemyLifeD3;
    //SerializeField] private float offset;
    [Header("Navigation")]
    [SerializeField] private List<Transform> _patrolPoints;
    [Space]
    private int _pointIndex = 0;
    [Header("Component")]
    private Animator _anim;
    public NavMeshAgent _agent;
    [Header("Player")]
    private PlayerManager _playerManager;
    public PlayerMovment playerMovment;
    public PlayerStas playerStas;
    private Transform _playerTransform;
    [Header("Trig Confirm Attack")]
    public TrigSword _sword;
    public TrigAttackRun _attackRun;
    public DestroyWall _wall;
    [Header("Boolean")]
    public bool _isFollowingPlayer;
    public bool _canAttack = true;
    public bool _damage = false;
    public bool deathEnemy = false;
    public AudioSource swordSoundd3;

    void Start()
    {

        _anim = GetComponent<Animator>();
        _agent = GetComponent<NavMeshAgent>();
        _playerTransform = GameObject.FindWithTag("Player").transform;
        _playerManager = PlayerManager.Instance;
        _agent.destination = _patrolPoints[_pointIndex].position;
        enemyLifeD3 = GetComponent<EnemyLifeD3>();

    }

    public void EnableDeath(bool value)
    {
        deathEnemy = value;
    }
    void Update()
    {
        distance = Vector3.Distance(transform.position, _playerTransform.position);
        if (!_isFollowingPlayer || distance > setDistance || _wall.wallDestroy==false)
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
            _isFollowingPlayer = true;
            _agent.speed = _runSpeed;
            var animSpeed = _anim.GetFloat("Speed");
            _anim.SetFloat("Speed", Mathf.Lerp(animSpeed, 2, 0.5f));
            _agent.destination = _playerTransform.position;
            _agent.stoppingDistance = 0;
            if (distance <= _attackRange)
            {
                
                _agent.destination = _playerTransform.position;
                _agent.speed = 0;
                
                Vector3 Dir = _playerTransform.position - transform.position;
                Dir.y = 0;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Dir), (Time.deltaTime * speedRot));

                _anim.SetFloat("Speed", Mathf.Lerp(animSpeed, 0, 0.5f));

                if (_canAttack)
                {
                    _canAttack = false;
                    _anim.SetTrigger("Attack");
                    swordSoundd3.Play();
                    StartCoroutine(AttackPlayer());
                    if (_sword.trig == true)
                    {
                        if (_canAttack == false) // qui era false
                        {
                            StartCoroutine(AttackPlayer());

                            if (_playerManager._AttackOne.action.ReadValue<float>() > 0)         ///canAttackEnemy==true
                            {
                                _playerManager.canAttackEnemy = true;
                                Debug.Log("DAMAGE ANIM?");
                                _agent.speed = 0;

                                _anim.SetTrigger("EnemyTake");
                                enemyLifeD3.TakeDamageEnemyD3(10);

                            }
                        }

                    }
                    if (_attackRun.body== true)
                    {
                        if (_canAttack == false) // qui era false
                        {
                            StartCoroutine(AttackPlayer());

                            if (playerMovment._runIA.action.ReadValue<float>() > 0 && playerStas.CurrentStamina > 0)         ///canAttackEnemy==true
                            {
                                _playerManager.canAttackEnemy = true;
                                
                                _agent.speed = 0;

                                _anim.SetTrigger("EnemyTake");
                                enemyLifeD3.TakeDamageEnemyD3(10);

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
        DeathEnemyd3();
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
        {
            if (_wall.wallDestroy == true)
            {
                _agent.destination = _playerTransform.position;
                _isFollowingPlayer = true;
            }
            else
                _isFollowingPlayer = false;
            _agent.destination = _patrolPoints[_pointIndex].position;
        }
     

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
    private void DeathEnemyd3()
    {
        lifeEnemyD3 = enemyLifeD3.CurrentHealthEnemy;

        if (lifeEnemyD3 < 1)
        {
            deathEnemy = true;
            enemyLifeD3.setDamageD3 = false;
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
