#pragma warning disable IDE0044
using System.Collections;
using UnityEngine;

public class BamQInvertedPyramid : BamQuirk {

    [SerializeField] Transform pyramid;
    [SerializeField] AudioClip pyramidSpawnSound;
    [SerializeField] Animator pyramidAnimator;
    public override void HideSelf()
    {
        pyramid.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        pyramid.gameObject.SetActive(true);

        StartCoroutine(AnimatePyramid());

        moduleScriptReference.invertedPyramidPresent = true;

        MechanismLog(true, "Initialization Complete");
        return new KMSelectable[0];
    }


    IEnumerator AnimatePyramid()
    {
        // Starts off
        float finalScale = pyramid.localScale.x;
        pyramid.localScale = Vector3.zero;

        // Wait for it...
        yield return new WaitForSeconds(3.5f);

        PlaySoundAndForget(pyramidSpawnSound);

        pyramidAnimator.Play("PyramidSpawn");
    }
}
