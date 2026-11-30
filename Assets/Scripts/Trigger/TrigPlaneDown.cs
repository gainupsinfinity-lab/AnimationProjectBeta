using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigPlaneDown : MonoBehaviour
{
    public PlayerMovment _player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("COLL PLANE ??");
        if (other.gameObject == other.CompareTag("PlaneDownEarth"))
        {
            _player.ControlCheckGround(true);
            Debug.Log(_player._control);
        }
    }
}
