using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CreateUnitBehaviour : UtilityBehavior
{
    Factory currentFactory;
    [SerializeField]
    EntityType spawnType = EntityType.Light;
    AIController controller;
    DPSConsideration DPSConsideration;
    int validePoint;
    public override void Start()
    {
        controller = FindObjectOfType<AIController>();
        DPSConsideration = gameObject.AddComponent<DPSConsideration>();
        Considerations.Add(DPSConsideration);
    }

    public override void UpdateBehavior()
    {
        if (controller == null) 
            return;
        validePoint = controller.GetStartingPoints + controller.CapturedTargets - controller.TotalBuildPoints;
        if (validePoint <= 0) 
            return;

        ChooseUnit();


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

    void ChooseUnit()
    {
        if (CurrentStateManager.Instance.aiLightUnitCount <= CurrentStateManager.Instance.estimated_playerLightUnitCount)
            spawnType = EntityType.Light;
        else if (CurrentStateManager.Instance.aiHeavyUnitCount <= CurrentStateManager.Instance.estimated_playerHeavyUnitCount)
            spawnType = EntityType.Heavy;
        else
            spawnType = EntityType.None;
        Debug.LogError(CurrentStateManager.Instance.estimated_playerLightUnitCount);
    }

    void SpawnUnit()
    {
        int unitID = 0;

        if (spawnType == EntityType.None)
            return;
        else if (spawnType == EntityType.Light)
        {
            if (validePoint >= 3)
                unitID = Random.Range(0, 2);
            else
                unitID = Random.Range(0, validePoint - 1);
        }
        else if (spawnType == EntityType.Heavy)
        {
            if (validePoint >= 5)
                unitID = Random.Range(3, 5);
            else
                unitID = 3;
        }
        if (currentFactory)
            currentFactory.RequestUnitBuild(unitID);

        spawnType = EntityType.None;
        currentFactory = null;
    }

 
}
