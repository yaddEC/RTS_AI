using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoldBehavior : UtilityBehavior
{
    private Unit unit;
    IsApproachDefenseConsideration isApproachDefense;
    IsNearToSquadTargetPositionConsideration isNearToSquadTargetPosition;
    NoEnemyInRangeConsideration noEnemyInRange;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();

        isApproachDefense = gameObject.AddComponent<IsApproachDefenseConsideration>();
        isNearToSquadTargetPosition = gameObject.AddComponent<IsNearToSquadTargetPositionConsideration>();
        noEnemyInRange = gameObject.AddComponent<NoEnemyInRangeConsideration>();

        isApproachDefense.unit = unit;
        isNearToSquadTargetPosition.unit = unit;
        noEnemyInRange.unit = unit;

        Considerations.Add(isApproachDefense);
        Considerations.Add(isNearToSquadTargetPosition);
        Considerations.Add(noEnemyInRange);
    }


    void Update()
    {
        
    }
}
