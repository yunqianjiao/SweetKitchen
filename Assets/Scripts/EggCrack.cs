using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggCrack : MonoBehaviour
{
    public GameObject yolkPrefab;
    public AudioClip crackSound;
    private AudioSource crackAudioSource;

    public float minCrackForce = 0.3f;

    void Start()
    {
        crackAudioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pan"))
        {
            EggDrag drag = GetComponent<EggDrag>();
            if (drag != null && drag.isBeingDragged)
                return;

            float impactForce = collision.relativeVelocity.magnitude;
            Debug.Log("Impact Force: " + impactForce);

            if (impactForce >= minCrackForce)
            {
                CrackEgg();
            }
        }
    }

    void CrackEgg()
    {
        if (crackSound != null)
        {
            AudioSource.PlayClipAtPoint(crackSound, transform.position);
            Debug.Log("Playing crack sound via PlayClipAtPoint");
        }


        if (yolkPrefab != null)
        {
            Vector3 panCenter = GameObject.FindGameObjectWithTag("Pan").transform.position;
            GameObject yolk = Instantiate(yolkPrefab, panCenter + new Vector3(0, 0.05f, 0), Quaternion.identity);

            GameObject pan = GameObject.FindGameObjectWithTag("Pan");
            if (pan != null)
            {
                PanCook cookScript = pan.GetComponent<PanCook>();
                if (cookScript != null)
                {
                    cookScript.StartCooking(yolk);
                }
            }

            CookingStepsManager stepManager = FindObjectOfType<CookingStepsManager>();
            if (stepManager != null)
            {
                stepManager.AdvanceStep();
            }
            else
            {
                Debug.LogWarning("No CookingStepsManager found in scene!");
            }

        }

        Destroy(gameObject);
    }
}
