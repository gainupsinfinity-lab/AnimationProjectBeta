using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriSphereEnemyVholnus : MonoBehaviour
{
    public EnemyLifeVholnus enemyLife;
    public EnemyVholnus _enemy;
    [SerializeField] private float amountDamage;
    public Collider _collider;
    void Start()
    {
        _collider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SphereCollider"))
        {
            enemyLife.TakeDamageEnemyV(amountDamage);
            if (_enemy.deathEnemy == true)
            {
                enemyLife.setDamageV = false;

                _collider.isTrigger = false;
            }
        }
    }
}
