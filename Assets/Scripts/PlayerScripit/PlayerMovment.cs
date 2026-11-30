using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]

[RequireComponent(typeof(Animator))]

public class PlayerMovment : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference _moveIA;
    [SerializeField] public InputActionReference _runIA;
    [SerializeField] private InputActionReference _jumpIA;
    [SerializeField] private InputActionReference _rotateIA;
    [SerializeField] public InputActionReference _attackIA;
    [SerializeField] public InputActionReference _activeGen;
    [Header("SetSpeed")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    [SerializeField] private float rotSpeed;
    [Header("Stamina")]
    [SerializeField] private float staminaUsage;
    [SerializeField] private float staminaUsageJump=5;
    [SerializeField] public float staminaUsageSphere = 10;
    [SerializeField] private float manaUsage;
    [Header("Ground Settings")]
    [SerializeField] private float _groundDistance;
    [SerializeField] private float _groundRayOffset;
    [SerializeField] private LayerMask _groundMask;

    [Space]
    [SerializeField] public float jumpForce;
    [SerializeField] private float gravity = 9.81f;
    [SerializeField] private float gravityMultiplier = 1;
    [SerializeField] private float verticalVelocity;
    [Header("Prefab")]
    public GameObject spherePrefab;
    [SerializeField] private float distance;
    public Transform Pivotbullet;
    [SerializeField] private float bulletForce;
    [Header("TrapFloor")]
    public GameObject floor008, floor0015, floor022, floor023,floor009, floor016;
    public FloorNoMesh _meshFloor;
  [Header("Bool Player")]  
    public bool _canMove = true;
    public bool _control = true;
    public bool _canRotate = true;
    public bool _canAttack = true;
    public bool _canSpawn = true;
    public bool _downUp = false;
    public bool _newRot=false;
    public bool pointAttackSphere=true;
    private bool _isGrounded;

    [Header("Canvas")]
    public CanvasGroup manaFinisehd, levelOne, notifyGenerator,_gameOver;
    [Space]
    [Header("Component")]
    public CharacterController cc;
    public Animator _anim;
    public Vector3 motion;
    private Vector3 dir;
    public Transform test;
    [Space]
    [Header("Generator")]
    [SerializeField] private float button;
    [SerializeField] private float a, b, c;
    [SerializeField] private float distanceGenerator;
    public GameObject _Generator;
    public Transform generatorTrasform;
    [Header("Other Scripts")]
    public UIPlayerInteract manaGem;
    private SaveManager _saveManager;
    private PlayerStas _stats;
    public PlayerAction action;
    public TrigTrap _trigtrap;
    public ActiveGen generator;
    public GameManager gameManager;
    public UIMainMenu mainMenu;
    [Header("Audio")]
    public AudioSource Soundgameplay, soundSphere,jumpSound,run;
    public Component component;




    void Start()
    {
        levelOne.alpha = 1;
        StartCoroutine(TimeLevelOne());
        _saveManager = SaveManager.Instance;

        if (_saveManager)
        {
            _saveManager.SaveEvent += OnSave;
            _saveManager.LoadEvent += OnLoad;
        }

        cc = GetComponent<CharacterController>();
        _anim=GetComponent<Animator>();
        _stats = GetComponent <PlayerStas>();
        floor008.GetComponent<MeshCollider>();
        floor0015.GetComponent<MeshCollider>();
        floor022.GetComponent<MeshCollider>();
        floor023.GetComponent<MeshCollider>();
        floor009.GetComponent<MeshCollider>();
        floor016.GetComponent<MeshCollider>();
      

        Cursor.lockState = CursorLockMode.Locked;
        spherePrefab.SetActive(false);

        Soundgameplay.Play();
        var eco = component.GetComponent<AudioReverbZone>();
        eco.enabled = false;


    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Rotate();
        ApplyGravity();
        Jump();
        Attack();
        TrigTrap008();
        TrigTrap0015();
        TrigTrap022();
        TrigTrap023();
        TrigTrap009();
        TrigTrap016();
        ActiveGenerator();
      


        // RemoveStamina();
        cc.Move(motion * Time.deltaTime);
        _anim.SetBool("IsGrounded", cc.isGrounded);
        if (gameManager.timerisrunning == true)
        {
            if (action.endLevel == true)
            {
                _gameOver.alpha = 0;
            }
            else
            {
                StartCoroutine(GameOver());
                mainMenu.GameOv();
            }
                
          
            
        }
    }
    public void ControlCheckGround(bool value)
    {
        _control = value;
    }
   /* private void FixedUpdate()
    {
        if(_control)
        CheckGround();
        Debug.Log(_control);
    }*/
    public void EnableMovement(bool value)
    {
        _canMove = value;
    }
    public void EnableRotation(bool value)
    {
        _canRotate = value;
    }
    public void EnableInput(bool value)
    {
        _canMove = value;
        _canRotate = value;
    }
    public void EnableAttack(bool value)
    {
        
        _canAttack = value;
    }
    public void EnableSpwanerSphere(bool value)
    {

        pointAttackSphere = value;
        _canSpawn = value;
    }
    public void newRot(bool value)
    {

    
        _newRot = value;
    }

    private void Move()
    {
        var h = _anim.GetFloat("Horizontal");
        var v = _anim.GetFloat("Vertical");

        //var hori = Input.GetAxis("Horizontal");
        //var vert = Input.GetAxis("Vertical");

        if (!_canMove)
        {
            
            motion.x = 0;
            motion.z = 0;

            _anim.SetFloat("Horizontal", Mathf.Lerp(h, 0, 0.5f));
            _anim.SetFloat("Vertical", Mathf.Lerp(v, 0, 0.5f));

            return;
        }
        var hori = _moveIA.action.ReadValue<Vector2>().x;
        var vert = _moveIA.action.ReadValue<Vector2>().y;

        Vector3 vDir = transform.forward * vert; //vertical
        Vector3 hDir = transform.right * hori; //hori relativo al local
        dir = hDir + vDir;
        dir = Vector3.ClampMagnitude(dir, 1);

        if (_runIA.action.ReadValue<float>() > 0 && _stats.CurrentStamina > 0)
        {
            //Running
            dir *= runSpeed;
            
            _anim.SetFloat("Horizontal", Mathf.Lerp(h, hori * 2, 0.5f));
            _anim.SetFloat("Vertical", Mathf.Lerp(v, vert * 2, 0.5f));
            // _light.intensity = 1;

            if (dir.magnitude > 0)
            {
                _stats.RemoveStamina(staminaUsage * Time.deltaTime);
            }
            if (hori > 0 || vert > 0)
            {
                run.Play();
            }
            else
                return;




        }
        else
        {
            //Walk
            dir *= walkSpeed;

            _anim.SetFloat("Horizontal", Mathf.Lerp(h, hori, 0.5f));
            _anim.SetFloat("Vertical", Mathf.Lerp(v, vert, 0.5f));
          // _light.intensity = 0;
        }
        motion.x = dir.x;
        motion.z = dir.z;


    }
    public void Rotate()
    {
        if (!_canRotate)
            return;
        float maouseX = _rotateIA.action.ReadValue<float>() * rotSpeed * Time.deltaTime;
        transform.Rotate(0, maouseX, 0);
    }

    private void ApplyGravity()
    {
        if (cc.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -gravity;

        }
        else
        {
            verticalVelocity -= gravity * gravityMultiplier * Time.deltaTime * 10f;
        }
        motion.y = verticalVelocity;
    }
    private void Jump()
    {
        if (cc.isGrounded)
            _anim.SetBool("IsJumping", false);
            //_anim.SetBool("IsLanding", false);
           
        

        if (!_canMove)
            return;

        if (cc.isGrounded && _jumpIA.action.ReadValue<float>() > 0)
        {
            
            //verticalVelocity = jumpForce;
            _anim.SetBool("IsJumping", true);
            UsageManaGem();

        }


    }
     public void ApplyJump()
    {
        verticalVelocity = jumpForce;
        var eco = component.GetComponent<AudioReverbZone>();
        eco.enabled = false;
        jumpSound.PlayDelayed(0.5f);
    }

   
  
    public void CheckGround()
    {
        //  Ray ray = new Ray(transform.position + Vector3.up * _groundRayOffset, Vector3.down);
        //  _isGrounded = Physics.SphereCast(ray, _cc.radius, _groundDistance + _groundRayOffset, _groundMask);


        Ray ray = new Ray(transform.position + Vector3.up * _groundRayOffset, Vector3.down);
        _isGrounded = Physics.SphereCast(ray, cc.radius, _groundDistance + _groundRayOffset, _groundMask);
        // _isGrounded = Physics.Raycast(ray, _groundDistance + _groundRayOffset);
        Debug.DrawLine(transform.position + Vector3.up * _groundRayOffset, transform.position + Vector3.up* _groundRayOffset + Vector3.down *
           (_groundDistance + _groundRayOffset), Color.red);
    }

    public void AnimEnableMove()
    {
        _canMove = false;
    }

    public void AnimDisableMove()
    {
        _canMove = true;
    }

    private void Attack()
    { 
        if (_attackIA.action.ReadValue<float>() > 0 && _stats.CurrentStamina > 0)
        {
            pointAttackSphere = true;
          
            _anim.SetBool("Attack", true);
            spherePrefab.SetActive(true);
            
            _stats.RemoveStamina(staminaUsageSphere * Time.deltaTime);
            _canMove = false;
           

        }

        else
		{
            pointAttackSphere = false;
            
            _canMove = true;
            _anim.SetBool("Attack", false);
        }
        
		
    }

    public void SpwanSphere()
	{
        if (_canSpawn)
        {
            GameObject bullet = Instantiate(spherePrefab, transform.position, Pivotbullet.rotation);
            spherePrefab.transform.position = Pivotbullet.position;
            spherePrefab.transform.rotation = Pivotbullet.rotation;
            _canAttack = true;

            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.AddRelativeForce((Vector3.forward * bulletForce), ForceMode.Impulse);

            bullet.transform.SetParent(null);
            soundSphere.Play();


        }
        else
            staminaUsageSphere = 0;
            return;

    }
    /*
	#region 
	private void OnSave()
    {
        //Save Player Position
        var pos = transform.position;

       // _saveManager.Data.PlayerPosition = transform.position;

        
        PlayerPrefs.SetFloat("PlayerPos_X", pos.x);
        PlayerPrefs.SetFloat("PlayerPos_Y", pos.y);
        PlayerPrefs.SetFloat("PlayerPos_Z", pos.z);
        
    }

    private void OnLoad()
    {
        
        var pos = new Vector3();

        if (PlayerPrefs.HasKey("PlayerPos_X"))
            pos.x = PlayerPrefs.GetFloat("PlayerPos_X");

        if (PlayerPrefs.HasKey("PlayerPos_Y"))
            pos.y = PlayerPrefs.GetFloat("PlayerPos_Y");

        if (PlayerPrefs.HasKey("PlayerPos_Z"))
            pos.z = PlayerPrefs.GetFloat("PlayerPos_Z");
            

       // var pos = _saveManager.Data.PlayerPosition;
       transform.position = pos;
    }

#endregion
    */
    #region save callbacks

    private void OnSave()
    {
        //Save Player Position
        var pos = transform.position;

        _saveManager.Data.PlayerPosition = transform.position;

        /*
        PlayerPrefs.SetFloat("PlayerPos_X", pos.x);
        PlayerPrefs.SetFloat("PlayerPos_Y", pos.y);
        PlayerPrefs.SetFloat("PlayerPos_Z", pos.z);
        */
    }

    private void OnLoad()
    {
        /*
        var pos = new Vector3();

        if (PlayerPrefs.HasKey("PlayerPos_X"))
            pos.x = PlayerPrefs.GetFloat("PlayerPos_X");

        if (PlayerPrefs.HasKey("PlayerPos_Y"))
            pos.y = PlayerPrefs.GetFloat("PlayerPos_Y");

        if (PlayerPrefs.HasKey("PlayerPos_Z"))
            pos.z = PlayerPrefs.GetFloat("PlayerPos_Z");
            */

        var pos = _saveManager.Data.PlayerPosition;
        transform.position = pos;
    }

    #endregion
    private void TrigTrap008()
    {
        var coll=floor008.GetComponent<MeshCollider>();

        if (_trigtrap.animStart == true)
        {
            
            if (coll.enabled == false)
            {
               
                
                if (_trigtrap.exitTrap == false)
                {
                   
                    
                    _anim.SetBool("DownV", true);
                    _canMove = false;
                    if (_canMove == false)
                    {
                       
                        // soundTrap.Play();
                        // StartCoroutine(TimeTrap());
                        StartCoroutine(TimeRunning());
                        
                    }
                 

                }

            }
        }
        else
            return;
       
    }
    private void TrigTrap0015()
    {
        var coll = floor0015.GetComponent<MeshCollider>();
       
        if (_trigtrap.animStart == true)
        {
            if (coll.enabled == false)
            {
                
                if (_trigtrap.exitTrap == false)
                {
                    _anim.SetBool("DownV", true);
                    _canMove = false;
                }

            }
        }
       
    }
    private void TrigTrap022()
    {
        var coll = floor022.GetComponent<MeshCollider>();
        
        if (_trigtrap.animStart == true)
        {
            if (coll.enabled == false)
            {
                if (_trigtrap.exitTrap == false)
                {
                    _anim.SetBool("DownV", true);
                    _canMove = false;
                }

            }
            
        }
        
    }
    private void TrigTrap023()
    {
        var coll = floor023.GetComponent<MeshCollider>();
        if (_trigtrap.animStart == true)
        {
            if (coll.enabled == false)
            {
                if (_trigtrap.exitTrap == false)
                {
                    _anim.SetBool("DownV", true);
                    _canMove = false;
                }

            }
        }
      
    }
    private void TrigTrap009()
    {
        var coll = floor009.GetComponent<MeshCollider>();
        if (_trigtrap.animStart == true)
        {
            if (coll.enabled == false)
            {
                if (_trigtrap.exitTrap == false)
                {
                    _anim.SetBool("DownV", true);
                    _canMove = false;
                }
            }
        }
       
    }
    private void TrigTrap016()
    {
        var coll = floor016.GetComponent<MeshCollider>();
        if (_trigtrap.animStart == true)
        {
            if (coll.enabled == false)
            {
                if (_trigtrap.exitTrap == false)
                {
                    _anim.SetBool("DownV", true);
                    _canMove = false;
                }

            }
        }

    }
    
    private void UsageManaGem()
    {
       if( _jumpIA.action.ReadValue<float>() > 0 &&_stats.CurrentStamina > 0 && manaGem.takeManaGem == true)
        {
            var eco = component.GetComponent<AudioReverbZone>();
            eco.enabled = true;

            _stats.RemoveStamina(staminaUsageJump * Time.deltaTime);
            _stats.RemoveMana(manaUsage * Time.deltaTime);
            if ( manaGem.amountGem == 1)
            {
                jumpForce = 25;
               
                if (_stats.CurrentMana <= 0)
                {
                    jumpForce = 10;
                    manaFinisehd.alpha = 1;
                    StartCoroutine(TimeManaFinisehd());
                    manaGem.gemBlueMana.alpha = 0;
                    manaGem.takeManaGem = false;
                    eco.enabled = false;



                }

            }
            else if ( manaGem.amountGem > 1)
            {
                
                jumpForce = 25;
             
                if (_stats.CurrentMana <= 0)
                {
                    jumpForce = 10;
                    manaFinisehd.alpha = 1;
                    StartCoroutine(TimeManaFinisehd());
                    manaGem.gemBlueMana.alpha = 0;
                    manaGem.takeManaGem = false;
                    eco.enabled = false;
                }
            }
       }           
    }
    private IEnumerator TimeManaFinisehd()
    {

        yield return new WaitForSeconds(3);
        manaFinisehd.alpha = 0;

    }
    private IEnumerator TimeLevelOne()
    {

        yield return new WaitForSeconds(2);
        levelOne.alpha = 0;


    }
    private void ActiveGenerator()
    {
       
        if (generator.elevator == true)
        {
            _downUp = false;

            
            test.rotation = Quaternion.Euler(a, b, c);
            //distanceGenerator = Vector3.Distance(new Vector3(0, 0, transform.position.z), new Vector3(transform.position.x, 0, 0));
            distanceGenerator = Vector3.Distance(transform.position, generatorTrasform.position);
            if (transform.rotation == test.rotation)
            {
               
               // StartCoroutine(TimeNotifyGenerator());
                _newRot = true;
                if (distanceGenerator < 0.565)
                {
                    
                    notifyGenerator.alpha = 1;
                    StartCoroutine(TimeNotifyGenerator());
                    Debug.Log(distanceGenerator);
                    _canMove = false;
                  //  StartCoroutine(TimeEnableMovment());
                    if (_activeGen.action.ReadValue<float>() > 0)
                    {
                        _anim.SetTrigger("Generator");
                        //_anim.SetTrigger("Generator");
                        //StartCoroutine(AnimGenerator());
                        _downUp = true;
                        _newRot = false;
                        notifyGenerator.alpha = 0;
                        StartCoroutine(TimeNanActive());





                    }
                }
                if ((distanceGenerator > 7.65 && distanceGenerator < 7.67))
                {
                    var dir = _moveIA.action.ReadValue<Vector2>();
                    if (dir.x > 0 && dir.y > 0)
                        _canMove = true;

                }
            }

        }
    }
    private void NanActiveGen()
    {
        if (_downUp == true)
        {
            _downUp = false;
            button = _activeGen.action.ReadValue<float>();
            button = -1;
            Debug.Log(button);
            float maouseX = _rotateIA.action.ReadValue<float>() * rotSpeed * Time.deltaTime;
            transform.Rotate(0, maouseX, 0);
            _canMove = true;


        }
    }

    private IEnumerator TimeNanActive()
    {

        yield return new WaitForSeconds(1f);
        NanActiveGen();
        

    }

    private IEnumerator TimeEnableMovment()
    {

        yield return new WaitForSeconds(7f);
        
        _canMove = true;

    }
    private IEnumerator TimeNotifyGenerator()
    {
        yield return new WaitForSeconds(4f);
        //test.rotation = transform.rotation;
        notifyGenerator.alpha = 0; ;

    }
    private IEnumerator AnimGenerator()
    {

        yield return new WaitForSeconds(0.5f);

        _anim.SetTrigger("Generator");

    }
   
    private IEnumerator GameOver()
    {

        yield return new WaitForSeconds(2f);
        _gameOver.alpha=1;


    }
   

    private IEnumerator TimeRunning()
    {

        yield return new WaitForSeconds(2f);
        gameManager.timerisrunning = true;


    }

    

    /* private void RemoveStamina() // se cammina opzione non messa;
	{
        if (motion.x==0 && motion.z==0) 
		{
            return;
        }
		else
		{
            //Move();
            _stats.RemoveStamina(staminaUsage * Time.deltaTime);
        }
        if(_stats.CurrentStamina == 0)
		{
            _canMove = false;
		}
    
        
	} */



}
