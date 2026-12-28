#pragma warning disable IDE0044
using UnityEngine;

public class BamQCookies : BamQuirk {


    [SerializeField] KMSelectable selectable;
    [SerializeField] GameObject objectToHide;
    [SerializeField] AudioClip[] cookieMunchingClips;

    bool CookieHasBeenEaten;

    public override void HideSelf()
    {
        objectToHide.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        objectToHide.SetActive(true);

        selectable.OnInteract += EatCookie;

        CookieHasBeenEaten = true;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[1] {selectable};
    }

    // If a digit is received, let it pass
    public override bool ModuleReceivedDigit(int digit)
    {
        if (CookieHasBeenEaten)
        {
            return true;
        }

        MechanismLog(true, "Trying to submit a digit, but you didn't eat a cookie in 2.3 seconds, you're gonna die of hunger!!!!!!!!!");
        return false;
    }

    // However, only ask for a new cookie after a SUCCESSFUL digit
    public override void ModuleReceivedSuccessfulDigit()
    {
        CookieHasBeenEaten = false;
    }

    bool EatCookie()
    {
        selectable.AddInteractionPunch(1f);
        PlaySoundAndForget(cookieMunchingClips.PickRandom());

        if (CookieHasBeenEaten == false)
        {
            MechanismLog(true, "Ate a cookie when you were hungry!");
            CookieHasBeenEaten = true;
        }        

        return false;
    }
}
