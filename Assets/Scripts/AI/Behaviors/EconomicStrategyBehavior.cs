using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EconomicStrategyBehavior : UtilityBehavior
{
    public override void Start()
    {

    }

    public override void Reset()
    {

    }

    public override void UpdateBehavior()
    {

        if (strategyManager.StrategyState != StrategyBehavior.EEconomic)
            return;
        strategyManager.StrategyState = StrategyBehavior.EEconomic;
    }

    public override void Trigger()
    {

    }
}
