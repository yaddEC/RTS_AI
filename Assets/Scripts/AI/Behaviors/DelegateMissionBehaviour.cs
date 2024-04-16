using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelegateMissionBehaviour : UtilityBehavior
{
    List<Squad> squads;
    AIController controller;
    DelegateMissionConsideration delegateMission;
    public override void Start()
    {
        base.Start();
        controller = GameServices.GetControllerByTeam(ETeam.Red) as AIController;
        squads = controller.tacticManager.squads;
        delegateMission = gameObject.AddComponent<DelegateMissionConsideration>();
        Considerations.Add(delegateMission);
    }


    public override void UpdateBehavior()
    {
        if (squads.Count <= 0)
            return;

        Squad squad = SelectSquad();
        if (!squad)
            return;
        Vector3? objectifPos;
        switch (controller.strategyManager.StrategyState)
        {
            case StrategyBehavior.EDefensive:
                squad.currentApproach = ApproachType.DEFEND;
                objectifPos = SelectBiggestThreat();
                controller.tacticManager.targetPos[squad.squadID] = objectifPos;
                squad.SetTargetPos(objectifPos);
                if (objectifPos != null)
                {
                    squad.timer = 60.0f;
                    squad.hasMission = true;
                }
                break;

            case StrategyBehavior.EAgressive:
                squad.currentApproach = ApproachType.ATTACK;
                objectifPos = SelectFactory();
                controller.tacticManager.targetPos[squad.squadID] = objectifPos;
                squad.SetTargetPos(objectifPos);
                if (objectifPos != null)
                {
                    squad.timer = 60.0f;
                    squad.hasMission = true;
                }
    
                break ;

            case StrategyBehavior.EEconomic:
                squad.currentApproach = (ApproachType)Random.Range(0, 1);
                if (squad.currentApproach == ApproachType.ATTACK)
                {
                    objectifPos = SelectTargetBuilding();
                }
                else
                {
                    objectifPos = SelectBiggestThreat();
                }
                controller.tacticManager.targetPos[squad.squadID] = objectifPos;
                squad.SetTargetPos(objectifPos);
                if (objectifPos != null)
                {
                    squad.timer = 60.0f;
                    squad.hasMission = true;
                }
                break;
        }

    }
    public void SetSquads(List<Squad> tacticSquads)
    {
        for (int i = 0; i < tacticSquads.Count; ++i) 
        {
            squads.Add(tacticSquads[i]);
        }
    }

    private Squad SelectSquad()
    {
        foreach (Squad squad in squads)
        {
            if (!squad.hasMission)
            {
                return squad;
            }
        }
        return null;
    }

    private Vector3? SelectTargetBuilding()
    {
        if (CurrentStateManager.Instance.visiblePlayerTower.Count <= 0)
            return null;

        float minInfluenceValue = float.MaxValue;
        Vector3? finalPos = null;
        foreach(TargetBuilding building in CurrentStateManager.Instance.visiblePlayerTower)
        {
            if (!controller.tacticManager.targetPos.Contains(building.transform.position) || Random.Range(0, 2) == 1 ? true : false)
            {
                InfluenceNode node = InfluenceMap.Instance.GetNode(building.transform.position) as InfluenceNode;
                if (node.value < minInfluenceValue)
                {
                    minInfluenceValue = node.value;
                    finalPos = building.transform.position;
                }
            }
        }
        return finalPos;
    }

    private Vector3? SelectFactory()
    {
        if (CurrentStateManager.Instance.visiblePlayerFactory.Count <= 0)
            return null;

        float minInfluenceValue = float.MaxValue;
        Vector3? finalPos = null;
        foreach (Factory factory in CurrentStateManager.Instance.visiblePlayerFactory)
        {
            if (!controller.tacticManager.targetPos.Contains(factory.transform.position) || Random.Range(0, 2) == 1 ? true : false)
            {
                InfluenceNode node = InfluenceMap.Instance.GetNode(factory.transform.position) as InfluenceNode;
                if (node.value < minInfluenceValue)
                {
                    minInfluenceValue = node.value;
                    finalPos = factory.transform.position;
                }
            }
        }
        return finalPos;
    }

    private Vector3? SelectBiggestThreat()
    {
        if (CurrentStateManager.Instance.AIFactories.Count <= 0)
            return null;

        float maxInfluenceValue = float.MinValue;
        Vector3? finalPos = null;
        foreach (Factory factory in CurrentStateManager.Instance.AIFactories)
        {
            if (!controller.tacticManager.targetPos.Contains(factory.transform.position) || Random.Range(0, 2) == 1 ? true : false)
            {
                if (factory.ThreatLevel() > maxInfluenceValue)
                {
                    maxInfluenceValue = factory.ThreatLevel();
                    finalPos = factory.transform.position;
                }
            }
        }

        return finalPos;
    }
}
