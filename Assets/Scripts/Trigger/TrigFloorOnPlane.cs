using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigFloorOnPlane : MonoBehaviour
{
    public GameObject player,trigplaneExit;
    //public bool isPlaneDown = true;
    //public TrigExitPlaneDownUp trig;
    public BoxCollider coll;
    void Start()
    {
        //_collider = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("HA COLLISO?");
        if (other.gameObject == other.CompareTag("Player")) 
        {
         


                coll=trigplaneExit.GetComponent<BoxCollider>();
               // _collider =trig.GetComponent<BoxCollider>();
            //_collider.isTrigger = false;
            coll.isTrigger = false;
           // _collider.gameObject.SetActive(false);
          //  trig.player.SetActive(true);
            player.SetActive(true);

            // isPlaneDown = false;

        }

    }

}
