using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CreateUnitBehaviour : UtilityBehavior
{
    Factory currentFactory;
    EntityType spawnType = EntityType.Light;
    AIController controller;
    public override void Start()
    {
        controller = FindObjectOfType<AIController>();
    }

    public override void UpdateBehavior()
    {
        if (controller == null) 
            return;
        int validePoint = controller.GetStartingPoints + controller.CapturedTargets - controller.TotalBuildPoints;
        // chosir quelle type d'unite a faire spawn
        if (validePoint <= 0) 
            return;

        if (currentFactory == null) 
            SetFactory();
        
        if(currentFactory)
        {
            SpawnUnit();
        }
    }

    void SetFactory()
    {
        foreach (Factory factory in CurrentStateManager.Instance.AIFactories)
        {
            if (spawnType == factory.GetFactoryData.EntityType && factory.GetBuildingQueue.Count < factory.MaxBuildingQueueSize)
            {
                currentFactory = factory;
                break;
            }
        }
    }

    void SpawnUnit()
    {
        currentFactory.RequestUnitBuild(0);
    }

 
}
