using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Animator))]
public class TakedStar : MonoBehaviour
{
    public UIPlayerInteract uIPlayerInteract;
    public PlayerAction _playerAction;
    [SerializeField] private CheckInteractable _interactables;
    [SerializeField] private string star = "StickFrequencyIntergalatic";
    public Animator _anim;
    public CanvasGroup notifyStar;
    [SerializeField] public int amountStick = 0;
    public bool pass = false;
    void Start()
    {
        _anim = GetComponent<Animator>();
        
    }
    public void EnableMovement(bool value)
    {
        pass = value;
    }

    // Update is called once per frame
    void Update()
    {
        var interactable = _interactables.GetInteractable();
        if (interactable is Item itemtaked)
        {

            if (itemtaked.ItemName == star)
            {
                if(_playerAction._interactIA.action.ReadValue<float>() > 0)
                {
                    Debug.Log("Star");
                    var number = 0;
                    number++;
                    Debug.Log(number);
                    amountStick += number;
                    Debug.Log(amountStick);
                }

                //pass = true;


                // _anim.SetBool("End", true);



            }
            else
                return;
        }


    }

    private void Finished()
    {
       
    }
    private IEnumerator TakeStar()
    {

        yield return new WaitForSeconds(3);
        notifyStar.alpha = 0;

    }

}