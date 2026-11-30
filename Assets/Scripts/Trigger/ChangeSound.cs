using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeSound : MonoBehaviour
{
    public AudioSource SoundGamplay, SoundTrap;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ChangeSound"))
        {
            SoundTrap.Play();
            SoundGamplay.Stop();

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ChangeSound"))
        {
            SoundTrap.Stop();
            SoundGamplay.Play();

        }
    }
}
