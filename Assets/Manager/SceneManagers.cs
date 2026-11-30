using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneManagers : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       // SaveManager.Instance.Load();
        StartCoroutine(WaitAndLoad(.1f));
    }

    // Update is called once per frame
    
    public IEnumerator WaitAndLoad(float delay)
    {
        yield return new WaitForSeconds(delay);
        print("load");
        SaveManager.Instance.Load();
        //
    }
}

