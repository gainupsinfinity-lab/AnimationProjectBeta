using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorNoMesh : MonoBehaviour
{
    public GameObject _floor;
    public bool noMesh = false;
    
    public void NoMeshRender(bool value)
    {
        noMesh = value;
    }

    void Start()
    {
        _floor.GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        var meshFloor = _floor.GetComponent<MeshRenderer>();
        if (meshFloor.enabled == false)
        {
            noMesh = true;
            Debug.Log("NO MESH");
            


        }

    }

   
}
