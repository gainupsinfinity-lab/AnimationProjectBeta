using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnOffTarget : MonoBehaviour
{
    public GameObject target;
    void Start()
    {
        target.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TimeTarget());
        }

    }

    

    private IEnumerator TimeTarget()
    {

        //Attack Routine

        yield return new WaitForSeconds(8);
        target.SetActive(false);

    }
}
