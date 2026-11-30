using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigTrap : MonoBehaviour
{
    
   
    public bool animStart = false;
    public bool exitTrap = false;
    public bool enterTrap = false;
    public DoorInteractable door2;
    public OffLight _offLight;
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
            animStart = true;
            
           // Debug.Log("Trig Stay Animatori in trap?");

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            exitTrap = true;
            var closed = door2.GetComponent<SphereCollider>();
            var offLight = _offLight.GetComponent<Light>();
            offLight.enabled = false;
            closed.isTrigger = false;
            Debug.Log("EXIT ANIM  IN START?");

        }
    }
   /* private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            enterTrap = true;

           // Debug.Log("Enter ANIM START?");

        }
    } */


}
