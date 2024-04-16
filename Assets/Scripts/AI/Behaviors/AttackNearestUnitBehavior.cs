using UnityEngine;
using System.Collections.Generic;

public class AttackNearestUnitBehavior : UtilityBehavior
{
    public Unit unit;
    IsNearToSquadTargetPositionConsideration isNearToSquadTargetPosition;
    IsApproachAttackOrDefenseConsideration isApproachAttackOrDefense;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();

        isApproachAttackOrDefense = gameObject.AddComponent<IsApproachAttackOrDefenseConsideration>();
        isNearToSquadTargetPosition = gameObject.AddComponent<IsNearToSquadTargetPositionConsideration>();

        isNearToSquadTargetPosition.unit = unit;
        isApproachAttackOrDefense.unit = unit;


        Considerations.Add(isApproachAttackOrDefense);
        Considerations.Add(isNearToSquadTargetPosition);
    }

    public override void UpdateBehavior()
    {
        Unit nearestEnemy = FindNearestEnemy();
        if (nearestEnemy == null) { return; }
        if ( unit.CanAttack(nearestEnemy))
            unit.SetAttackTarget(nearestEnemy);
        else 
            unit.SetTargetPos(nearestEnemy.transform.position);

    }

    private Unit FindNearestEnemy()
    {
        float minDistance = float.MaxValue;
        Unit nearestEnemy = null;

        foreach (var enemy in CurrentStateManager.Instance.PlayerUnits) 
        {
            if (enemy.GetTeam() != unit.GetTeam() && unit != null)
            {
                float distance = Vector3.Distance(unit.transform.position, enemy.transform.position);
                if (distance < minDistance && distance <= unit.GetUnitData.AttackDistanceMax)
                {
                    minDistance = distance;
                    nearestEnemy = enemy;
                }
            }
        }

        return nearestEnemy;
    }
}
