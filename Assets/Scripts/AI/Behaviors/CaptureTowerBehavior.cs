using UnityEngine;

public class CaptureTowerBehavior : UtilityBehavior
{
    Unit unit;
    TowerDistanceConsideration towerDistanceConsideration;
    public bool destinationReached = true;
    public Vector3 currentDestination;


    public override void Start()
    {
        unit = GetComponent<Unit>();
        towerDistanceConsideration = gameObject.AddComponent<TowerDistanceConsideration>();
        towerDistanceConsideration.unit = unit;
        Considerations.Add(towerDistanceConsideration);

    }

    public override void UpdateBehavior()
    {
        if (unit.IsCapturing() && towerDistanceConsideration.tower.GetTeam()!=ETeam.Red) return;

        if (towerDistanceConsideration.tower != null && towerDistanceConsideration.tower.GetTeam() != unit.GetTeam())
        {
            if (destinationReached || currentDestination != (towerDistanceConsideration.tower.transform.position))
            {
                if (IsWithinCaptureDistance(towerDistanceConsideration.tower))
                {
                    unit.SetCaptureTarget(towerDistanceConsideration.tower);
                }
                else
                {
                    SetNewDestination(towerDistanceConsideration.tower.transform.position);
                }
            }
            else
            {
                IsDestinationReached(towerDistanceConsideration.tower.transform.position);
            }
        }
    }
    private bool IsWithinCaptureDistance(TargetBuilding tower)
    {
        return Vector3.Distance(unit.transform.position, tower.transform.position) < unit.GetUnitData.CaptureDistanceMax;
    }

    private void IsDestinationReached(Vector3 targetPosition)
    {
        if (Vector3.Distance(transform.position, targetPosition) < unit.GetUnitData.CaptureDistanceMax)
        {
            destinationReached = true;
        }
        else
        {
            destinationReached = false;
        }
    }

    private void SetNewDestination(Vector3 destination)
    {
        unit.SetTargetPos(destination);
        currentDestination = destination;
        destinationReached = false;
    }

}
