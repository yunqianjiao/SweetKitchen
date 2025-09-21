using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    public void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
            Debug.Log("Button clicked, trying to play sound.");
        }
        else
        {
            Debug.LogWarning("AudioSource or ClickSound not assigned in ButtonClickSound.");
        }
    }
}
