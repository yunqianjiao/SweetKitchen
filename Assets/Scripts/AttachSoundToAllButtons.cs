using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttachSoundToAllButtons : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        Button[] allButtons = FindObjectsOfType<Button>();
        foreach (Button btn in allButtons)
        {
            btn.onClick.AddListener(() =>
            {
                audioSource.PlayOneShot(clickSound);
            });
        }
    }

}
