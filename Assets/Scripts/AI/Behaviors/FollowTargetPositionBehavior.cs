using UnityEngine;
using UnityEngine.AI;

public class FollowTargetPositionBehavior : UtilityBehavior
{
    private Unit unit;
    private IsFarToSquadTargetPositionConsideration isFarToSquadTargetPosition;

    public Vector3 Position;

    public override void Start()
    {
        base.Start();
        unit = GetComponent<Unit>();

        isFarToSquadTargetPosition = gameObject.AddComponent<IsFarToSquadTargetPositionConsideration>();
        isFarToSquadTargetPosition.unit = unit;

        Considerations.Add(isFarToSquadTargetPosition);
    }

    public override void UpdateBehavior()
    {
        if (unit.currentSquad != null && unit.squadFormationPos.HasValue)
        {
            unit.SetTargetPos(unit.squadFormationPos.Value);
        }
    }
}
