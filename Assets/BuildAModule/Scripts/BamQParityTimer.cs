#pragma warning disable IDE0044
using System;
using System.Linq;
using KModkit;
using UnityEngine;

public class BamQParityTimer : BamQuirk {

    [SerializeField] GameObject timerMesh;
    [SerializeField] MeshRenderer[] sphereMeshes;
    [SerializeField] TextMesh text;
    [SerializeField] MeshRenderer planeMesh;
    [SerializeField] Material[] sphereMaterials;
    [SerializeField] Material planeOddMaterial, planeEvenMaterial;
    [SerializeField] Color textOddColor, textEvenColor;

    int lastTimerValue;

    int parityCheckType;
    int digitToCompareAgainst;

    public override void HideSelf()
    {
        timerMesh.SetActive(false);
        text.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        timerMesh.SetActive(true);
        text.gameObject.SetActive(true);

        return new KMSelectable[0];
    }

    void Update()
    {
        int currentSecond = (int)moduleScriptReference.bombInfo.GetTime();
        if (lastTimerValue != currentSecond)
        {
            lastTimerValue = currentSecond;

            bool isEven = lastTimerValue % 2 == 0;
            if (isEven)
            {
                planeMesh.material = planeEvenMaterial;
                text.color = textEvenColor;
                text.text = "EVEN";
            }
            else
            {
                planeMesh.material = planeOddMaterial;
                text.color = textOddColor;
                text.text = "ODD";
            }

            sphereMeshes[0].material = sphereMaterials.PickRandom();
            sphereMeshes[1].material = sphereMaterials.PickRandom();
            sphereMeshes[2].material = sphereMaterials.PickRandom();
        }
    }

    public override void RuleSeedGotSelected()
    {
        parityCheckType = moduleScriptReference.selectedParityTimerValue;


        switch (parityCheckType)
        {
            case 0: // Digit you want to submit: can't pre-compute it!
                MechanismLog(true, "Initialization Complete - Parity will be checked against submitted digit.");
                break;

            case 1: // First Digit of SN
                digitToCompareAgainst = moduleScriptReference.bombInfo.GetSerialNumberNumbers().First();
                MechanismLog(true, "Initialization Complete - Parity will be checked against first digit of Serial Number: {0}.",
                    digitToCompareAgainst);
                break;

            case 2: // Last Digit of SN
                digitToCompareAgainst = moduleScriptReference.bombInfo.GetSerialNumberNumbers().Last();
                MechanismLog(true, "Initialization Complete - Parity will be checked against last digit of Serial Number: {0}.",
                    digitToCompareAgainst);
                break;

            case 3: // Sum of Digits in Serial Number
                digitToCompareAgainst = moduleScriptReference.bombInfo.GetSerialNumberNumbers().Sum();
                MechanismLog(true, "Initialization Complete - Parity will be checked against sum of digits of Serial Number: {0}.",
                    digitToCompareAgainst);
                break;

            case 4: // First Letter of SN
                char firstLetter = moduleScriptReference.bombInfo.GetSerialNumberLetters().First();
                digitToCompareAgainst = Array.IndexOf(BamExtensions.alphabet, firstLetter) +1;
                MechanismLog(true, "Initialization Complete - Parity will be checked against first letter of Serial Number: {0}, whose value is {1}.",
                    firstLetter, digitToCompareAgainst);
                break;

            case 5: // Last Letter of SN
                char lastLetter = moduleScriptReference.bombInfo.GetSerialNumberLetters().Last();
                digitToCompareAgainst = Array.IndexOf(BamExtensions.alphabet, lastLetter) +1;
                MechanismLog(true, "Initialization Complete - Parity will be checked against last letter of Serial Number: {0}, whose value is {1}.",
                    lastLetter, digitToCompareAgainst);
                break;

            case 6: // First digit of Rule Seed
                digitToCompareAgainst = moduleScriptReference.overridenRuleSeed.Seed;
                while (digitToCompareAgainst > 9) { digitToCompareAgainst /= 10; } // reduce to its leftmost digit - https://stackoverflow.com/questions/701322/how-can-you-get-the-first-digit-in-an-int-c
                MechanismLog(true, "Initialization Complete - Parity will be checked against first digit of the Rule Seed: {0}",
                    digitToCompareAgainst);
                break;

            case 7: // Last digit of Rule Seed
                digitToCompareAgainst = moduleScriptReference.overridenRuleSeed.Seed % 10;
                MechanismLog(true, "Initialization Complete - Parity will be checked against last digit of the Rule Seed: {0}",
                    digitToCompareAgainst);
                break;

            default:
                MechanismLog(true, "UNKNOWN PARITY CHECK TYPE RECEIVED: '{0}'. PLEASE REPORT TO thunder725.", parityCheckType);
                digitToCompareAgainst = 0;
                break;
        }
        
        
    }

    public override bool ModuleReceivedDigit(int digit)
    {
        // the only case of Rule Seed where it depends on the digit you actually submit
        if (parityCheckType == 0)
        {
            digitToCompareAgainst = digit;
        }
        

        int currentSubmissionTime = Mathf.FloorToInt(moduleScriptReference.bombInfo.GetTime());
        if (currentSubmissionTime % 2 == digitToCompareAgainst % 2)
        {
            MechanismLog(true, "Submitted a digit on an {0} second. That is correct", currentSubmissionTime % 2 == 0 ? "even" : "odd");
            return true;
        }
        else
        {
            MechanismLog(true, "Submitted a digit on an {0} second. That is incorrect, module will strike and submission has been ignored.",
                currentSubmissionTime % 2 == 1 ? "odd" : "even");
            return false;
        }
    }
}
