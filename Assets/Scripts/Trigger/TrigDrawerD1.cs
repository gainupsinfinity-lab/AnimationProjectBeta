using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrigDrawerD1 : MonoBehaviour
{
    public ParticleSystem  esplosion;
    public AudioSource soundBarel;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SphereCollider"))
        {
            esplosion.Play();
            soundBarel.Play();
            Destroy(gameObject);
        }
    }

}
