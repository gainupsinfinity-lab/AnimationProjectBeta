using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//
public class UIMainMenu : MonoBehaviour
{
    [SerializeField] private string _loadSceneName;
    [SerializeField] private List<string> _additiveSceneNames;
    public Button startButton, quitButton, loadButton;
    public bool replay, start;
    public GameManager _gameManager;


    private List<AsyncOperation> _loadOps = new List<AsyncOperation>();



    void Start()
    {

        Cursor.lockState = CursorLockMode.None;
        start = true;
        if (_gameManager)
        {
            replay = false;
            loadButton.gameObject.SetActive(true);
            startButton.gameObject.SetActive(true);

        }
        else
            return;


    }

    // Update is called once per frame
    void Update()
    {

    }
    public void NewGame()
    {
        SaveManager.Instance.ClearData();
        StartCoroutine(LoadNewScene(_loadSceneName));
    }
    public void LoadGame()
    {
        StartCoroutine(LoadNewScene(_loadSceneName));
    }

    public void Quit()
    {
        Application.Quit();
    }

    /*public IEnumerator LoadNewScene(string sceneName)
     {
         var asyncOperation =SceneManager.LoadSceneAsync(sceneName);
         asyncOperation.allowSceneActivation = false;
         while (!asyncOperation.isDone)
         {
            if (asyncOperation.progress >= 0.9)
                asyncOperation.allowSceneActivation = true;
            yield return null;
         }
        


     } */

    public IEnumerator LoadNewScene(string sceneName)
    {
        var asyncOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        asyncOp.allowSceneActivation = false;

        foreach (var name in _additiveSceneNames)
        {
            var asyncOpAdd = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);
            asyncOpAdd.allowSceneActivation = false;

            _loadOps.Add(asyncOpAdd);
        }

        while (!asyncOp.isDone)
        {
            //TODO
            //Update progress bar

            if (asyncOp.progress >= 0.9f)
            {
                foreach (var ao in _loadOps)
                {
                    ao.allowSceneActivation = true;
                }

                asyncOp.allowSceneActivation = true;
            }

            yield return null;
        }
    }
    public void GameOv()
    {
        replay = true;
        SaveManager.Instance.ClearData();

    }

}
