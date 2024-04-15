using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public sealed class AIController : UnitController
{


    public float spawnInterval = 10f; 
    public int trooperMenuIndex = 0;
    [SerializeField] StrategyManager strategyManager;

    [SerializeField]
    TacticManager tacticManager;
 
    bool tacticIsInit;

    #region MonoBehaviour methods

    protected override void Awake()
    {
        base.Awake();
        tacticIsInit = false;
    }

    protected override void Start()
    {
        base.Start();
        tacticManager = gameObject.AddComponent<TacticManager>();
        tacticManager.SetController(this);


    }




    protected override void Update()
    {
        //NOTE(o.luanda):calling this function causes errors !!
        strategyManager.UpdateStrategy(this);
        base.Update();
        if (!tacticIsInit)
        {
            tacticIsInit = true;
            tacticManager.Init(this);
        }
        tacticManager.UpdateTacticManager();
    }

    #endregion

}