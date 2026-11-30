using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class TrigWallSilverSword : MonoBehaviour
{
    public Animator _anim;
    public UIPlayerInteract sword;
    public GameObject wallSilver;
    void Start()
    {
        _anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (sword.takeSilver == true)
        {
            _anim.SetBool("Destroy", true);
            StartCoroutine(DestoryWall());
        }
        else
            return;
    }
    private IEnumerator DestoryWall()
    {

        yield return new WaitForSeconds(6);
        Destroy(wallSilver);

    }

}
