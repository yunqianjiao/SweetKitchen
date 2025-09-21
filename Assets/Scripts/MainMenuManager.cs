using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        StartCoroutine(PlayClickAndLoadScene());
    }

    private IEnumerator PlayClickAndLoadScene()
    {
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene("DifficultySelect");
    }


    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}

