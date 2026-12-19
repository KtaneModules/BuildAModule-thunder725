#pragma warning disable IDE0044
using System.Collections;
using UnityEngine;


public class BamOSegmentedDisplayOutput : BamOutput {

    [SerializeField] GameObject baseGameobject;
	[SerializeField] MeshRenderer[] segments;
    [SerializeField] Material[] segmentOnMaterials;
    [SerializeField] Material segmentOffMaterial;

    int[] materialsToUse;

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


        // Make it so 3 different red materials are used
        // Subsequent ones are guaranteed to be different,
        // This way, the same digit in a row will still have difference
        materialsToUse = new int[10];
        int mat = 0;
        for (int i = 0; i < 10; i ++)
        {
            materialsToUse[i] = mat;
            mat = (mat + UnityEngine.Random.Range(1, 3)) % 3;
        }


        // StartCoroutine(DebugAllDigits());
        StartCoroutine(DisplaySequenceDigits());

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }

    void DisplaySingleDigit(int digit, int counter)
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
            segments[i].material = digitSegments[digit][i] ? segmentOnMaterials[materialsToUse[counter]] : segmentOffMaterial;
        }
    }


    IEnumerator DisplaySequenceDigits()
    {
        int counter = 0;

        while (true)
        {
            if (counter >= 10)
            {
                DisplaySingleDigit(-1, 0);
            }
            else
            {
                DisplaySingleDigit(moduleScriptReference.startingDigitSequence[counter], counter);
            }

            // %13 makes it so the "pause empty display" lasts for 3 digits time-wise
            counter = (counter + 1) % 13;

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
                DisplaySingleDigit(-1, 0);
            }
            else
            {
                DisplaySingleDigit(counter, counter);
            }

            counter = (counter + 1) % 11;

            yield return new WaitForSeconds(1f);
        }
    }
}
