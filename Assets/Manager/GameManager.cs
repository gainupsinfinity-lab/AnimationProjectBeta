using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public float timeRemaninGameManager;
    public float totaleTimeGameManager = 4f;
    public UIMainMenu uIMainMenu;
    public bool timerisrunning;
    public bool replay = false;

    void Start()
    {
       
        timeRemaninGameManager = totaleTimeGameManager;
        timerisrunning = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (timerisrunning == true)
            if (timeRemaninGameManager > 0)
            {

                TimeGamemanger();
            }
        if (timeRemaninGameManager == 0 || timeRemaninGameManager < 0)
        {
            uIMainMenu.GameOv();
            SceneManager.LoadScene("MenuScene");
            //menucontroller.RestartGame();
            TimeGamemanger();
            timerisrunning = false;
        }
        if (Input.GetKeyDown(KeyCode.Tab)) 
        {
            SceneManager.LoadScene("MenuScene");
          
        }
    }
    public void TimeGamemanger()
    {

        timeRemaninGameManager -= Time.deltaTime;

        int minutes = Mathf.FloorToInt(timeRemaninGameManager / 60);

        int seconds = Mathf.FloorToInt(timeRemaninGameManager % 60);

    }
    

}
