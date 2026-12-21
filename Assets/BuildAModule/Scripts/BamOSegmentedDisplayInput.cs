#pragma warning disable IDE0044
using System.Linq;
using UnityEngine;

public class BamOSegmentedDisplayInput : BamInput {

    [SerializeField] GameObject baseGameobject, submitButtonObject;
	[SerializeField] MeshRenderer[] segments;
    [SerializeField] KMSelectable[] segmentsSelectables;
    [SerializeField] Material segmentOnMaterial, segmentOffMaterial;
    [SerializeField] KMSelectable submitButtonSelectable;
    [SerializeField] AudioClip[] displayPressSounds;


    bool[] currentSegmentState;

    readonly bool[][] digitSegments = new bool[10][]
    {
        new bool[6]{true, false, true, true, true, false},    // 0
        new bool[6]{false, true, false, false, true, false},  // 1
        new bool[6]{false, true, false, false, true, true},   // 2
        new bool[6]{true, false, false, false, true, true},   // 3
        new bool[6]{true, true, false, false, true, false},   // 4
        new bool[6]{true, false, false, true, false, true},   // 5
        new bool[6]{false, true, false, true, true, false},   // 6
        new bool[6]{false, false, true, true, false, true},    // 7
        new bool[6]{true, true, false, true, true, false},    // 8
        new bool[6]{true, false, false, true, true, false},   // 9
    };

    public override void HideSelf()
    {
        baseGameobject.gameObject.SetActive(false);
        submitButtonObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        baseGameobject.gameObject.SetActive(true);
        submitButtonObject.SetActive(true);
        foreach (MeshRenderer m in segments)
        {
            m.gameObject.SetActive(true);
            m.material = segmentOffMaterial;
        }

        segmentsSelectables[0].OnInteract += delegate () { PressedSegment(0); return false; };
        segmentsSelectables[1].OnInteract += delegate () { PressedSegment(1); return false; };
        segmentsSelectables[2].OnInteract += delegate () { PressedSegment(2); return false; };
        segmentsSelectables[3].OnInteract += delegate () { PressedSegment(3); return false; };
        segmentsSelectables[4].OnInteract += delegate () { PressedSegment(4); return false; };
        segmentsSelectables[5].OnInteract += delegate () { PressedSegment(5); return false; };
        submitButtonSelectable.OnInteract += PressedSubmitButton;

        currentSegmentState = new bool[6];

        MechanismLog(true, "Initialization Complete");
        return segmentsSelectables.Concat(new KMSelectable[1] { submitButtonSelectable }).ToArray();
    }

    void PressedSegment(int segmentIndex)
    {
        // Visual and Sound feedback
        segmentsSelectables[segmentIndex].AddInteractionPunch(0.2f);
        PlaySoundAndForget(displayPressSounds.PickRandom());

        // We always accept this edit, even after module solved

        // Flip the truthiness of this segment
        currentSegmentState[segmentIndex] ^= true;

        // Show material
        segments[segmentIndex].material = currentSegmentState[segmentIndex] ? segmentOnMaterial : segmentOffMaterial;
    }

    bool PressedSubmitButton()
    {
        // Visual and Sound feedback
        submitButtonSelectable.AddInteractionPunch(0.7f);

        StartButtonInteractionFeedback(submitButtonSelectable.transform, Axis.Y, 0.005f, 0.0116f, 0.25f);
        moduleScriptReference.PlayBigButtonSound();

        if (moduleScriptReference.moduleSolved)
        { return false; }


        // Check all 10 digits
        for (int i = 0; i < 10; i++)
        {
            bool[] digitToCompareAgainst = digitSegments[i].ToArray();

            for (int s = 0; s < 6; s++)
            {
                // If two segments aren't in the same state, this digit is wrong
                if (digitToCompareAgainst[s] != currentSegmentState[s])
                {
                    break;
                }

                // Landing here means the current segment is correct
                // If we're on s = 5, then all 6 segments are correct
                if (s == 5)
                {
                    moduleScriptReference.ReceiveDigitFromInput(i);
                    return false;
                }
            }

            // Landing here means current digit is wrong, so go to the next loop
        }

        // This is if none of the digits match
        MechanismLog(true, "Couldn't find match for a digit where the segments are {0}; in reading order (angle, diagonal, vertical, angle, vertical, dot)",
            currentSegmentState.Select(b => b ? "On" : "Off").Join());
        return false;
    }
}
