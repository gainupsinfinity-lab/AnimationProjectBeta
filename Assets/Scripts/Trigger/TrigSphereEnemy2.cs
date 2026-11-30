using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigSphereEnemy2 : MonoBehaviour
{
    public EnemyLife2 enemyLife;
    public Enemy2 _enemy;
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
            enemyLife.TakeDamageEnemyD2(amountDamage);
            if (_enemy.deathEnemy == true)
            {
                enemyLife.setDamage2 = false;
                
                _collider.isTrigger = false;
            }
        }
    }
}
