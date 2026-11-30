using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class DoorElevatorInteractable : Interactable
{
    public bool _isOpen;
    private Animator _anim;
    public UIPlayerInteract count;
    public AudioSource soundOpen;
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
        if(count.amount==2)
        {
            if (other.gameObject == other.CompareTag("Player"))
            {
                soundOpen.Play();
                _isOpen = true;
                _anim.SetBool("isOpen", true);


            }
        }
        
    }
}
