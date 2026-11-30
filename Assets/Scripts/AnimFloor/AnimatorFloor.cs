using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
//[RequireComponent(typeof(Animator))]
public class AnimatorFloor : MonoBehaviour
{
  
    public Animator _isDown001;
    


    void Start()
    {
        _isDown001 = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        

    }
	private void OnTriggerEnter(Collider other)
	{
      
        if (other.gameObject == other.CompareTag("FloorDown"))
        {
            
            _isDown001.SetBool("IsDown", true);
            Debug.Log(_isDown001);
            StartCoroutine( Floor001());
            
            
        }
		else
		{
            return;
		}
    } 

    
    IEnumerator Floor001()
    {
        yield return new WaitForSeconds(100f);

        _isDown001.SetBool("IsDown", true);

    } 
}
