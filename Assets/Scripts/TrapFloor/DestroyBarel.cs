using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBarel : MonoBehaviour
{
    public GameObject barel1, barel2, barel3, barel4;
    //public GameObject _floor;
    public MeshRenderer _floor;
   

    void Start()
    {
        _floor.GetComponent<MeshRenderer>();
       
       

    }

    // Update is called once per frame
    void Update()
    {
        if (_floor.enabled == false)
        {
           
            Destroy(barel1);
            Destroy(barel2);
            Destroy(barel3);
            Destroy(barel4);
           

        }

    }
  

    

}
