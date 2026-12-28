#pragma warning disable IDE0044
using UnityEngine;

public class BamQBlackHoleBomb : BamQuirk {

    [SerializeField] MeshRenderer inner, outer;
    [SerializeField] Vector3 innerRotationFrequencies, innerRotationAmplitudes;
    [SerializeField] Vector3 outerRotationFrequencies, outerRotationAmplitudes;
    /// <summary>
    /// Scale Data. X is frequency, YZ are start and end of lerp
    /// </summary>
    [SerializeField] Vector3 innerScaleData, outerScaleData;

    public override void HideSelf()
    {
        inner.gameObject.SetActive(false);
        outer.gameObject.SetActive(false);
    }

    public override KMSelectable[] InitializeMechanism()
    {
        inner.gameObject.SetActive(true);
        outer.gameObject.SetActive(true);

        moduleScriptReference.blackHoleBombPresent = true;

        MechanismLog(true, "Initialization Complete. Be careful.");
        return new KMSelectable[0];
    }

    void Update()
    {
        inner.transform.localEulerAngles = new Vector3(
            innerRotationAmplitudes.x * Mathf.Cos(Time.time * innerRotationFrequencies.x),
            innerRotationAmplitudes.y * Mathf.Cos(Time.time * innerRotationFrequencies.y),
            innerRotationAmplitudes.z * Mathf.Cos(Time.time * innerRotationFrequencies.z));

        outer.transform.localEulerAngles = new Vector3(
            outerRotationAmplitudes.x * Mathf.Sin(Time.time * outerRotationFrequencies.x),
            outerRotationAmplitudes.y * Mathf.Sin(Time.time * outerRotationFrequencies.y),
            outerRotationAmplitudes.z * Mathf.Sin(Time.time * outerRotationFrequencies.z));

        inner.transform.localScale = Vector3.one * Mathf.Lerp(innerScaleData.y, innerScaleData.z, Mathf.Cos(Time.time * innerScaleData.x));
        outer.transform.localScale = Vector3.one * Mathf.Lerp(outerScaleData.y, outerScaleData.z, Mathf.Sin(Time.time * outerScaleData.x));
    }

}
