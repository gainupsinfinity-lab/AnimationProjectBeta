using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity;
[RequireComponent(typeof(Animator))]
public class DoorInteractable : Interactable
{
    public bool _isOpen;
    private Animator _anim;
    public AudioSource openDoor;

    
    void Start()
    {
        _anim = GetComponent<Animator>();
   
       
		
	}

    // Update is called once per frame
    void Update()
    {

        


    }
    public override void Interact()
	{
       
        _anim.SetTrigger("Toggle");


    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == other.CompareTag("Player"))
        {
            _isOpen = true;
            _anim.SetBool("IsOpen", true);
            openDoor.Play();
            
            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == other.CompareTag("Player"))
        {
            _isOpen = false;
            _anim.SetBool("IsOpen", false);
        }
    }





}
