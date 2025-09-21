using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    public void LoadSceneWithSound(string sceneName)
    {
        audioSource.PlayOneShot(clickSound);
        StartCoroutine(LoadAfterDelay(sceneName));
    }

    IEnumerator LoadAfterDelay(string sceneName)
    {
        yield return new WaitForSeconds(0.3f); 
        SceneManager.LoadScene(sceneName);
    }
}

