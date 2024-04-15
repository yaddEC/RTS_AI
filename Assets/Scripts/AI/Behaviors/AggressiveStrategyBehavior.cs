using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AggressiveStrategyBehavior : UtilityBehavior
{

    public override void Start()
    {


    }

    public override void Reset()
    {

    }

    public override void UpdateBehavior()
    {
        if (strategyManager.StrategyState != StrategyBehavior.EAgressive)
            return;
        strategyManager.StrategyState = StrategyBehavior.EAgressive;
    }

    public override void Trigger()
    {

    }
}
