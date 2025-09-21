using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PanCook : MonoBehaviour
{
    [Header("Scene Objects & Materials")]
    public GameObject yolkObject;
    public Material cookedMaterial;
    public Material burnedMaterial;
    public Button stopButton;

    [Header("Timing / Speed")]
    public float cookSpeed = 1f;
    public float cookedTime = 2f;
    public float overcookTime = 3.5f;

    private float timer = 0f;
    private bool isCooking = false;
    private bool hasReachedCooked = false;
    private AudioSource audioSource;
    private GameObject currentYolk;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        string difficulty = PlayerPrefs.GetString("Difficulty", "Easy");
        switch (difficulty)
        {
            case "Easy":
                cookSpeed   = 0.5f;
                cookedTime  = 3.0f;
                overcookTime= 6.0f;
                break;
            case "Medium":
                cookSpeed   = 1.0f;
                cookedTime  = 2.0f;
                overcookTime= 3.5f;
                break;
            case "Hard":
                cookSpeed   = 2.0f;
                cookedTime  = 1.0f;
                overcookTime= 1.8f;
                break;
        }
        Debug.Log($"Difficulty set to {difficulty}. cookSpeed={cookSpeed}, cookedTime={cookedTime}, overcookTime={overcookTime}");

        if (stopButton != null)
        {
            stopButton.gameObject.SetActive(false); 
            stopButton.interactable = false;
        }
    }

    void Update()
    {
        if (!isCooking) return;

        timer += Time.deltaTime * cookSpeed;

        if (!hasReachedCooked && timer >= cookedTime)
        {
            hasReachedCooked = true;

            if (yolkObject != null && cookedMaterial != null)
                yolkObject.GetComponent<Renderer>().material = cookedMaterial;

            if (stopButton != null)
                stopButton.interactable = true; 

            Debug.Log("Perfect doneness reached — press STOP!");
        }

        if (timer >= overcookTime)
        {
            OvercookYolk();
        }
    }

    public void StartCooking(GameObject yolk)
    {
        yolkObject  = yolk;
        currentYolk = yolk;
        isCooking   = true;
        hasReachedCooked = false;
        timer = 0f;

        if (audioSource != null)
            audioSource.Play();

        if (stopButton != null)
        {
            stopButton.gameObject.SetActive(true);
            stopButton.interactable = false;
        }
    }

    public void StopCooking()
    {
        if (!hasReachedCooked)
        {
            Debug.Log("Too early — egg is still raw!");
            return;
        }

        isCooking = false;

        if (stopButton != null)
            stopButton.gameObject.SetActive(false);

        StartCoroutine(LoadSuccessScene());
    }

    IEnumerator LoadSuccessScene()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("SuccessScene");
    }

    void OvercookYolk()
    {
        isCooking = false;

        if (currentYolk != null && burnedMaterial != null)
            currentYolk.GetComponent<Renderer>().material = burnedMaterial;

        if (stopButton != null)
            stopButton.gameObject.SetActive(false);

        Debug.Log("Yolk overcooked! Game Over.");
        StartCoroutine(EndGameDelay());
    }

    IEnumerator EndGameDelay()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("GameOver");
    }
}
