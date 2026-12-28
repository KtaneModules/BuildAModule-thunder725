#pragma warning disable IDE0044
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class BamQFishingRod : BamQuirk {

    [SerializeField] GameObject fishingRod, exclamationPoint;
    [SerializeField] Animator fishingRodAimator;
    [SerializeField] AudioClip bitingSound, caughtSound;

    [SerializeField] KMSelectable fishingRodSelectable;


    KMAudio.KMAudioRef bitingSoundRef;
    const float timeToCatchFish = 20f;
    Coroutine fishSpawnedCoroutine;
    bool fishIsBiting;



    public override void HideSelf()
    {
        fishingRod.SetActive(false);
        exclamationPoint.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        fishingRod.SetActive(true);
        exclamationPoint.SetActive(true);

        fishingRodSelectable.OnInteract += PressedFishingRod;

        StartCoroutine(WaitForNextFish());

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[1] { fishingRodSelectable };
    }

    IEnumerator WaitForNextFish()
    {

        fishIsBiting = false;
        fishingRodAimator.Play("Idle");
        exclamationPoint.SetActive(false);

        float timer = Random.Range(30f, 90f);
        MechanismLog(false, "Next fish will appear in {0}s.", timer);
        yield return new WaitForSeconds(timer);

        // Don't spawn fishes once the module has solved
        if (moduleScriptReference.moduleSolved == true)
        {
            MechanismLog(false, "Module has been solved, this fish and all future fishes have been cancelled.");
            fishIsBiting = false;
            yield break;
        }

        fishSpawnedCoroutine = StartCoroutine(SpawnFish());
    }

    IEnumerator SpawnFish()
    {
        fishingRodAimator.Play("FishingRodMoving");
        exclamationPoint.SetActive(true);
        MechanismLog(true, "Fish spawned, you have {0} seconds to catch the fish.", timeToCatchFish);

        fishIsBiting = true;
        bitingSoundRef = moduleScriptReference.audioManager.PlaySoundAtTransformWithRef(bitingSound.name, transform);

        yield return new WaitForSeconds(timeToCatchFish);

        if (moduleScriptReference.moduleSolved == true)
        {
            MechanismLog(false, "Module has been solved, this fish and all future fishes have been cancelled.");
            bitingSoundRef.StopSound();
            fishIsBiting = false;
            StopCoroutine(fishSpawnedCoroutine);
            fishSpawnedCoroutine = null;
            yield break;
        }

        MechanismLog(true, "You failed to catch a fish. Sending Strike!");
        moduleScriptReference.ModuleShouldStrike();

        // No special sound, it'll get cut off by the strike sound either way ^^"
        PlaySoundAndForget(caughtSound);
        bitingSoundRef.StopSound();

        // Cancel the current fish
        if (fishSpawnedCoroutine != null)
        {
            StopCoroutine(fishSpawnedCoroutine);
            fishSpawnedCoroutine = null;
        }

        // Restart next Fish!
        StartCoroutine(WaitForNextFish());
    }

    bool PressedFishingRod()
    {
        if (fishIsBiting == false)
        {
            return false;
        }

        // Visual and sound feedback
        fishingRodSelectable.AddInteractionPunch(0.5f);

        PlaySoundAndForget(caughtSound);
        bitingSoundRef.StopSound();

        // Cancel the current fish
        if (fishSpawnedCoroutine != null)
        {
            StopCoroutine(fishSpawnedCoroutine);
            fishSpawnedCoroutine = null;
        }

        // Restart next Fish!
        StartCoroutine(WaitForNextFish());

        return false;
    }
}
