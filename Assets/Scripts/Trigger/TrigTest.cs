using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigTest : MonoBehaviour
{
    public bool stay = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            stay = true;

            Debug.Log("ANIMSTART?");

        }
    }
}
