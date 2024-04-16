using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefensiveBehavior : UtilityBehavior
{
    IsEarlyGameConsideration isEarlyGameConsideration ;
    IsThreatenedConsideration isThreatenedConsideration ;
    public override void Start()
    {
        isEarlyGameConsideration = gameObject.AddComponent<IsEarlyGameConsideration>();
        isThreatenedConsideration = gameObject.AddComponent<IsThreatenedConsideration>();

        Considerations.Add(isEarlyGameConsideration);
        Considerations.Add(isThreatenedConsideration);
    }

    public override void Reset()
    {

    }

    public override void UpdateBehavior()
    {

        if (strategyManager.StrategyState == StrategyBehavior.EDefensive)
            return;
        strategyManager.StrategyState = StrategyBehavior.EDefensive;
    }

    public override void Trigger()
    {

    }
}
