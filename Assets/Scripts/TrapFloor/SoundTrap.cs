using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundTrap : MonoBehaviour
{
    public  AudioSource audiotrap;

    public TrigTrap _trigtrap;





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
            if(_trigtrap.exitTrap==false)
            audiotrap.Play();

            // Debug.Log("Trig Stay Animatori in trap?");

        }
    }
}
