using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOneInteractable : MonoBehaviour
{
    public bool startAttackEnemy =false;
    public void StartAttack(bool value)
    {
        startAttackEnemy = value;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == other.CompareTag("Player"))
        {
            startAttackEnemy = true;
            
            StartCoroutine(StartAttackEnmeyD1());
            Debug.Log("ATTACK");

        }
    }
  

    private IEnumerator StartAttackEnmeyD1()
    {

      

        yield return new WaitForSeconds(5);

        startAttackEnemy = true;
    }
}
