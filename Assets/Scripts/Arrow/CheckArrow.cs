using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckArrow : MonoBehaviour
{
    [SerializeField] private float distance;
    [SerializeField] private float Setdistance;
    public Transform _playerTransform;
    public GameObject arrow;
    void Start()
    {
        arrow = GameObject.FindWithTag("Arrow");
    }

    // Update is called once per frame
    void Update()
    {
        CheckDistance();
    }
    private void CheckDistance()
    {
        distance = Vector3.Distance(transform.position, _playerTransform.position);
        if (distance > Setdistance)
        {
            arrow.SetActive(true);
        }
        if (distance < Setdistance)
        {
            arrow.SetActive(false);
        }
            


    }
}
