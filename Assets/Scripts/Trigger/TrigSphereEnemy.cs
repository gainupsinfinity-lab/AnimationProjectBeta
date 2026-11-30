using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigSphereEnemy : MonoBehaviour
{

    //public GameObject 
    public EnemyLife enemyLife;
    public Enemy _enemy;
    [SerializeField] private float amountDamage;
    public Collider _collider;

    // Start is called before the first frame update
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
            enemyLife.TakeDamageEnemy(amountDamage);
            if(_enemy.deathEnemy==true)
            {
                enemyLife.setDamageE1 = false;
               
                _collider.isTrigger = false;
            }
        }
    }
}
