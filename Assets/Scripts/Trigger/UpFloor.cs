using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UpFloor : MonoBehaviour
{
    public Animator _anim;
    void Start()
    {
        _anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("UP ");
        if (other.CompareTag("Player"))
        {
            _anim.SetBool("Up", true);
        }
        
    }

}
