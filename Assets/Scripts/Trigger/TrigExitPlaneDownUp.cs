using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigExitPlaneDownUp : MonoBehaviour
{
    
    public BoxCollider _collider;
    public AudioSource soundDwonFloor, gamplaySound;



    void Start()
    {
        _collider = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void OnTriggerExit(Collider other)
    {
        

        if (other.gameObject == other.CompareTag("Player"))
        {
            soundDwonFloor.Stop();
            gamplaySound.Play();
            _collider.isTrigger = false;
            _collider.enabled = false;
                    
            
           
           
        }
       
    }


}
