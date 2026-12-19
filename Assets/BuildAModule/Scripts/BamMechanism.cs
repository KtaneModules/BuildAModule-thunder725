using UnityEngine;

public abstract class BamMechanism : MonoBehaviour {

	protected BuildAModule moduleScriptReference;
	public string mechanismName;
	public EMechanism mechanismType;

	/// <summary>
	/// All Mechanisms have a miniature version shown in the Party Box. This is the Prefab that is spawned in their place
	/// </summary>
	public GameObject partyBoxPrefab;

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
		moduleScriptReference.ModuleLog(LogInLfa, "="+ mechanismName +"= " + message, args);
	}

	public virtual void RuleSeedGotSelected()
	{ }

	public virtual void ReceiveModuleSolve()
	{ }
}
