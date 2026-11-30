using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigSphereEScale : MonoBehaviour
{
    public EnemyLifeScale enemyLifeScale;
    public EnemyScale _enemyScale;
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
            enemyLifeScale.TakeDamageEnemyScale(amountDamage);
            if (_enemyScale.deathEnemy == true)
            {
                enemyLifeScale.setDamageEscale = false;

                _collider.isTrigger = false;
            }
        }
    }
}
