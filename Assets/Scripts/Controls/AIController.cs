using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// $$$ TO DO :)

public sealed class AIController : UnitController
{
    int ScoutingNeeds = 0;
    UtilityBehavior scoutingNeedSetter;
    #region MonoBehaviour methods

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    void ScoutingNeedCalculator()
    {
        int sneed= 0;

        if (CurrentStateManager.isEarlyGame())
            sneed = 3;
        else if (CurrentStateManager.isMidGame())
            sneed = 2;
        else if (CurrentStateManager.isLateGame())
            sneed = 1;


    }

    #endregion



}
