using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{
    //[SerializeField] private float topBoundZ,lowBoundZ,topBoundX,lowBoundX;
    public GameObject sphere;
    public bool _way =false;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(_way==false)
        {
            Destroy(sphere, 5);
        }
       
     
    }

    public void OnCollisionEnter(Collision  other)
    {
        _way = true;
        Destroy(this.sphere);
        Debug.Log(this.sphere);
       
    }



}
