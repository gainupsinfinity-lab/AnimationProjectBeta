using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OffLight : MonoBehaviour
{
    public DoorInteractable _door;
    public GameObject alarm;
    [SerializeField] private float setIntensity;
    void Start()
    {
       
        
    }

    // Update is called once per frame
    void Update()
    {
        OnOFF();
       // var light= alarm.GetComponent<Light>();

       /// light.intensity = _door._isOpen ? 0 : 7;
    }

    private void OnOFF()
    {
        var light = alarm.GetComponent<Light>();
        if (_door._isOpen == true)
        {
            light.intensity = 0;

        }
        if (_door._isOpen == false)
        {
            light.intensity = setIntensity;

        }
        
    }

  
       
}
