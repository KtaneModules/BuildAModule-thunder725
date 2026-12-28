#pragma warning disable IDE0044
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamIPianoKeys : BamInput {

    /// <summary> Keys in order, from C to B </summary>
    [SerializeField] KMSelectable[] keys;
    [SerializeField] MeshRenderer[] keyLights;
    [SerializeField] GameObject pianoCasing;
    [SerializeField] AudioClip[] keyPressedSounds;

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
        PrepareForNextPress();

        MechanismLog(true, "Initialization Complete");
        // Return the Keys Selectables so their parenting can be properly done
        return keys;
    }

    void KeyGotPressed(KMSelectable pressedKeySelectable, int pressedKeyIndex)
    {
        // Visual and sound feedback
        pressedKeySelectable.AddInteractionPunch(0.5f);

        StartKeyInteractionFeedback(pressedKeySelectable.transform);
        PlaySoundAndForget(keyPressedSounds[pressedKeyIndex]);

        if (moduleScriptReference.moduleSolved)
        { return; }

        // Since we allow wraparounds, there are 2 different values that are pressed:
        // pressedDigitDirect which is the value within the same octave
        // pressedDigitWraparound which is the closest value of the two that is within the neighboring octave
        int pressedDigitDirect = Mathf.Abs(pressedKeyIndex - currentLitKeyIndex);
        // To get the octave, check both sides (+12 and -12 semitones), and take the closest one
        int pressedDigitWraparound = Mathf.Min(Mathf.Abs(pressedKeyIndex - currentLitKeyIndex + 12), Mathf.Abs(pressedKeyIndex - currentLitKeyIndex - 12));
        

        
        

        // We have two possibilities, check if one of them is true, and submit it
        
        if (pressedDigitDirect == moduleScriptReference.GetExpectedNextDigit())
        {
            MechanismLog(true, "Pressed key {0}, with {1} lit. Difference (submitted digit) is {2}.",
                keyNames[pressedKeyIndex], keyNames[currentLitKeyIndex], pressedDigitDirect);

            // Submit, and if it was correct, change the lit key
            // It can still be incorrect due to Quirks like Parity Timer or Pile of Cookies though
            if (moduleScriptReference.ReceiveDigitFromInput(pressedDigitDirect))
            {
                waitingForDigitNumber++;
                if (waitingForDigitNumber <= 9)
                {
                    PrepareForNextPress();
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
        else if (pressedDigitWraparound == moduleScriptReference.GetExpectedNextDigit())
        {
            MechanismLog(true, "Pressed key {0}, with {1} lit. Difference (submitted digit) is {2} when wrapping around to the next octave.",
                keyNames[pressedKeyIndex], keyNames[currentLitKeyIndex], pressedDigitWraparound);

            // Submit, and if it was correct, change the lit key
            // It can still be incorrect due to Quirks like Parity Timer or Pile of Cookies though
            if (moduleScriptReference.ReceiveDigitFromInput(pressedDigitWraparound))
            {
                waitingForDigitNumber++;
                if (waitingForDigitNumber <= 9)
                {
                    PrepareForNextPress();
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
        else
        {
            // Send
            MechanismLog(true, "Pressed key {0}, with {1} lit. Difference (submitted digit) is either {2} or {3} with wraparound, but none are valid.",
                keyNames[pressedKeyIndex], keyNames[currentLitKeyIndex], pressedDigitDirect, pressedDigitWraparound);

            // Send the smallest number, we don't wanna send a value above 10 for submission that'll look weird in the log!
            moduleScriptReference.ReceiveDigitFromInput(Mathf.Min(pressedDigitDirect, pressedDigitWraparound));
        }
    }

    void PrepareForNextPress() // (int requiredOffset)
    {
        // We 

        // // For any required offset, allow indices 0 to (11-offset), as well as (offset) to 12
        // List<int> allowedKeys = new List<int>();
        // for (int i = 0; i < 12; i ++)
        // {
        //     if (i <= 11-requiredOffset || i >= requiredOffset)
        //     {
        //         allowedKeys.Add(i);
        //     }
        // }

        currentLitKeyIndex = new int[12] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }.PickRandom();
        for (int i = 0; i < 12; i++)
        {
            keyLights[i].material = i == currentLitKeyIndex ? litLightMaterial : unlitLightMaterial;
        }
    }



    // Variant of the button interaction with the Angles of the keys, since they rotate but don't move
    Dictionary<Transform, Coroutine> keyMovementDictionary = new Dictionary<Transform, Coroutine>();
    void StartKeyInteractionFeedback(Transform button)
	{
        // Avoid Coroutine Overlapping
        if (keyMovementDictionary.ContainsKey(button))
		{
            StopCoroutine(keyMovementDictionary[button]);
        }
		keyMovementDictionary[button] = StartCoroutine(KeyInteractionCoroutine(button));       
    }

	IEnumerator KeyInteractionCoroutine(Transform button)
	{
        Vector3 _downmostPosition = new Vector3(2, 180, 0);
        Vector3 _upmostPosition = Vector3.up * 180;

        const float duration = 0.2f;

        float timer = 0;
		while (timer < duration)
		{
            timer += Time.deltaTime;
            button.localEulerAngles = Vector3.Lerp(_downmostPosition, _upmostPosition, Mathf.InverseLerp(0, duration, timer));
            yield return new WaitForEndOfFrame();
        }

        button.localEulerAngles = _upmostPosition;
    }
}
