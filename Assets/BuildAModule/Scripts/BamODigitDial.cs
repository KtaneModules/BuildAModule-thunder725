#pragma warning disable IDE0044
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class BamODigitDial : BamOutput
{
    [SerializeField] TextMesh[] digitTexts;
    [SerializeField] Transform needle;
    [SerializeField] GameObject digitParent, meshesParent;

    int[] newDigitOrder;
    List<int> digitSequence;
    const float angleBetweenDigits = 36f;
    const float needleRotationSpeed = 175f;

    int nextShownDigitIndex;
    float nextTargetAngle;
    /// <summary>
    /// To prevent Unity-Based "angle is -170 and not 190" shenanigans, control the angle 0-360 ourselves
    /// </summary>
    float currentAngle;
    float rotationDirection;
    int fullRotationsLeft;
    /// <summary> Used in the case where we must do a full rotation to come back: ignore the target angle until we leave it again! </summary>
    bool ignoreCurrentRotation;

    public override void HideSelf()
    {
        digitParent.SetActive(false);
        meshesParent.SetActive(false);
        needle.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        // Show elements
        digitParent.SetActive(true);
        meshesParent.SetActive(true);
        needle.gameObject.SetActive(true);

        // Shuffle and show digits
        newDigitOrder = new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }.Shuffle();
        for (int i = 0; i < 10; i++) { digitTexts[i].text = newDigitOrder[i].ToString(); }
        MechanismLog(false, "Digits on the Dial will be shown in the order {0}, starting at the top going clockwise.", newDigitOrder.Join());

        // Add the to-be-ignored digits
        // GenerateDigitSequence();
        digitSequence = moduleScriptReference.startingDigitSequence.ToList();


        // Start the rotation!!
        StartCoroutine(RotateNeedleForever());

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }

    void GenerateDigitSequence()
    {
        digitSequence = new List<int>();

        // Add the 10 digits
        for (int i = 0; i < 10; i ++)
        {
            int digitToAdd = moduleScriptReference.startingDigitSequence[i];

            digitSequence.Add(digitToAdd);

            if (i == 9)
            {
                // Potentially add 1 decoy, but that's it
                if (Random.value <= 0.2f)
                { digitSequence.Add(GetRandomDigitWithSameParity(digitToAdd)); }
                break;
            }

            // For every other digit
            // if the next digit is the same parity, add a decoy
            // if it's not the same parity, you *can* add a decoy but it's not necessary (we don't want to transmit 20 numbers either)

            if (IsDigitEven(digitToAdd) == IsDigitEven(moduleScriptReference.startingDigitSequence[i+1]))
            {
                digitSequence.Add(GetRandomDigitWithSameParity(digitToAdd));
            }
            else
            {
                if (Random.value <= 0.2f)
                { digitSequence.Add(GetRandomDigitWithSameParity(digitToAdd)); }
            }
        }


        MechanismLog(true, "With the added decoy same-parity digits, the transmitted sequence will be {0}", digitSequence.Join(""));
    }

    // Return a random digit that's Even or Odd
    int GetRandomDigitFromParity(bool mustBeEven)
    {
        return Random.Range(0, 4) * 2 + (mustBeEven ? 0 : 1);
    }

    // Determine if a digit is Even or Odd
    bool IsDigitEven(int digit)
    {
        return digit % 2 == 0;
    }

    int GetRandomDigitWithSameParity(int digit)
    {
        return GetRandomDigitFromParity(IsDigitEven(digit));
    }

    IEnumerator RotateNeedleForever()
    {
        rotationDirection = 1; // Clockwise
        nextShownDigitIndex = 0;
        nextTargetAngle = Array.IndexOf(newDigitOrder, digitSequence[nextShownDigitIndex]) * angleBetweenDigits;
        fullRotationsLeft = 1; // Make a really quick defuser able to catch the first output
        ignoreCurrentRotation = true;
        currentAngle = 0;

        while (true)
        {
            // Within the target threshold!
            if (Mathf.Abs(currentAngle - nextTargetAngle) < 2.5f)
            {
                if (ignoreCurrentRotation)
                {
                    goto JustMove;
                }

                if (fullRotationsLeft > 0)
                {
                    // We're within the target threshold, but we still need to do more full rotations
                    ignoreCurrentRotation = true;
                    fullRotationsLeft--;
                    goto JustMove;
                }

                // Switch Direction
                rotationDirection *= -1;

                // Next Digit!
                nextShownDigitIndex++;

                // Did all digits? Do 3 full rotations!
                if (nextShownDigitIndex == digitSequence.Count)
                {
                    nextShownDigitIndex = 0;
                    ignoreCurrentRotation = true;
                    fullRotationsLeft = 3;
                }

                // Determine the next Target Angle!
                nextTargetAngle = Array.IndexOf(newDigitOrder, digitSequence[nextShownDigitIndex]) * angleBetweenDigits;
            }
            else
            {
                // Reset the "Ignore Current Rotation" flag!
                if (ignoreCurrentRotation) { ignoreCurrentRotation = false; }
            }

        JustMove:
            // (+360)%360 to handle cases where it goes negative, as well as those where it goes above 360
            currentAngle = (currentAngle + needleRotationSpeed * Time.deltaTime * rotationDirection + 360) % 360;
            needle.localEulerAngles = Vector3.up * currentAngle;

            yield return new WaitForEndOfFrame();
        }
    }

}
