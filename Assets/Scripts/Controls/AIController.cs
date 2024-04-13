using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// $$$ TO DO :)

public sealed class AIController : UnitController
{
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
        tacticManager = new TacticManager(this);
        tacticManager.SetController(this);
    }

    protected override void Update()
    {
        base.Update();
        if (!tacticIsInit)
        {
            tacticIsInit = true;
            tacticManager.Init(this);
        }
        tacticManager.Update();
    }


    #endregion



}
