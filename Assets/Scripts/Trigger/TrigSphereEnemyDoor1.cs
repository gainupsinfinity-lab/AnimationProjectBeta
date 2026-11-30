using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigSphereEnemyDoor1 : MonoBehaviour
{
    public EnemyLifeDoor1 enemyLife;
    public EnemyDoor1 _enemy;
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
            enemyLife.TakeDamageEnemyD1(amountDamage);
            
            if (_enemy.deathEnemy == true)
            {
               
                enemyLife.setDamageD1 = false;

                _collider.isTrigger = false;
            }
        }
    }

}
