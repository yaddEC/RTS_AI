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
    CheckNoFactoriesConsideration checkEnemiesFactoriesConsideration;
    CraftDelayConsideration delayConsideration;
    int validePoint;
    public override void Start()
    {
        controller = FindObjectOfType<AIController>();
        DPSConsideration = gameObject.AddComponent<DPSConsideration>();
        checkEnemiesFactoriesConsideration = gameObject.AddComponent<CheckNoFactoriesConsideration>();
        delayConsideration = gameObject.AddComponent<CraftDelayConsideration>();
        delayConsideration.delayTime = 3.0f;
        Considerations.Add(DPSConsideration);
        Considerations.Add(checkEnemiesFactoriesConsideration);
        Considerations.Add(delayConsideration);
    }

    public override void UpdateBehavior()
    {
        if (delayConsideration.startTimer)
            return;
        if (controller == null) 
            return;
        validePoint = controller.TotalBuildPoints;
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
        if (CurrentStateManager.Instance.aiHeavyUnitCount <  CurrentStateManager.Instance.estimated_playerHeavyUnitCount)
            spawnType = EntityType.Heavy;
        else 
            spawnType = EntityType.Light;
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
            delayConsideration.delayTime = 3.0f;
        }
        else if (spawnType == EntityType.Heavy)
        {
            if (validePoint >= 5)
            {
                unitID = Random.Range(3, 5);
                delayConsideration.delayTime = 15.0f;
            }
            else
            {
                unitID = 3;
                delayConsideration.delayTime = 5.0f;
            }
        }
        if (currentFactory.RequestUnitBuild(unitID))
        {
            delayConsideration.startTimer = true;
            spawnType = EntityType.None;
            currentFactory = null;
        }
    }

 
}
