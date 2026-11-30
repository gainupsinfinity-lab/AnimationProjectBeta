using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class TrigSword : MonoBehaviour
{
    public GameObject sword;
   //rivate Enemy enemy;
    public bool trig = false;

    void Start()
    {
       
        //emy = GetComponent<Enemy>();
        sword = GameObject.FindWithTag("TargetSword");
        

    }
    public void EnableTrigger(bool value)
    {
        trig = value;
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("TargetSword"))
        {
            trig = true;

        }

    }
   



}
