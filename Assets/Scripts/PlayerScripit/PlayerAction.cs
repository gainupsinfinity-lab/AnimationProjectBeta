using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAction : MonoBehaviour
{

    [SerializeField] public InputActionReference _interactIA;
    private CheckInteractable _checkInteractable;
    public UIPlayerInteract uIPlayerInteract;
    public GameObject sword, silverSword;
    public CanvasGroup notifyStar;
    public Animator _anim;
    public bool endLevel = false;
    public GameManager gameManager;
    public UIMainMenu mainMenu;
    public PlayerMovment sound;
    public AudioSource finalSound;
   


    void Start()
    {
        _checkInteractable = GetComponentInChildren<CheckInteractable>();
        _interactIA.action.started += Interact;
        _anim = GetComponent<Animator>();
    }
    private void Update()
    {
         //TakeiT();
        Finished();
        AlphaLevel();
    }


    private void Interact(InputAction.CallbackContext ctx)
    {
        var interactable = _checkInteractable.GetInteractable();
        if (interactable == null)
            return;

        interactable.Interact();
    }
    public void TakeiT()
    {

        if (_interactIA.action.ReadValue<float>() > 0)
        {
       
            _anim.SetBool("TakeIt", true);
           
        }
        else
        {
            _anim.SetBool("TakeIt", false);
        }
    }

    public void Finished()
    {
        if (uIPlayerInteract.amountStick == 1)
        {
            endLevel = true;
            Debug.Log(uIPlayerInteract.amountStick);
            _anim.SetBool("End", true);
            sword.SetActive(false);
            silverSword.SetActive(false);
            sound.Soundgameplay.Stop();
           
            StartCoroutine(Finish());
           


        }
    }
    private void AlphaLevel()
    {
        if (endLevel == true)
        {
            notifyStar.alpha = 1;

        }

    }
    private IEnumerator Finish()
    {

        yield return new WaitForSeconds(5);
        gameManager.timerisrunning = true;
        mainMenu.GameOv();

    }
   

}

