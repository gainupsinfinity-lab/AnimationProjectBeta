using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCollider : MonoBehaviour
{
   
    
    [SerializeField] private float offset;
    [SerializeField] private float positionEnemyHight;
    [SerializeField] private float positionPlayerHight;
    public Transform playerTransform;
    public Transform enemyTransform;
    public Vector3 enemy;
    public Vector3 _player;
    public CapsuleCollider _colliderEnemy;
    public CapsuleCollider _colliderTwo;
    public DestroyWall _wall;
    [SerializeField] private float gapDistance;
    [SerializeField] private float setDistance;
    void Start()
    {
        //enemyTranfom=GameObject.FindWithTag("Enemy").transform;
        enemyTransform = GetComponent<Transform>();
        //playerTransform = GameObject.FindWithTag("Player").transform;
        _colliderEnemy = GetComponent<CapsuleCollider>();
        //_colliderOne = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        gapDistance = Vector3.Distance(enemyTransform.position, playerTransform.position);
        enemy = new Vector3(enemyTransform.position.x, enemyTransform.position.y, enemyTransform.position.z);
        _player= new Vector3(playerTransform.position.x, playerTransform.position.y, playerTransform.position.z);



        positionEnemyHight = enemyTransform.position.y;//+ offset;
        positionPlayerHight = playerTransform.position.y;
        // position_tranform = playerTransform.position.y;
        Cechk1();
        Cechk2();




   


      


       


    }
    private void Cechk2()
    {
        if (gapDistance < setDistance)
        {

            if (positionPlayerHight > positionEnemyHight + offset)
            {
                _colliderEnemy.isTrigger = true;
                //_colliderTwo.isTrigger = true;
                //  _colliderOne.isTrigger = true;


            }
            if (positionPlayerHight < positionEnemyHight + offset)
            {

                _colliderEnemy.isTrigger = false;
                //  _colliderOne.isTrigger = true;


            }

        }


        else
            return;
    }
    private void Cechk1()
    {
        if ((_wall.wallDestroy == true) || (_wall.destroyWall012 == true))
        {
            _colliderTwo.isTrigger = true;
        }
    }

}
