using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashAutoLoad : MonoBehaviour
{
    public float waitTime = 2f;

    void Start()
    {
        Invoke("LoadNextScene", waitTime);
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene("MainMenu");
    }
}

