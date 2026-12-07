using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamOSegmentedDisplay : BamOutput {

    [SerializeField] GameObject baseGameobject;
	[SerializeField] MeshRenderer[] segments;
    [SerializeField] Material segmentOnMaterial, segmentOffMaterial;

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
        foreach (MeshRenderer m in segments)
        {
            m.gameObject.SetActive(false);
        }
    }

    public override KMSelectable[] InitializeMechanism()
    {
        baseGameobject.gameObject.SetActive(true);
        foreach (MeshRenderer m in segments)
        {
            m.gameObject.SetActive(true);
            m.material = segmentOffMaterial;
        }

        // StartCoroutine(DebugAllDigits());
        StartCoroutine(DisplaySequenceDigits());

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }

    void DisplaySingleDigit(int digit)
    {
        // Method to turn them all off
        if (digit == -1)
        {
            for (int i = 0; i < 6; i++)
            {
                segments[i].material = segmentOffMaterial;
            }
            return;
        }

        for (int i = 0; i < 6; i ++)
        {
            segments[i].material = digitSegments[digit][i] ? segmentOnMaterial : segmentOffMaterial;
        }
    }


    IEnumerator DisplaySequenceDigits()
    {
        int counter = 0;

        while (true)
        {
            if (counter == 10)
            {
                DisplaySingleDigit(-1);
            }
            else
            {
                DisplaySingleDigit(moduleScriptReference.startingDigitSequence[counter]);
            }

            counter = (counter + 1) % 11;

            yield return new WaitForSeconds(1f);
        }
    }




    IEnumerator DebugAllDigits()
    {
        int counter = 0;

        while (true)
        {
            if (counter == 10)
            {
                DisplaySingleDigit(-1);
            }
            else
            {
                DisplaySingleDigit(counter);
            }

            counter = (counter + 1) % 11;

            yield return new WaitForSeconds(1f);
        }
    }
}
