using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class BamQFishingRod : BamQuirk {

    [SerializeField] GameObject fishingRod, exclamationPoint;
    [SerializeField] Animator fishingRodAimator;

    [SerializeField] KMSelectable fishingRodSelectable;

    const float timeToCatchFish = 20f;
    Coroutine fishSpawnedCoroutine;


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
        fishingRodAimator.Play("Idle");
        exclamationPoint.SetActive(false);

        float timer = Random.Range(30f, 90f);
        MechanismLog(false, "Next fish will appear in {0}s.", timer);
        yield return new WaitForSeconds(timer);

        // Don't spawn fishes once the module has solved
        if (moduleScriptReference.moduleSolved == true)
        {
            MechanismLog(false, "Module has been solved, this fish and all future fishes have been cancelled.");
            yield break;
        }

        fishSpawnedCoroutine = StartCoroutine(SpawnFish());
    }

    IEnumerator SpawnFish()
    {
        fishingRodAimator.Play("FishingRodMoving");
        exclamationPoint.SetActive(true);
        MechanismLog(true, "Fish spawned, you have {0} seconds to catch the fish.", timeToCatchFish);

        yield return new WaitForSeconds(timeToCatchFish);

        MechanismLog(true, "You failed to catch a fish. Sending Strike!");
        moduleScriptReference.ModuleShouldStrike();
    }

    bool PressedFishingRod()
    {
        // Visual and sound feedback
        fishingRodSelectable.AddInteractionPunch(0.5f);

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
