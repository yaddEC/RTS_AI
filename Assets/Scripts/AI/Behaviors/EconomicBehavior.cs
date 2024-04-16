using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EconomicBehavior : UtilityBehavior
{
    EconomicFallbackConsideration fallbackConsideration;
    StrategyManager strategyManager;
    public override void Start()
    {

        fallbackConsideration = gameObject.AddComponent<EconomicFallbackConsideration>();

        Considerations.Add(fallbackConsideration);

        strategyManager = GetComponent<StrategyManager>();

    }

    public override void Reset()
    {

    }

    public override void UpdateBehavior()
    {

        if (strategyManager.StrategyState == StrategyBehavior.EEconomic)
            return;
        strategyManager.StrategyState = StrategyBehavior.EEconomic;
    }

    public override void Trigger()
    {

    }
}
