using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimFloorUpDown : MonoBehaviour
{
    public Animator _floor004;
    public ActiveGen activeGen;
    public PlayerMovment player;
    public AudioSource floorDownSound;
    void Start()
    {
        _floor004 = GetComponent<Animator>();
        

    }
   

    // Update is called once per frame
    void Update()
    {
      //  Interact();
    }
    public void Interact()
    {
        _floor004.SetTrigger("Toggle");

    }
    private void OnTriggerStay(Collider other)
    {
       
        if (other.gameObject == other.CompareTag("Player"))
        {
            
            if (activeGen.active==true)
            {
                StartCoroutine(TimeBool());
                floorDownSound.PlayDelayed(5f);
               

            }      
            

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == other.CompareTag("Player"))
        {

            player._canMove = true;
           

        }
    }
    private IEnumerator TimeBool()
    {

        //Attack Routine

        yield return new WaitForSeconds(5f);

        _floor004.SetTrigger("Toggle");
        _floor004.SetBool("Elevator", true);
        


    }




}
