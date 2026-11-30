using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIPlayerInteract : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private CheckInteractable _interactables;
    //[SerializeField] private Interactable interact;
    [SerializeField] private string potion= "Healt";
    [SerializeField] private string Stamina = "Stamina";
    [SerializeField] private string SferaAttack = "SphereStarlight";
    [SerializeField] private string gemBlue = "GemBlue";
    [SerializeField] private string keyDoorElevatore = "KeyElevator";
    [SerializeField] private string StickFrequencyIntergalatic = "StickFrequencyIntergalatic";
    [SerializeField] private string SilverSword= "SilverSword";

    [SerializeField] private int newLIfeHealt;
    // [SerializeField] private float force=25;

    public CanvasGroup takeStamina, staminas, SphereStarlight, gemBlueMana, CanvNotifyMana, KeyElevator, KeyElevatorTwo, notifyGems, notPotion, notPotions,takeSilverSword;
    public PlayerAction _playerAction;
    public PlayerStas _playerStas;
    public PlayerMovment sphereAttack, Jumping;
    public GameObject _smallSword, _silverSword,wall71,wall72,wall73,wall76,wall77,wall78;
    public bool takeManaGem = false;
    public bool takeSilver = false;
    [SerializeField] public int amount= 0;
    [SerializeField] private int amountstam = 0;
    [SerializeField] public int amountGem = 0;
    [SerializeField] private int amountPotion = 0;
    [SerializeField] public int amountStick = 0;
    public AudioSource soundObject, takeSphere, keySuccess, finalSound;



    private void Start()
    {
        //var obj = FindObjectOfType<Interactable>();
        _silverSword.SetActive(false);


    }
    public void EnableTakeManaGem(bool value)
    {
        takeManaGem = value;
    }

    private void Update()
    {
        var interactable = _interactables.GetInteractable();
        var obj = FindObjectOfType<Interactable>(gameObject);
        
        

        /*
        if (interactable)
            _canvasGroup.alpha = 1;
        else
            _canvasGroup.alpha = 0;
            */

        //_canvasGroup.alpha = interactable ? 1 : 0;
        _canvasGroup.alpha = interactable != null ? 1 : 0;
       
        if (interactable is Item item)
        {
            _text.text = $"Pick Up {item.ItemName}";
           
        }
        else if (interactable) 
        {
            _text.text = $"{interactable.gameObject.name}";

           
        }
        if(interactable is Item itemtaked)
        {
            
            if (itemtaked.ItemName == potion)
            {
                Debug.Log("Potion");

                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    StartCoroutine(SoundKeySuccess());
                    CountPotion();
                     
                    if (amountPotion == 1)
                    {
                        notPotion.alpha = 1;
                        StartCoroutine(NotPostion());
                    }
                    if (amountPotion > 1)
                    {
                        notPotions.alpha = 1;
                        StartCoroutine(NotPotions());
                    }

                    _playerStas.GainHealth(50);   
                    
                    if (_playerStas.MaxHealth ==100)
                    {
                        _playerStas.GainHealth(0);
                    }
                   
                }
               
            }
            if (itemtaked.ItemName == Stamina)
            {
                Debug.Log("Stamina");
                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    StartCoroutine(SoundTimeTake());
                    //  var nstamina=0;
                    // nstamina++;
                    // amountstam += nstamina;
                    CountStam();
                    Debug.Log(amountstam);
                    if ( amountstam == 1)
                    {
                        takeStamina.alpha = 1;
                        StartCoroutine(TimeNotifyStamina());
                    }
                    if( amountstam > 1)
                    {
                       
                        staminas.alpha = 1;
                        StartCoroutine(TimeNotifyStaminas());
                    }

                    
                    
                    _playerStas.GainStamina(50);
                   

                    if (_playerStas.MaxStamina == 100)
                    {
                        _playerStas.GainStamina(0);
                    }

                }

            }
            if (itemtaked.ItemName == SferaAttack)
            {
               
                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    StartCoroutine(SoundTimeSphere());
                    if (sphereAttack._canSpawn == true)
                    {
                        return;
                    }
                    else
                    {
                       
                        SphereStarlight.alpha = 1;
                        sphereAttack._canSpawn = true;
                        sphereAttack.staminaUsageSphere = 10;
                        StartCoroutine(TimeNotifySphereStarlight());
                    }
                    



                }

            }
            if (itemtaked.ItemName == gemBlue)
            {
             
                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    StartCoroutine(SoundTimeTake());
                    CountGem();
                    if (amountGem==1)
                    {
                        CanvNotifyMana.alpha = 1;
                        StartCoroutine(TimeNotifyGemMana());
                    }
                    if (amountGem > 1)
                    {
                        _playerStas.GainMana(100);
                        notifyGems.alpha = 1;
                        StartCoroutine(TimeNotifyManas());
                    }

                    gemBlueMana.alpha = 1;
                    
                   
                    takeManaGem = true;
                    Debug.Log(takeManaGem);
                                     


                }

            }

            if (itemtaked.ItemName == keyDoorElevatore)
            {
                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    var number = 0;
                    number++;
                    Debug.Log(number);
                    amount += number;
                    if (amount == 1)
                    {
                        StartCoroutine(SoundTimeTake());
                        KeyElevator.alpha = 1;
                        StartCoroutine(KeyElevatorOne());
                    }
                    if (amount == 2)
                    {
                        StartCoroutine(SoundKeySuccess());
                        KeyElevatorTwo.alpha = 1;
                        StartCoroutine(KeyElevatorSecond());
                    }

                    
                }

                
            }
            if (itemtaked.ItemName == StickFrequencyIntergalatic)
            {
                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    StartCoroutine(SoundKeySuccess());
                    StartCoroutine(FinalSound());
                    Debug.Log("Star");
                    var number = 0;
                    number++;
                    Debug.Log(number);
                    amountStick += number;
                   
                }
            }
            if (itemtaked.ItemName == SilverSword)
            {
                if (_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    takeSilver = true;
                    StartCoroutine(TimeTakeSilverSword());
                }
            }





            else
                return;
               // Debug.Log("NOPOTION");
           


        }


        // if (interactable is Item item)
        //    _text.text = $"Pick Up {item.ItemName}";
        // else
        //   _text.text = "Interact";
    }
    private int CountPotion()
    {

        var numbers = 0;
        numbers++;
        amountPotion += numbers;
        return amountPotion;


    }

    private int CountStam()
    {

        var numbers = 0;
        numbers++;
        amountstam += numbers;
        return amountstam;
            

    }
    private int CountGem()
    {

        var numbers = 0;
        numbers++;
        amountGem += numbers;
        return amountGem;


    }

    private void CheckObject()
	{
        var obj = FindObjectOfType<Interactable>(gameObject);

    }
    private IEnumerator TimeNotifyStamina()
    {

        yield return new WaitForSeconds(2);
        takeStamina.alpha = 0;

    }
    private IEnumerator TimeNotifyStaminas()
    {

        yield return new WaitForSeconds(2);
        staminas.alpha = 0;

    }
    private IEnumerator TimeNotifySphereStarlight()
    {    

        yield return new WaitForSeconds(2);
        SphereStarlight.alpha = 0;

    }
    private IEnumerator TimeNotifyGemMana()
    {

        yield return new WaitForSeconds(2);
        CanvNotifyMana.alpha = 0;

    }
    private IEnumerator TimeNotifyManas()
    {

        yield return new WaitForSeconds(2);
        notifyGems.alpha = 0;

    }
    private IEnumerator KeyElevatorOne()
    {

        yield return new WaitForSeconds(3);
        KeyElevator.alpha = 0;

    }
    private IEnumerator KeyElevatorSecond()
    {

        yield return new WaitForSeconds(3);
        KeyElevatorTwo.alpha = 0;

    }
    private IEnumerator NotPostion()
    {

        yield return new WaitForSeconds(2f);
        notPotion.alpha = 0;

    }
    private IEnumerator NotPotions()
    {

        yield return new WaitForSeconds(2f);
         notPotions.alpha = 0;

    }
    private IEnumerator SoundTimeTake()
    {

        yield return new WaitForSeconds(0.5f);
        soundObject.Play();

    }
    private IEnumerator SoundTimeSphere()
    {

        yield return new WaitForSeconds(0.5f);
        takeSphere.Play();

    }
    private IEnumerator SoundKeySuccess()
    {

        yield return new WaitForSeconds(0.5f);
        keySuccess.Play();

    }
    private IEnumerator TimeTakeSilverSword()
    {

        yield return new WaitForSeconds(1.5f);
        _silverSword.SetActive(true);
        _smallSword.SetActive(false);
        keySuccess.Play();
        takeSilverSword.alpha = 1;
        StartCoroutine(TimetakeSilverCanvas());

    }
    private IEnumerator TimetakeSilverCanvas()
    {

        yield return new WaitForSeconds(1f);
        takeSilverSword.alpha = 0;

    }
    private IEnumerator FinalSound()
    {
        yield return new WaitForSeconds(0.5f);
        finalSound.PlayDelayed(4f);
        Destroy(wall71); Destroy(wall72); Destroy(wall73); Destroy(wall76);
        Destroy(wall77); Destroy(wall78);
    }

}
