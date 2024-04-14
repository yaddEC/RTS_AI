using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class ScoutBehavior : UtilityBehavior
{
    public Vector3 currentDestination = Vector3.zero;
    public bool destinationReached = true;
    float mapSeenThreshold = 80f;
    float initialScoutingRadius = 70.0f;
    Vector3 lastPos;
    int lastPosCounter;
    float currentScoutingRadius;
    MapCoverageConsideration mapCoverageConsideration;
    Unit unit;

    public override void Start()
    {
        currentScoutingRadius = initialScoutingRadius;
        unit = GetComponent<Unit>();
        mapCoverageConsideration = gameObject.AddComponent<MapCoverageConsideration>();
        Considerations.Add(mapCoverageConsideration);
        lastPos = Vector3.zero;

    }
    public override void Reset()
    {
        if (lastPos == unit.transform.position)
            destinationReached = true;

    }

    public override void UpdateBehavior()
    {
        PerformScouting();
    }

    private void PerformScouting()
    {
        lastPos = unit.transform.position;
        if (destinationReached)
        {
            if (CurrentStateManager.GetMapSeenPercent() < mapSeenThreshold)
            {
                if (!ExploreMap())
                    currentScoutingRadius +=20;
                else
                    currentScoutingRadius = initialScoutingRadius;
               
                if (currentScoutingRadius > 500)
                    currentScoutingRadius = initialScoutingRadius;
            }
            else
            {
                VisitKnownTargets();
            }
        }
        else
        {
            IsDestinationReached();
        }
    }

    private void IsDestinationReached()
    {
        if (Vector3.Distance(transform.position, currentDestination) < 10.0f)
        {
            destinationReached = true;
        }
    }

    private void SetNewDestination(Vector3 destination)
    {
        unit.SetTargetPos(destination);
        currentDestination = destination;
        destinationReached = false;
    }

    private bool ExploreMap()
    {
        Vector3 currentPos = transform.position;
        List<Vector3> possibleTargets = new List<Vector3>();

        for (int i = 0; i < 4; i++)
        {
            Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * currentScoutingRadius;
            randomDirection += currentPos;
            randomDirection = new Vector3(randomDirection.x, currentPos.y, randomDirection.z);
            if (!CurrentStateManager.WasVisible(new Vector2(randomDirection.x, randomDirection.z)) && CurrentStateManager.IsPositionWalkable(randomDirection))
            {
                possibleTargets.Add(randomDirection);
            }
        }

        if (possibleTargets.Count > 0)
        {
            Vector3 targetPos = possibleTargets[UnityEngine.Random.Range(0, possibleTargets.Count)];
            SetNewDestination(targetPos);
            return true; 
        }
        return false; 
    }

    private void VisitKnownTargets()
    {
        List<Vector3> knownTargets = new List<Vector3>();

        knownTargets.AddRange(CurrentStateManager.Instance.visiblePlayerFactory.Select(f => f.transform.position));
        knownTargets.AddRange(CurrentStateManager.Instance.visiblePlayerTower.Select(t => t.transform.position));

        if (knownTargets.Count > 0)
        {
            Vector3 nextTarget = knownTargets[UnityEngine.Random.Range(0, knownTargets.Count)];
            SetNewDestination(nextTarget);
        }
    }
}
