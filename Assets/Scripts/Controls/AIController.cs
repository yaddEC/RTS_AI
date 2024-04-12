using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public sealed class AIController : UnitController
{


    public float spawnInterval = 10f; 
    public int trooperMenuIndex = 0;
    [SerializeField] StrategyManager strategyManager;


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
        strategyManager.Update(this);
        base.Update();
    }






}
