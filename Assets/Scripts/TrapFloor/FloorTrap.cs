using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class FloorTrap : MonoBehaviour
{
    public Animator _FloorDown;
    public TrigTrap trig;
    

    void Start()
    {
        _FloorDown = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        if (trig.animStart == true)
        {
            _FloorDown.SetBool("DownFloor", true);

        }
    }
}
