using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DifficultySelector : MonoBehaviour
{
    public void SelectDifficulty(string level)
{
    PlayerPrefs.SetString("Difficulty", level);
    PlayerPrefs.Save();
    SceneManager.LoadScene("Gameplay");
}

}

