#pragma warning disable IDE0044
using System.Collections;
using UnityEngine;

public class BamIClockwork : BamInput {

    [SerializeField] GameObject TowerObject, buttonObject, TopDiscButtonObject, MiddleDiscButtonObject, BottomDiscButtonObject;
    [SerializeField] KMSelectable submitButtonSelectable, TopDisc, MiddleDisc, BottomDisc, TopDiscButtonSelectable, MiddleDiscButtonSelectable, BottomDiscButtonSelectable;
    [SerializeField] TextMesh[] digitTextMeshes;
    [SerializeField] AudioClip discRotationSound;
    KMAudio.KMAudioRef[] discRotationRefs;

    float[] DiscTargetAngles;
    Coroutine[] DiscRotationCoroutines;

    public override void HideSelf()
    {
        TowerObject.SetActive(false);
        buttonObject.SetActive(false);
        TopDisc.gameObject.SetActive(false);
        MiddleDisc.gameObject.SetActive(false);
        BottomDisc.gameObject.SetActive(false);
        TopDiscButtonObject.SetActive(false);
        MiddleDiscButtonObject.SetActive(false);
        BottomDiscButtonObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        TowerObject.SetActive(true);
        buttonObject.SetActive(true);
        TopDisc.gameObject.SetActive(true);
        MiddleDisc.gameObject.SetActive(true);
        BottomDisc.gameObject.SetActive(true);
        TopDiscButtonObject.SetActive(true);
        MiddleDiscButtonObject.SetActive(true);
        BottomDiscButtonObject.SetActive(true);

        TopDisc.OnInteract += delegate() { DiscGotPressed(0); return false; };
        MiddleDisc.OnInteract += delegate() { DiscGotPressed(1); return false; };
        BottomDisc.OnInteract += delegate() { DiscGotPressed(2);  return false; };
        submitButtonSelectable.OnInteract += SubmitDigit;
        TopDiscButtonSelectable.OnInteract += delegate () { DiscGotPressed(0);
            StartButtonInteractionFeedback(TopDiscButtonSelectable.transform, Axis.Y, 0.003f, 0.013f, 0.2f);
            moduleScriptReference.PlayBigButtonSound(); return false; };
        MiddleDiscButtonSelectable.OnInteract += delegate () { DiscGotPressed(1);
            StartButtonInteractionFeedback(MiddleDiscButtonSelectable.transform, Axis.Y, 0.003f, 0.013f, 0.2f);
            moduleScriptReference.PlayBigButtonSound(); return false; };
        BottomDiscButtonSelectable.OnInteract += delegate () { DiscGotPressed(2);
            StartButtonInteractionFeedback(BottomDiscButtonSelectable.transform, Axis.Y, 0.003f, 0.013f, 0.2f);
            moduleScriptReference.PlayBigButtonSound(); return false; };

        DiscTargetAngles = new float[3];
        DiscRotationCoroutines = new Coroutine[3];
        discRotationRefs = new KMAudio.KMAudioRef[3];

        return new KMSelectable[7] { TopDisc, MiddleDisc, BottomDisc, submitButtonSelectable,
            TopDiscButtonSelectable, MiddleDiscButtonSelectable, BottomDiscButtonSelectable };
    }

    void DiscGotPressed(int discIndex)
    {
        // Update the target angle, this is separate from the animation because we love cashing!
        DiscTargetAngles[discIndex] += discIndex == 0 ? 180f : discIndex == 1 ? 120f : 72f;

        if (DiscRotationCoroutines[discIndex] != null)
        {
            StopCoroutine(DiscRotationCoroutines[discIndex]);
        }
        else
        {
            // If the rotation is *started*, start playing the sound
            discRotationRefs[discIndex] = moduleScriptReference.audioManager.PlaySoundAtTransformWithRef(discRotationSound.name, transform);
        }

        DiscRotationCoroutines[discIndex] = StartCoroutine(RotateSingleDisc(discIndex));
    }

    IEnumerator RotateSingleDisc(int discIndex)
    {
        Transform discToRotate = discIndex == 0 ? TopDisc.transform : discIndex == 1 ? MiddleDisc.transform : BottomDisc.transform;

        float startingAngle = discToRotate.localEulerAngles.y;
        float timer = 0;
        const float timeToRotate = 0.35f;

        while (timer < timeToRotate)
        {
            timer += Time.deltaTime;
            discToRotate.localEulerAngles = Vector3.up * Mathf.Lerp(startingAngle, DiscTargetAngles[discIndex], Mathf.InverseLerp(0, timeToRotate, timer));
            yield return new WaitForEndOfFrame();
        }

        // At the very end, mod every angle by 360 because that's hell otherwise
        DiscTargetAngles[discIndex] = DiscTargetAngles[discIndex] % 360;
        discToRotate.localEulerAngles = Vector3.up * DiscTargetAngles[discIndex];

        DiscRotationCoroutines[discIndex] = null;

        discRotationRefs[discIndex].StopSound();
        discRotationRefs[discIndex] = null;
    }

    public override void RuleSeedGotSelected()
    {
        // Initialize the Clockwork Digits!
        for (int i = 0; i < 10; i ++)
        {
            digitTextMeshes[i].text = moduleScriptReference.clockworkTowerDigit[i].ToString();
        }

    }

    bool SubmitDigit()
    {
        /*      
                Top         Middle      Bottom      Digit
                0           0 x         0           5
                0           0 x         72          9
                0           0 x         144         8
                0           0 x         216         7
                0           0 x         288         6
                0           120         N/A         3
                0           240         N/A         1
                180         0           N/A         2
                180         120         N/A         0
                180         240         N/A         4

                However those are for Rule Seed 1
                They can be shuffled around, but the digit can be used as a direct index
        */

        StartButtonInteractionFeedback(submitButtonSelectable.transform, Axis.Y, 0.003f, 0.013f, 0.2f);
        moduleScriptReference.PlayBigButtonSound();


        if (DiscTargetAngles[0] == 0)
        {
            if (DiscTargetAngles[1] == 0)
            {
                if (DiscTargetAngles[2] == 0)
                {
                    moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[5]);
                }
                else if (DiscTargetAngles[2] == 72)
                {
                    moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[9]);
                }
                else if (DiscTargetAngles[2] == 144)
                {
                    moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[8]);
                }
                else if (DiscTargetAngles[2] == 216)
                {
                    moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[7]);
                }
                else if (DiscTargetAngles[2] == 288)
                {
                    moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[6]);
                }
                else
                {
                    MechanismLog(true, "Trying to submit digit with unknown target angle for Bottom Disc: {0}", DiscTargetAngles[2]);
                }
            }
            else if (DiscTargetAngles[1] == 120)
            {
                moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[3]);
            }
            else if (DiscTargetAngles[1] == 240)
            {
                moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[1]);
            }
            else
            {
                MechanismLog(true, "Trying to submit digit with unknown target angle for Middle Disc: {0}", DiscTargetAngles[1]);
            }
        }
        else if(DiscTargetAngles[0] == 180 || DiscTargetAngles[0] == -180)
        {
            if (DiscTargetAngles[1] == 0)
            {
                moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[2]);
            }
            else if (DiscTargetAngles[1] == 120)
            {
                moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[0]);
            }
            else if (DiscTargetAngles[1] == 240)
            {
                moduleScriptReference.ReceiveDigitFromInput(moduleScriptReference.clockworkTowerDigit[4]);
            }
            else
            {
                MechanismLog(true, "Trying to submit digit with unknown target angle for Middle Disc: {0}", DiscTargetAngles[1]);
            }
        }
        else
        {
            MechanismLog(true, "Trying to submit digit with unknown target angle for Top Disc: {0}", DiscTargetAngles[0]);
        }

        return false;
    }
}
