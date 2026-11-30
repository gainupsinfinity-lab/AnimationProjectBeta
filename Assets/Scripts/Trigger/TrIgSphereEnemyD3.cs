using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrIgSphereEnemyD3 : MonoBehaviour
{
    public EnemyLifeD3 enemyLife;
    public EnemyDoor3 _enemy;
    [SerializeField] private float amountDamage;
    public Collider _collider;
    public DestroyWall _wall;
    void Start()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SphereCollider"))
        {
            if (_wall.destroyWall012 == true  || _wall.wallDestroy == true)
            {
              
                _collider.isTrigger = true;
                 enemyLife.TakeDamageEnemyD3(amountDamage);
                 enemyLife._particleDamage.Play();



            }

           // enemyLife._particleDamage.Play();
            //enemyLife.TakeDamageEnemyD3(amountDamage);
            Debug.Log("OK ");
            if (_enemy.deathEnemy == true)
            {
                enemyLife.setDamageD3 = false;

                _collider.isTrigger = false;
            }
        }
    }
    private IEnumerator TimeDamage()
    {

        yield return new WaitForSeconds(5);

       // enemyLife.TakeDamageEnemyD3(amountDamage);
       // enemyLife._particleDamage.Play();
        _collider.isTrigger = true;
        Debug.Log("ECCO");
    }
}
