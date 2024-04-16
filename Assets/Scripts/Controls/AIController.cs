using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public sealed class AIController : UnitController
{


    public float spawnInterval = 10f; 
    public int trooperMenuIndex = 0;
    
    public StrategyManager strategyManager;

    public TacticManager tacticManager;
 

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
       // strategyManager.UpdateStrategy(this);
        base.Update();
        tacticManager.UpdateTacticManager();
    }

    #endregion

}