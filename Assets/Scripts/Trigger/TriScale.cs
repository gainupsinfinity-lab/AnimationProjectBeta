using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriScale : MonoBehaviour
{
    private Transform scaleTranform;
    public Transform playerTransform;
    void Start()
    {
        scaleTranform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            Debug.Log("SCALE");
        }
    }
}
