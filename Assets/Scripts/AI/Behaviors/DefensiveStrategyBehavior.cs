using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefensiveStrategyBehavior : UtilityBehavior
{
    public override void Start()
    {

    }

    public override void Reset()
    {

    }

    public override void UpdateBehavior()
    {

        if (strategyManager.StrategyState != StrategyBehavior.EDefensive)
            return;
        strategyManager.StrategyState = StrategyBehavior.EDefensive;
    }

    public override void Trigger()
    {

    }
}
