using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamODigitDial : BamOutput
{
    [SerializeField] TextMesh[] digitTexts;
    [SerializeField] Transform needle;
    [SerializeField] GameObject digitParent, meshesParent;

    int[] newDigitOrder;
    const float angleBetweenDigits = 36f;
    const float needleRotationSpeed = 200f;

    int nextShownDigitIndex;
    float nextTargetAngle;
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
        MechanismLog(true, "Digits on the Dial will be shown in the order {0}, starting at the top going clockwise.", newDigitOrder.Join());

        // Start the rotation!!
        StartCoroutine(RotateNeedleForever());

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }

    IEnumerator RotateNeedleForever()
    {
        rotationDirection = 1; // Clockwise
        nextShownDigitIndex = 0;
        nextTargetAngle = Array.IndexOf(newDigitOrder, moduleScriptReference.startingDigitSequence[nextShownDigitIndex]) * angleBetweenDigits;
        fullRotationsLeft = 1; // Make a really quick defuser able to catch the first output
        ignoreCurrentRotation = true; 

        while (true)
        {
            // Within the target threshold!
            if (Mathf.Abs(needle.localEulerAngles.y - nextTargetAngle) < 2.5f)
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
                if (nextShownDigitIndex == 10)
                {
                    nextShownDigitIndex = 0;
                    ignoreCurrentRotation = true;
                    fullRotationsLeft = 2;
                }

                // Determine the next Target Angle!
                nextTargetAngle = Array.IndexOf(newDigitOrder, moduleScriptReference.startingDigitSequence[nextShownDigitIndex]) * angleBetweenDigits;
            }
            else
            {
                // Reset the "Ignore Current Rotation" flag!
                if (ignoreCurrentRotation) { ignoreCurrentRotation = false; }
            }

        JustMove:
            needle.localEulerAngles += Vector3.up * needleRotationSpeed * Time.deltaTime * rotationDirection;

            yield return new WaitForEndOfFrame();
        }
    }

}
