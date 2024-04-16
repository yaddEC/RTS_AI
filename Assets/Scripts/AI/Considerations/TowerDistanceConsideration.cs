using Newtonsoft.Json.Linq;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;

public class TowerDistanceConsideration :MonoBehaviour, IConsideration
{
    public TargetBuilding tower;
    public Unit unit;
    public float value;



    public float EvaluateRank()
    {
        return 1;
    }

    public float EvaluateBonus()
    {

        tower = FindNearestVisibleAndAvailableTower();
        if (tower == null)
        {
            value = 0;
            return 0;
        }

        if (unit.IsCapturing() && tower.GetTeam() != ETeam.Red)
        {
            value = 10;
            return value;
        }

        float distance = Vector3.Distance(unit.transform.position, tower.transform.position);
        value = Mathf.Exp(-distance / 50);
        return value;
    }

    public float EvaluateMultiplier()
    {
        return 1;
    }

    private TargetBuilding FindNearestVisibleAndAvailableTower()
    {
        float minDistance = float.MaxValue;
        TargetBuilding nearestTower = null;

        foreach (TargetBuilding tower in CurrentStateManager.Instance.visiblePlayerTower)
        {
            InfluenceNode node = InfluenceMap.Instance.GetNode(tower.transform.position) as InfluenceNode;
            if (tower.GetTeam() != unit.GetTeam() && node.value<= tower.Influence)
            {
                float distance = Vector3.Distance(transform.position, tower.transform.position);
                if (distance < minDistance)
                {
                    nearestTower = tower;
                    minDistance = distance;
                }
            }
        }

        foreach (TargetBuilding tower in CurrentStateManager.Instance.AvailableTowers)
        {
            InfluenceNode node = InfluenceMap.Instance.GetNode(tower.transform.position) as InfluenceNode;
            if (tower.GetTeam() != unit.GetTeam() && node.value <= tower.Influence) 
            {
                float distance = Vector3.Distance(transform.position, tower.transform.position);
                if (distance < minDistance)
                {
                    nearestTower = tower;
                    minDistance = distance;
                }
            }
        }

        return nearestTower;
    }
}
