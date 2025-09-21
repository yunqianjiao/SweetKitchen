using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
{
    string difficulty = DifficultyManager.difficulty;

    switch (difficulty)
    {
        case "Easy":
            Debug.Log("Easy Mode: Slower cook speed");
            //PanCook pan = FindObjectOfType<PanCook>();
            //if (pan != null) pan.cookSpeed = 0.5f;
            break;

        case "Medium":
            // PanCook panMed = FindObjectOfType<PanCook>();
            // if (panMed != null) panMed.cookSpeed = 1f;
            break;

        case "Hard":
            // PanCook panHard = FindObjectOfType<PanCook>();
            // if (panHard != null) panHard.cookSpeed = 1.5f;
            break;
    }
}

}
