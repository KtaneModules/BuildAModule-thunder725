#pragma warning disable IDE0044
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BamMechanism : MonoBehaviour
{

    protected BuildAModule moduleScriptReference;
    public string mechanismName;
    public EMechanism mechanismType;

    /// <summary>
    /// All Mechanisms have a miniature version shown in the Party Box. This is the Prefab that is spawned in their place
    /// </summary>
    public GameObject partyBoxPrefab;

	/// <summary>
    /// Dictionary to store the Button Pressed Coroutines, to avoid overlapping
    /// </summary>
    protected Dictionary<Transform, Coroutine> buttonMovementDictionary = new Dictionary<Transform, Coroutine>();

    void Awake()
    {
        // Get reference to Build-A-Module script
        moduleScriptReference = gameObject.GetComponentInParent<BuildAModule>();
    }

    /// <summary>
    /// At the very start, to hide and disable the Mechanism
    /// </summary>
    abstract public void HideSelf();

    /// <summary>
    /// Called when a Mechanism is selected by the player and summoned, before the casing rises up.
    /// Returns all KMSelectables that must be attached to the module to function.
    /// </summary>
    abstract public KMSelectable[] InitializeMechanism();



    protected void MechanismLog(bool LogInLfa, string message, params object[] args)
    {
        moduleScriptReference.ModuleLog(LogInLfa, "=" + mechanismName + "= " + message, args);
    }

    public virtual void RuleSeedGotSelected()
    { }

    public virtual void ReceiveModuleSolve()
    { }



    protected enum Axis { X, Y, Z };
    // Many interactions use Buttons that need to be moved inwards; to remove copied code let's do this in the parent class!
    protected void StartButtonInteractionFeedback(Transform button, Axis axis, float downmost, float upmost, float duration)
	{
        // Avoid Coroutine Overlapping
        if (buttonMovementDictionary.ContainsKey(button))
		{
            StopCoroutine(buttonMovementDictionary[button]);
        }
		buttonMovementDictionary[button] = StartCoroutine(ButtonInteractionCoroutine(button, axis, downmost, upmost, duration));       
    }

	IEnumerator ButtonInteractionCoroutine(Transform button, Axis axis, float downmost, float upmost, float duration)
	{
        Vector3 _downmostPosition = button.localPosition;
        Vector3 _upmostPosition = _downmostPosition;

		switch (axis)
		{
			case Axis.X:
                _downmostPosition.x = downmost;
                _upmostPosition.x = upmost;
                break;
			
			case Axis.Y:
				_downmostPosition.y = downmost;
                _upmostPosition.y = upmost;
                break;

			case Axis.Z:
				_downmostPosition.z = downmost;
                _upmostPosition.z = upmost;
                break;
        }

        float timer = 0;
		while (timer < duration)
		{
            timer += Time.deltaTime;
            button.localPosition = Vector3.Lerp(_downmostPosition, _upmostPosition, Mathf.InverseLerp(0, duration, timer));
            yield return new WaitForEndOfFrame();
        }

        button.localPosition = _upmostPosition;
    }


    protected void PlaySoundAndForget(AudioClip soundToPlay)
    {
        moduleScriptReference.PlaySoundAndForget(soundToPlay);
    }

}
