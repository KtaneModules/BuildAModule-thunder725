using KModkit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using Random = UnityEngine.Random;

public enum EOperator { Addition, Subtraction, Multiplication, DigitalRoot, XOR, Modulo, Power };
public enum EMechanism { Output, Input, Quirk };

public class BuildAModule : MonoBehaviour {

    // Bomb Data
    public KMBombModule thisModule;
    public KMRuleSeedable ruleseedManager;
    public KMAudio audioManager;
    public KMBombInfo bombInfo;
    public KMSelectable moduleSelectable;

    [HideInInspector] public string serialNumber;




    // Puzzle Data
    [HideInInspector] public int[] startingDigitSequence;
    [HideInInspector] public int[] finalDigitSequence;
    
    EOperator[][] operatorTable = new EOperator[9][]
    {
        new EOperator[3] { EOperator.Addition, EOperator.Subtraction, EOperator.Multiplication },
        new EOperator[3] { EOperator.DigitalRoot, EOperator.Subtraction, EOperator.Multiplication },
        new EOperator[3] { EOperator.Addition, EOperator.Multiplication, EOperator.Subtraction },
        new EOperator[3] { EOperator.Multiplication, EOperator.Subtraction, EOperator.Subtraction },
        new EOperator[3] { EOperator.DigitalRoot, EOperator.Addition, EOperator.Subtraction },
        new EOperator[3] { EOperator.Subtraction, EOperator.Addition, EOperator.Subtraction },
        new EOperator[3] { EOperator.Addition, EOperator.Multiplication, EOperator.DigitalRoot },
        new EOperator[3] { EOperator.Subtraction, EOperator.DigitalRoot, EOperator.Multiplication },
        new EOperator[3] { EOperator.Multiplication, EOperator.Multiplication, EOperator.Subtraction },
    };
    EOperator[] selectedOperators;




    // Mechanisms Data
    public List<BamOutput> availableOutputs;
    public List<BamInput> availableInputs;
    public List<BamQuirk> availableQuirks;

    BamOutput selectedOutput;
    BamInput selectedInput;
    BamQuirk selectedQuirk;

    /// <summary> Strikes insta-kill the bomb </summary>
    public bool blackHoleBombPresent;




    // Logging Data
    static int moduleIdCounter = 1;
    int moduleId;
    bool moduleSolved;


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Vanilla
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

#pragma warning disable IDE0051 // Remove unused private members
    void Awake()
    {
        // Hide all Mechanisms
        foreach (BamOutput o in availableOutputs)
        {
            o.HideSelf();
        }
        foreach (BamInput i in availableInputs)
        {
            i.HideSelf();
        }
        foreach (BamQuirk q in availableQuirks)
        {
            q.HideSelf();
        }
    }

    // Use this for initialization
    void Start()
    {
        moduleId = moduleIdCounter++;

        GenerateChecksumPuzzle();

        StartCoroutine(Delay(3f));
    }

    IEnumerator Delay(float delay)
    {
        yield return new WaitForSeconds(delay);

        selectedOutput = availableOutputs[0];
        selectedInput = availableInputs[0];
        selectedQuirk = availableQuirks[0];

        InitializeMechanisms();
    }

    void Update()
    {

    }
#pragma warning restore IDE0051 // Remove unused private members



    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Puzzle Generation
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    void GatherRuleSeed()
    {
        MonoRandom Rng = ruleseedManager.GetRNG();

        ModuleLog(true, "Using Ruleseed {0}", Rng.Seed);


        if (Rng.Seed == 1)
        {
            selectedOperators = new EOperator[4] { EOperator.Addition, EOperator.Subtraction, EOperator.Multiplication, EOperator.DigitalRoot };
            return;
        }

        // Operators Table
        selectedOperators = Rng.ShuffleFisherYates(new List<EOperator> { EOperator.Addition, EOperator.Subtraction, EOperator.Multiplication,
            EOperator.DigitalRoot, EOperator.XOR, EOperator.Modulo, EOperator.Power }).Take(4).ToArray();
        operatorTable = new EOperator[9][];

        ModuleLog(false, "The four Operators that can appear are {0}", selectedOperators.Join(", "));

        for (int i = 0; i < 9; i++)
        {
            operatorTable[i] = Rng.ShuffleFisherYates(new List<int>() { 0, 0, 1, 1, 2, 2, 3, 3 }).Take(3).Select(x => selectedOperators[x]).ToArray();
        }
        ModuleLog(false, "Operators Table is {0}", operatorTable.Select(x => x.Join(" ")).Join(" // "));
    }

    void GenerateChecksumPuzzle()
    {
        GatherRuleSeed();

        startingDigitSequence = new int[10];
        for (int i = 0; i < 10;  i++)
        {
            startingDigitSequence[i] = Random.Range(0, 10);
        }

        ModuleLog(true, "Starting Digit Sequence is {0}", startingDigitSequence.Join(""));

        serialNumber = bombInfo.GetSerialNumber();

        EOperator[] operatorsToApply = operatorTable[GetIndexInOperatorsTable()];
        ModuleLog(true, "Operators to apply are {0}", operatorsToApply.Join());

        int[] subsequentSequence = startingDigitSequence;
        for (int i = 0; i < 3; i ++)
        {
            subsequentSequence = ApplyOperatorToSequence(subsequentSequence, operatorsToApply[i]);
        }

        finalDigitSequence = subsequentSequence;
        ModuleLog(true, "Final Digit Sequence to submit is {0}", finalDigitSequence.Join(""));
    }

    int GetIndexInOperatorsTable()
    {
        int index = 0;

        // Second character is the row 012 (gets *3)
        char _c = serialNumber[1];
        if (BamExtensions.oddLetters.Contains(_c))
        {
            index = 3;
        }
        else if (BamExtensions.evenLetters.Contains(_c))
        {
            index = 6;
        }

        // First character is the column 012
        _c = serialNumber[0];
        if (BamExtensions.oddLetters.Contains(_c))
        {
            index += 1;
        }
        else if (BamExtensions.evenLetters.Contains(_c))
        {
            index += 2;
        }

        return index;
    }

    int[] ApplyOperatorToSequence(int[] initialSequence, EOperator _operator)
    {
        ModuleLog(true, "Applying the operator {0} to the sequence {1}", _operator, initialSequence.Join(""));
        int[] _return = new int[10];

        // Split the sequence into two subsequences
        int[] smallerDigits = new int[5];
        int[] biggerDigits = new int[5];

        for (int i = 0; i < 5; i ++)
        {
            if (initialSequence[2*i] >  initialSequence[2*i+1])
            {
                biggerDigits[i] = initialSequence[2*i];
                smallerDigits[i] = initialSequence[2*i+1];
            }
            else
            {
                smallerDigits[i] = initialSequence[2 * i];
                biggerDigits[i] = initialSequence[2 * i + 1];
            }
        }
        ModuleLog(true, "Split the sequence into the bigger {0} and the smaller {1} strings", biggerDigits.Join(""), smallerDigits.Join(""));


        // Do the math
        for (int i = 0; i < 5; i ++)
        {
            switch(_operator)
            {
                case EOperator.Addition:
                    _return[2 * i] = (biggerDigits[i] + smallerDigits[i])%10;
                    _return[2 * i + 1] = (biggerDigits[i] + smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.Subtraction:
                    _return[2 * i] = Mathf.Abs(biggerDigits[i] - smallerDigits[i])%10;
                    _return[2 * i + 1] = Mathf.Abs(biggerDigits[i] - smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.Multiplication:
                    _return[2 * i] = (biggerDigits[i] * smallerDigits[i])%10;
                    _return[2 * i + 1] = (biggerDigits[i] * smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.DigitalRoot:
                    _return[2 * i] = BamExtensions.DigitalRoot(biggerDigits[i] + smallerDigits[i]);
                    _return[2 * i + 1] = BamExtensions.DigitalRoot(biggerDigits[i] + smallerDigits[(i+1)%5]);
                    break;

                case EOperator.XOR:
                    _return[2 * i] = (biggerDigits[i] ^ smallerDigits[i])%10;
                    _return[2 * i + 1] = (biggerDigits[i] ^ smallerDigits[(i+1)%5])%10;
                    break;

                case EOperator.Modulo:
                    // x%0 => x     x%1 => 0
                    _return[2 * i] = BamExtensions.Modulo(biggerDigits[i], smallerDigits[i]);
                    _return[2 * i + 1] = BamExtensions.Modulo(biggerDigits[i], smallerDigits[(i+1)%5]);
                    break;

                case EOperator.Power:
                    _return[2 * i] = (int)Mathf.Pow(biggerDigits[i], smallerDigits[i])%10;
                    _return[2 * i + 1] = (int)Mathf.Pow(biggerDigits[i], smallerDigits[(i+1)%5])%10;
                    break;


            }
        }

        ModuleLog(true, "Resulting sequence is {0}", _return.Join(""));

        return _return;
    }



    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Mechanism Management
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    public void ReceiveDigitFromInput(int digit)
    {
        if (selectedQuirk.ModuleReceivedDigit())
        {

        }
        else
        {
            ModuleShouldStrike();
        }
    }


    void InitializeMechanisms()
    {
        List<KMSelectable> selectablesToAdd = new List<KMSelectable>();

        selectablesToAdd.AddRange(selectedOutput.InitializeMechanism());
        selectablesToAdd.AddRange(selectedInput.InitializeMechanism());
        selectablesToAdd.AddRange(selectedQuirk.InitializeMechanism());

        // Gather and attach their KMSelectables
        moduleSelectable.Children = selectablesToAdd.ToArray();

        foreach (KMSelectable selectable in moduleSelectable.Children)
        {
            selectable.Parent = moduleSelectable;
        }

        moduleSelectable.UpdateChildrenProperly();
    }


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Usual Module Business
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

    void ModuleShouldStrike()
    {
        ModuleLog(true, "!! Strike Delivered !!");

        if (blackHoleBombPresent)
        {
            ModuleLog(true, "The Black Hole Bomb Quirk is present, which turns every Strikes into bomb detonations.");
            DieByBlackHoleBomb();
            return;
        }
        thisModule.HandleStrike();
    }

    void DieByBlackHoleBomb()
    {
        // Code credit to Julie from the module CountingSheep
        // This is a shameful direct copy-paste of her work, I didn't do anything meaningful to it!
        try
        {
            var bomb = GetComponentInParent(ReflectionHelper.FindGameType("Bomb"));

            float elapsed = bomb
                .CallMethod<object>("GetTimer")
                .GetValue<float>("TimeElapsed");

            var recordManager = ReflectionHelper
                .FindGameType("Assets.Scripts.Records.RecordManager")
                .GetValue<object>("Instance");

            var strikes = recordManager
                .CallMethod<object>("GetCurrentRecord")
                .GetValue<Array>("Strikes");

            var strike = Activator.CreateInstance(ReflectionHelper.FindGameType("Assets.Scripts.Records.StrikeSource"));
            strike.SetValue("ComponentType", 16); // 16 = Mod
            strike.SetValue("InteractionType", 0); // 0 = PushButton
            strike.SetValue("Time", elapsed);
            strike.SetValue("ComponentName", thisModule.ModuleDisplayName);

            strikes.SetValue(strike, strikes.Length - 1);

            // 1 = ExplodedDueToStrikes
            recordManager.CallMethod("SetResult", 1, elapsed, ReflectionHelper.FindGameType("SceneManager").GetValue<object>("Instance").GetValue<object>("GameplayState").CallMethod<float>("GetElapsedRealTime"));

            bomb.CallMethod("Detonate");
        }
        catch (Exception e)
        {
            ModuleLog(true, "Failed to detonate the bomb: {0}", e);
            thisModule.HandleStrike();
        }
    }

    void ModuleShouldSolve()
    {
        ModuleLog(true, "Module Solved");
        moduleSolved = true;
        thisModule.HandlePass();
    }

    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Logging
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=


    public void ModuleLog(bool LogInLfa, string message, params object[] args)
    {
        if (LogInLfa)
        { Debug.LogFormat("[Build-A-Module #{0}] {1}", moduleId, string.Format(message, args)); }
        else
        { Debug.LogFormat("<Build-A-Module #{0}> {1}", moduleId, string.Format(message, args)); }
    }


    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
    //    Twitch Plays
    // =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

#pragma warning disable IDE0051 // Remove unused private members
    private readonly string TwitchHelpMessage = @"“!{0} EE” ";

    IEnumerator ProcessTwitchCommand(string command)
    {
        // Credit to Royal_Flu$h for this line 
        var commandParts = command.ToLowerInvariant().Split(new[] { ' ', ',', ';', '-' }, StringSplitOptions.RemoveEmptyEntries).ToList();

        if (commandParts.Count == 0)
        { }

        ModuleLog(false, "Received the command ''{0}''", command);

        yield break;
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        ModuleLog(true, "Received Twitch Plays Forced Solve");

        yield return null;
    }

#pragma warning restore IDE0051 // Remove unused private members

}
