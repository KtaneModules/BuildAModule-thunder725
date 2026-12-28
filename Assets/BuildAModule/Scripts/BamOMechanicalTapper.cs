#pragma warning disable IDE0044
using System;
using System.Collections;
using UnityEngine;

public class BamOMechanicalTapper : BamOutput {

    [SerializeField] GameObject leftLeg, rightLeg, middleBar, resetButtonObject;
    [SerializeField] KMSelectable resetButtonSelectable;
    [SerializeField] Transform tapper;
    [SerializeField] AudioClip tapSound;


    const float timeToGoDown = 0.05f;
    const float timeIdleAtBottom = 0.15f;
    const float timeToGoUp = 0.1f;
    const float timeBetweenTaps = 0.15f;
    const float timeBetweenSequences = 0.8f;
    const float highestTapperDistance = 0.008f;

    bool previousTapFinished;
    Coroutine sequenceTransmissionCoroutine;

    int currentDigitIndex;

    readonly Vector2Int[] tapDefinitions = new Vector2Int[10]
    {
        new Vector2Int(4,0),
        new Vector2Int(1,1),
        new Vector2Int(1,2),
        new Vector2Int(1,3),
        new Vector2Int(2,1),
        new Vector2Int(2,2),
        new Vector2Int(2,3),
        new Vector2Int(3,1),
        new Vector2Int(3,2),
        new Vector2Int(3,3)
    };


    public override void HideSelf()
    {
        leftLeg.SetActive(false);
        rightLeg.SetActive(false);
        middleBar.SetActive(false);
        resetButtonObject.SetActive(false);
        tapper.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        leftLeg.SetActive(true);
        rightLeg.SetActive(true);
        middleBar.SetActive(true);
        resetButtonObject.SetActive(true);
        tapper.gameObject.SetActive(true);

        resetButtonSelectable.OnInteract += RestartSequence;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[1] {resetButtonSelectable};
    }

    bool RestartSequence()
    {
        moduleScriptReference.PlayBigButtonSound();
        StartButtonInteractionFeedback(resetButtonSelectable.transform, Axis.Y, 0.005f, 0.013f, 0.2f);
        resetButtonSelectable.AddInteractionPunch(.5f);

        if (sequenceTransmissionCoroutine != null)
        {
            StopCoroutine(sequenceTransmissionCoroutine);
            sequenceTransmissionCoroutine = null;
        }

        sequenceTransmissionCoroutine = StartCoroutine(TransmitSequence());

        return false;
    }

    IEnumerator TransmitSequence()
    {
        previousTapFinished = false;
        currentDigitIndex = 0;

        for (int i = 0; i < 10; i ++)
        {
            // Register the digits' Taps
            currentDigitIndex = i;
            // Can't use the Tap Code directly, index it in the Rule Seed table!
            int digitToShow = moduleScriptReference.startingDigitSequence[currentDigitIndex];
            // tapDefinitions is still in order 0123456789, but that's not what our table is!
            // Table uses 1234567890 order, so we offset it by 1
            Vector2Int taps = tapDefinitions[(Array.IndexOf(moduleScriptReference.tapCodeTable, digitToShow) + 1)%10];
            
            // First sequence of taps
            for (int t = 0; t < taps.x; t ++)
            {
                StartCoroutine(SingleTap());
                previousTapFinished = false;
                while (previousTapFinished == false)
                { yield return new WaitForEndOfFrame(); }
            }

            // 0 is 4 taps and nothing, don't do a double "time between sequences" pause
            if (taps.y != 0)
            {
                // Wait in-between sequences
                yield return new WaitForSeconds(timeBetweenSequences);

                // Second sequence of taps
                for (int t = 0; t < taps.y; t++)
                {
                    StartCoroutine(SingleTap());
                    previousTapFinished = false;
                    while (previousTapFinished == false)
                    { yield return new WaitForEndOfFrame(); }
                }
            }

            // Wait in-between sequences again
            yield return new WaitForSeconds(timeBetweenSequences);
        }

        // End of Sequence!
        sequenceTransmissionCoroutine = null;
    }

    IEnumerator SingleTap()
    {
        previousTapFinished = false;
        float timer = 0f;

        // Going down!!
        while (timer < timeToGoDown)
        {
            timer += Time.deltaTime;
            tapper.localPosition = Vector3.up * Mathf.Lerp(highestTapperDistance, 0.0f, Mathf.InverseLerp(0, timeToGoDown, timer));
            yield return new WaitForEndOfFrame();
        }

        // Idling at the bottom
        PlaySoundAndForget(tapSound);
        resetButtonSelectable.AddInteractionPunch(0.05f);
        timer = 0f;
        yield return new WaitForSeconds(timeIdleAtBottom);

        // Going up!!
        while (timer < timeToGoUp)
        {
            timer += Time.deltaTime;
            tapper.localPosition = Vector3.up * Mathf.Lerp(0.0f, highestTapperDistance, Mathf.InverseLerp(0, timeToGoUp, timer));
            yield return new WaitForEndOfFrame();
        }

        // Idle at the top
        yield return new WaitForSeconds(timeBetweenTaps);
        previousTapFinished = true;
    }
}
