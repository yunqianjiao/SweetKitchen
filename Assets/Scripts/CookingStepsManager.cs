using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CookingStepsManager : MonoBehaviour
{
    public TextMeshProUGUI instructionText;
    private int currentStep = 0;

    private string[] steps = {
        "Step 1: Crack the Egg",
        "Step 2: Cook the Egg",
        "Step 3: Serve the Dish"
    };

    void Start()
    {
        UpdateInstruction();
    }

    public void AdvanceStep()
    {
        currentStep++;
        if (currentStep < steps.Length)
        {
            UpdateInstruction();
        }
        else
        {
            instructionText.text = "Done!";
        }
    }

    void UpdateInstruction()
    {
        if (instructionText != null)
            instructionText.text = steps[currentStep];
    }
}

