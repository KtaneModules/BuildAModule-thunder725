using System.Collections.Generic;
using UnityEngine;

public class BamIPianoKeys : BamInput {

    /// <summary> Keys in order, from C to B </summary>
    [SerializeField] KMSelectable[] keys;
    [SerializeField] MeshRenderer[] keyLights;
    [SerializeField] GameObject pianoCasing;

    readonly string[] keyNames = new string[12] { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"};

    int waitingForDigitNumber;
    int currentLitKeyIndex;
    [SerializeField] Material litLightMaterial, unlitLightMaterial;

    public override void HideSelf()
    {
        for (int i = 0; i < 12; i++)
        {
            keys[i].gameObject.SetActive(false);
            keyLights[i].gameObject.SetActive(false);
        }
        pianoCasing.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        for (int i = 0; i < 12; i++)
        {
            keys[i].gameObject.SetActive(true);
            keyLights[i].gameObject.SetActive(true);
        }
        pianoCasing.SetActive(true);

        for (int i = 0; i < 12; i++)
        {
            keyLights[i].material = unlitLightMaterial;
        }


        for (int i = 0; i < 12; i ++)
        {
            int u = i;
            keys[u].OnInteract += delegate () { KeyGotPressed(keys[u], u); return false; };
        }


        waitingForDigitNumber = 0;
        // We can ask for any number 0-9, so let's ask for 9 which is the most restrictive digit, and it'll always be good
        PrepareForPress(9);

        MechanismLog(true, "Initialization Complete");
        // Return the Keys Selectables so their parenting can be properly done
        return keys;
    }

    void KeyGotPressed(KMSelectable pressedKeySelectable, int pressedKeyIndex)
    {
        // Visual and sound feedback
        pressedKeySelectable.AddInteractionPunch(0.5f);


        if (moduleScriptReference.moduleSolved)
        { return; }

        int pressedDigit = Mathf.Abs(pressedKeyIndex - currentLitKeyIndex);

        if (pressedDigit > 9)
        {
            MechanismLog(true, "Pressed key {0}, with {1} lit. Difference (submitted digit) is {2} semitones; but you're not allowed to go above 9!!! Strike!",
                keyNames[pressedKeyIndex], keyNames[currentLitKeyIndex], pressedDigit);
            moduleScriptReference.ModuleShouldStrike();
        }
        else
        {
            MechanismLog(true, "Pressed key {0}, with {1} lit. Difference (submitted digit) is {2} semitones.",
                keyNames[pressedKeyIndex], keyNames[currentLitKeyIndex], pressedDigit);

            // Submit, and if it was correct, change the lit key
            if (moduleScriptReference.ReceiveDigitFromInput(pressedDigit))
            {
                waitingForDigitNumber++;
                if (waitingForDigitNumber <= 9)
                {
                    PrepareForPress(moduleScriptReference.finalDigitSequence[waitingForDigitNumber]);
                }
                else
                {
                    for (int i = 0; i < 12; i++)
                    {
                        keyLights[i].material = unlitLightMaterial;
                    }
                }
            }
        }
    }

    void PrepareForPress(int requiredOffset)
    {
        // For any required offset, allow indices 0 to (11-offset), as well as (offset) to 12
        List<int> allowedKeys = new List<int>();
        for (int i = 0; i < 12; i ++)
        {
            if (i <= 11-requiredOffset || i >= requiredOffset)
            {
                allowedKeys.Add(i);
            }
        }

        currentLitKeyIndex = allowedKeys.PickRandom();
        for (int i = 0; i < 12; i++)
        {
            keyLights[i].material = i == currentLitKeyIndex ? litLightMaterial : unlitLightMaterial;
        }
    }
}
