#pragma warning disable IDE0044
using System.Collections;
using UnityEngine;

public class BamQTimer : BamQuirk {

    [SerializeField] GameObject timerMeshes;
    [SerializeField] TextMesh timerText;
    [SerializeField] AudioClip lowTimeRemainingClip;

    const float lowTimeAlert = 30f;
    bool lowTimeHasBeenChimed;

    float currentTime;
    Coroutine timerCoroutine;

    public override void HideSelf()
    {
        timerMeshes.SetActive(false);
        timerText.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        timerMeshes.SetActive(true);
        timerText.gameObject.SetActive(true);

        currentTime = 180f;

        timerCoroutine = StartCoroutine(Timer());

        lowTimeHasBeenChimed = false;

        MechanismLog(true, "Initialization Complete - You have {0} seconds to solve the module.", Mathf.FloorToInt(currentTime));
        return new KMSelectable[0];
    }


    public override void ReceiveModuleSolve()
    {
        StopCoroutine(timerCoroutine);

        if (currentTime >= 0)
        {
            MechanismLog(true, "Module solved, aborting timer.");
        }
        currentTime = 0;
        UpdateTimerText();
    }

    IEnumerator Timer()
    {
        // Add a delay, to not count down while the mechanisms are being set up
        // and being raised from the inside of the module

        yield return new WaitForSeconds(5);

        while (currentTime > 0)
        {
            currentTime = Mathf.Max(currentTime - Time.deltaTime, 0);

            if (lowTimeHasBeenChimed == false && currentTime <= lowTimeAlert)
            {
                MechanismLog(true, "Time is below the {0} seconds mark. Playing low time alert.", lowTimeAlert);
                lowTimeHasBeenChimed = true;
                PlaySoundAndForget(lowTimeRemainingClip);
            }

            if (currentTime <= 0)
            {
                if (moduleScriptReference.moduleSolved == false)
                {
                    MechanismLog(true, "Time ran out. Giving Strike!");
                    moduleScriptReference.ModuleShouldStrike();
                }
            }

            UpdateTimerText();

            yield return new WaitForEndOfFrame();
        }
    }

    void UpdateTimerText()
    {
        timerText.text = string.Format("{0}:{1}", Mathf.FloorToInt(currentTime/60), Mathf.FloorToInt(currentTime%60).ToString("00"));
    }
}
