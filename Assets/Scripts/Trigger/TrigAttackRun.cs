using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigAttackRun : MonoBehaviour
{
    public GameObject pivotBody;
    //rivate Enemy enemy;
    public bool body = false;
    public void EnableBody(bool value)
    {
        body = value;
    }
    void Start()
    {
        pivotBody = GameObject.FindWithTag("Body");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Body"))
        {
            body = true;
            Debug.Log("ATTACK RUN");

        }

    }
}
