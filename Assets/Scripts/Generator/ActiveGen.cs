using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Animator))]
public class ActiveGen : MonoBehaviour
{
    public Animator _anim;
    public PlayerMovment player;
    public AudioSource soundActive,soundGamePlay;
   

    public bool elevator = false;
    public bool active = false;
    void Start()
    {
        _anim = GetComponent<Animator>();
    }
    public void EnableElevator(bool value)
    {

        elevator = value;
    }
    public void EnableActive(bool value)
    {

        active = value;
    }

    // Update is called once per frame
    void Update()
    {
        ActiveDown();
    }
    
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            Debug.Log("iNSIDE?");
            elevator = true;
           



        }
        else
            return;
    }

    private void ActiveDown()
    {
        if (player._activeGen.action.ReadValue<float>() > 0 && elevator==true && player._downUp==true)
        {          
            
            active = true;

            Debug.Log(active);
            StartCoroutine(TimeActiveAnim());
            StartCoroutine(TimeSoundActive());
         


        }
        else
            active = false;
          
       
            

    }
    private IEnumerator TimeActiveAnim()
    {


        yield return new WaitForSeconds(2f);
        _anim.SetBool("DownG", true);
        //soundGamePlay.Stop();


    }
    private IEnumerator TimeSoundActive()
    {


        yield return new WaitForSeconds(1f);
         soundActive.PlayDelayed(1.9f);
        soundGamePlay.Stop();

    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
          
            elevator = false;

        }
        else
            return;
    }
}
