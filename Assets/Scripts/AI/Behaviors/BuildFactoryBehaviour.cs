using System.Collections;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

public class BuildFactoryBehaviour : UtilityBehavior
{
    AIController controller;
    bool craftingHeavyFactory = true;
    TargetBuilding building;
    CheckEnemiesFactoriesConsideration checkEnemiesFactoriesConsideration;
    CraftDelayConsideration delayConsideration;
    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
        controller = GameServices.GetControllerByTeam(ETeam.Red) as AIController;
        checkEnemiesFactoriesConsideration = gameObject.AddComponent<CheckEnemiesFactoriesConsideration>();
        delayConsideration = gameObject.AddComponent<CraftDelayConsideration>();
        delayConsideration.delayTime = 30.0f;
        Considerations.Add(delayConsideration);
        Considerations.Add(checkEnemiesFactoriesConsideration);
    }

    // Update is called once per frame
    public override void  UpdateBehavior()
    {
        if (delayConsideration.startTimer)
        {
            return;
        }
        if (!building)
        {
            building = SelectTargetBuilding();
            if (building == null)
                return;
            controller.SelectedFactory = controller.GetFactoryList[Random.Range(0, controller.GetFactoryList.Count - 1)];
        }

        Vector3 randomDir = Random.insideUnitSphere * Random.Range(10, 25);
        randomDir.y = 0;
        randomDir += building.transform.position;
        if (controller.RequestFactoryBuild(craftingHeavyFactory ? 1 : 0, randomDir))
        {
            delayConsideration.startTimer = true;
            craftingHeavyFactory = !craftingHeavyFactory;
            building = null;
        }
    }

    private TargetBuilding SelectTargetBuilding()
    {
        foreach (TargetBuilding building in CurrentStateManager.Instance.aiTower)
        {
            InfluenceNode node = InfluenceMap.Instance.GetNode(building.transform.position) as InfluenceNode;
            if (node.value >= building.GetInfluence-1 && node.value < 3)
            {
                return building;
            }
        }
        return null;
    }

}
