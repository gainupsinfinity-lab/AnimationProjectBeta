using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class DestroyWall : MonoBehaviour
{
    public Animator _anim;
    [SerializeField] private ParticleSystem _particleWall;
    [SerializeField] private ParticleSystem _particleWall2;
    public PlayerMovment player;
    public GameObject wall012;
    public CanvasGroup notify;
    public int number = 0;
    public bool insideWall = false;
    public bool wallDestroy = false;
    public bool destroyWall012 = false;
    public AudioSource soundEnergetic;
    public AudioSource explosion;
    
    void Start()
    {
        _anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (insideWall == true)
        {
            
            //_anim.SetTrigger("Target");
            _anim.SetBool("Wall", true);
        }
        else
            _anim.SetBool("Wall", false);

       
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("SphereCollider"))
        {
            soundEnergetic.Play();
         
            _particleWall.Play();
            insideWall = true;
            number++;
            //Debug.Log(number);
            if(number >20 )
            {
                _particleWall.Stop();
                _particleWall2.Play();
                explosion.Play();
               
                

            }
           
            if(number > 25)
            {
                player.pointAttackSphere = false;
                notify.alpha = 1;
                StartCoroutine(Message());
                player._canSpawn = false;
                _anim.SetBool("Destroy", true);
                wallDestroy = true;
                _particleWall2.Stop();
                




            }
            
            if (wallDestroy == true)
            {
               // StartCoroutine(TimeBoxColider());
                StartCoroutine(Destroy());
                var coll = wall012.GetComponent<BoxCollider>();
                //coll.enabled = false;
                coll.isTrigger = true;
            }



        }
       

    }
    private IEnumerator Destroy()
    {
        
        yield return new WaitForSeconds(3);
        //wall012.SetActive(false);
        Destroy(wall012);
        destroyWall012 = true;
       


    }

    private IEnumerator Message()
    {
        yield return new WaitForSeconds(2);
        notify.alpha = 0;

    }
    private IEnumerator TimeBoxColider()
    {
        var coll = wall012.GetComponent<BoxCollider>();

        yield return new WaitForSeconds(5);
        coll.enabled = false;
    }



}
