using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AggressiveBehavior : UtilityBehavior
{
    IsEarlyGameConsideration isEarlyGameConsideration;
    DPSConsideration dpsConsideration;

    public override void Start()
    {
        isEarlyGameConsideration = gameObject.AddComponent<IsEarlyGameConsideration>();
        dpsConsideration = gameObject.AddComponent<DPSConsideration>();

        Considerations.Add(isEarlyGameConsideration);
        Considerations.Add(dpsConsideration);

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
