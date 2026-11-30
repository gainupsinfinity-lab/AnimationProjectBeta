using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Emergency : MonoBehaviour
{
    public new Light light;
    public ActiveGen activeGen;
    void Start()
    {
        light = GetComponent<Light>();
        light.intensity = 0;
    }

    // Update is called once per frame
    void Update()
    {
       
        if (activeGen.active == true)
        {
            StartCoroutine(TimeActivEmergency());
        }

    }


    private IEnumerator TimeActivEmergency()
    {

     

        yield return new WaitForSeconds(2);
        light.intensity = 50;

    }
}
