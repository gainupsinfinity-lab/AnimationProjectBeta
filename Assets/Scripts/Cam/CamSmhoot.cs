using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CamSmhoot : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference _lookIA;
    [SerializeField] private InputActionReference _scrollIA;
    [Space]
    [SerializeField] private Transform _followTarget;
    [Header("SmhootSetting")]
    [SerializeField] private float followSpeed;
    [SerializeField] private float RotSpeed;
    [Header("Vertical Rotation Setting")]
    [SerializeField] private float VerticalSpeed;
    [SerializeField] private bool invertY;
    [SerializeField] Vector2 minmaxRotation;
    [Header("Collision")]
    [SerializeField] private float collisionSpeed;
    [Header("Scroll")]
    [SerializeField] private bool _invertScroll;
    [SerializeField] private float scrollSpeed;
    [SerializeField] private Vector2 _minMaxDistance;
    [Header("Cam")]
    private float _camDistance;
    private Vector3 _camDirection;
    private Transform _camTransform;
    [Header("Enable")]
    private bool _canRotate = true;
    private bool _canScroll = true;
    [Header("GameOver")]
    public GameManager gameManager;
    public AudioClip gameOverSound,SoundNomesh;
    private AudioSource playerOver;
    public FloorNoMesh mesh;
    public TrigTrap trap;
    public PlayerAction stick;
    public ChangeSound sound;
    void Start()
    {
        _camTransform = Camera.main.transform;
        _camDistance = Vector3.Distance(_camTransform.position, transform.position);
        _camDirection = (_camTransform.position - transform.position).normalized;
        playerOver = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {
        followTarget();
        RotateVertical();
        ScrollDistance();

        if (gameManager.timerisrunning == true)
        {
            
            if ( trap.exitTrap == false || stick.endLevel==true)
            {

                return;

            }
           
            else
                playerOver.PlayOneShot(gameOverSound, 3);

        }
        if (mesh.noMesh == true && trap.exitTrap == false)
        {
            sound.SoundTrap.Stop();
            StartCoroutine(TimeFollow());
            
        }
            
      
    }
    public void EnableRotation(bool value)
    {
        _canRotate = value;
    }

    public void EnableScroll(bool value)
    {
        _canScroll = value;
    }

    public void EnableInput(bool value)
    {
        _canRotate = value;
        _canScroll = value;
    }
    private void FixedUpdate()
    {

        Ray ray = new Ray(transform.position, _camTransform.position - transform.position);
        if (Physics.Raycast(ray, out RaycastHit hit, _camDistance))
        {
            //_camTransform.position = Vector3.Lerp(_camTransform.position, hit.point, collisionSpeed * Time.deltaTime);
            _camTransform.position = Vector3.Lerp(_camTransform.position, hit.point, collisionSpeed * Time.deltaTime);

        }
        else
        {
            _camTransform.localPosition = Vector3.Lerp(_camTransform.localPosition, _camDirection * _camDistance, collisionSpeed * Time.deltaTime);
        }
    }
    private void followTarget()
    {
        transform.position = Vector3.Lerp(transform.position, _followTarget.position + Vector3.up, followSpeed * Time.deltaTime);
        var targetRot = Quaternion.Euler(transform.eulerAngles.x, _followTarget.eulerAngles.y, transform.eulerAngles.z);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, RotSpeed * Time.deltaTime);
    }
    private void RotateVertical()
    {
        if (!_canRotate)
            return;
        //var mouseY = Input.GetAxis("Mouse Y");
        var mouseY = _lookIA.action.ReadValue<float>();
        var eurlerX = transform.eulerAngles.x;

        if (eurlerX > 180)
            eurlerX -= 360;
        mouseY = invertY ? -mouseY : mouseY;

        eurlerX += mouseY * VerticalSpeed * Time.deltaTime;
        eurlerX = Mathf.Clamp(eurlerX, minmaxRotation.x, minmaxRotation.y);
        transform.eulerAngles = new Vector3(eurlerX, transform.eulerAngles.y, transform.eulerAngles.z);

    }
    private void ScrollDistance()
    {
        if (!_canScroll)
            return;

        var scroll = _scrollIA.action.ReadValue<float>();
        scroll = _invertScroll ? -scroll : scroll;
        _camDistance += scroll * scrollSpeed * Time.deltaTime;
        _camDistance = Mathf.Clamp(_camDistance, _minMaxDistance.x, _minMaxDistance.y);


    }
    private IEnumerator TimeFollow()
    {

        yield return new WaitForSeconds(1f);
        playerOver.PlayOneShot(SoundNomesh, 1);


    }

}
