using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamQInvertedPyramid : BamQuirk {

    [SerializeField] Transform pyramid;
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


        // It appears by spawning, which makes it easier to have the scale we want
        float timer = 0;
        // First vertically
        const float transitionTime = 0.35f;
        Vector3 transitionScale = new Vector3(0.2f, finalScale, 0.2f);
        while (timer < transitionTime)
        {
            timer += Time.deltaTime;
            pyramid.localScale = Vector3.Lerp(Vector3.zero, transitionScale, Mathf.InverseLerp(0, transitionTime, timer));
            yield return new WaitForEndOfFrame();
        }

        // Then Horizontally
        timer = 0;
        while (timer < transitionTime)
        {
            timer += Time.deltaTime;
            pyramid.localScale = Vector3.Lerp(transitionScale, Vector3.one * finalScale, Mathf.InverseLerp(0, transitionTime, timer));
            yield return new WaitForEndOfFrame();
        }


        // Then, indefinite rotation
        timer = 0;
        float angle;
        const float speed = 0.04f;
        const float amplitude = 5f;

        while (true)
        {
            timer += Time.deltaTime * speed;
            angle = Mathf.Sin(timer);

            // sine cubed makes the ramps steeper,
            // you spend less time travelling and more time at the extremes
            pyramid.localEulerAngles = Vector3.up * angle * angle * angle * amplitude;
            yield return new WaitForEndOfFrame();
        }
    }
}
