#pragma warning disable IDE0044
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BamILetteredKeys : BamInput {

    [SerializeField] KMSelectable[] keys;
    TextMesh[] keyLabels;

    string[] selectedLetters;

    public override void HideSelf()
    {
        keyLabels = keys.Select(x => x.GetComponentInChildren<TextMesh>()).ToArray();

        foreach (KMSelectable key in keys)
        {
            key.gameObject.SetActive(false);
        }
    }

    public override KMSelectable[] InitializeMechanism()
    {
        // Generate which letter is allowed!!
        // There are 26 letters, with values 1-26
        // I want 3 keys from 1-9,
        // 4 keys from 10-19, and
        // 3 keys from 20-26
        // Then, every %10 in the range 0-9 must be represented exactly once.
        // 3 in the range 1-9 because they're easier to remember since there's no %10 to do

        // Start by 3 random letters in the 20s
        // They are the most limited so they MUST be brought!
        List<int> selectedDigits = new int[7] { 20,21,22,23,24,25,26}.Shuffle().Take(3).ToList();

        // If 20 isn't there, then 10 must be present since it's the only other 0 letter
        if (selectedDigits.Contains(20) == false) { selectedDigits.Add(10); }

        // Then, we've filled -0 for sure, as well as 2-3 other digits.
        // 2- are done, and maybe one 1- is done but that doesn't matter
        // Here are all other values that can appear that aren't already predetermined
        List<int> possibleDigits = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11, 12, 13, 14, 15, 16, 17, 18, 19 }.Shuffle();


        // For all of them, loop and check if we're allowed to add them
        foreach (int digit in possibleDigits)
        {
            // Don't keep looping for nothing!!
            if (selectedDigits.Count == 10) { break; }

            // We need a unique %10 value for it to work
            if (selectedDigits.Any(x => x%10 == digit%10) == true)
            { continue; }

            // If this is a unique %10, we still need to make sure we're not adding too many 0- or 1-!
            if (digit > 9)
            {
                // 1-
                // 4 of them only!
                if (selectedDigits.Count(x => x > 9 && x < 20) == 4)
                { continue; }

                selectedDigits.Add(digit);
            }
            else
            {
                // 0-
                // 3 of them only!
                if (selectedDigits.Count(x => x < 10) == 3)
                { continue; }

                selectedDigits.Add(digit);
            }
        }

        selectedLetters = selectedDigits.Shuffle().Select(x => BamExtensions.alphabet[x - 1]).ToArray();
        MechanismLog(true, "Selected letters to appear in order are {0}", selectedLetters.Join());

        // Setup the Keys
        for (int i = 0; i < 10; i ++)
        {
            keys[i].gameObject.SetActive(true);
            keyLabels[i].text = selectedLetters[i];
            
            int u = i; // Copy of i that doesn't get incremented to not kill the delegate
            keys[u].OnInteract += delegate() { KeyGotPressed(selectedLetters[u], keys[u]); return false; };
        }

        MechanismLog(true, "Initialization Complete");
        // Return the Keys Selectables so their parenting can be properly done
        return keys;
    }

    void KeyGotPressed(string pressedKeyLabel, KMSelectable pressedKeySelectable)
    {
        // Visual and Sound feedback
        pressedKeySelectable.AddInteractionPunch(0.7f);

        moduleScriptReference.audioManager.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, pressedKeySelectable.transform);
        StartButtonInteractionFeedback(pressedKeySelectable.transform, Axis.Y, -0.002f, 0.003f, 0.25f);

        if (moduleScriptReference.moduleSolved)
        { return; }

        int pressedDigit = (Array.IndexOf(BamExtensions.alphabet, pressedKeyLabel) + 1) % 10;
        MechanismLog(true, "Press key '{0}', which refers to digit {1}", pressedKeyLabel, pressedDigit);

        moduleScriptReference.ReceiveDigitFromInput(pressedDigit);
    }
}
