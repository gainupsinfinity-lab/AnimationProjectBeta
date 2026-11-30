using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjForward : MonoBehaviour
{
    [SerializeField] private float speed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MoveObj();
    }

    private void MoveObj()
	{
        transform.Translate(Vector3.forward* Time.deltaTime * speed);
	}
}
