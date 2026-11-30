using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BarelTrig : MonoBehaviour
{
    public ParticleSystem fire,esplosion;
    public DestroyWall _wall;
    public Collider _collider;
    public AudioSource _soundDestroy,crashObstacle;
    void Start()
    {
        _collider = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SphereCollider"))
        {
            if (_wall.wallDestroy == false)
            {
                _collider.isTrigger = false;
            }
            else if(_wall.destroyWall012 == true)
            {
                _collider.isTrigger = true;
                crashObstacle.Play();
                fire.Play();
                StartCoroutine(DestoryBarel());
            }

            
        }
    }

    private IEnumerator DestoryBarel()
    {

        yield return new WaitForSeconds(5);
        fire.Stop();
        crashObstacle.Stop();
        esplosion.Play();
        _soundDestroy.Play();
        Destroy(gameObject);


    }
}
