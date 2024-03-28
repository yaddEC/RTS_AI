using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurrentStateManager : MonoBehaviour
{
    [SerializeField]
    private FogOfWarSystem FOWSystem;

    float GameDuration;
    public int ExistingTower;
    int AvailableTower;
    float BaseHP;

    int aiUnitTotalCount;
    int aiLightUnitCount;
    int aiHeavyUnitCount;

    int estimated_playerUnitTotalCount;
    int estimated_playerLightUnitCount;
    int estimated_playerHeavyUnitCount;

    float aiTotalDPS;
    float estimated_playerTotalDPS;

    int aiBuildingCount;
    int playerBuildingCount;

    int aiControlledTowerCount;
    int estimated_playerControlledTowerCount;

    int controlPoints;

    public static CurrentStateManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Optionnel, si vous souhaitez conserver l'instance entre les scènes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ExistingTower = 0;
    }


    void Update()
    {
        UpdateUnitVisibility();
        UpdateBuildingVisibility();
        UpdateFactoriesVisibility();
    }

    public static void NewTowerDiscovered()
    {
        Instance.ExistingTower++;
        Debug.Log(Instance.ExistingTower);
    }

    private void UpdateUnitVisibility()
    {


        foreach (Unit unit in GameServices.GetControllerByTeam(ETeam.Red).UnitList)
        {

            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, unit.Visibility.Position))
            {
               
                if (!unit.IsDiscovered )
                    unit.OnDiscoveredEvent?.Invoke();
            }
            else
            {
                //todo
            }
        }
    }

    private void UpdateBuildingVisibility()
    {
        foreach (TargetBuilding building in GameServices.GetTargetBuildings())
        {

            if (FOWSystem.WasVisible(1 << (int)ETeam.Red, building.Visibility.Position))
            {
                
                if (!building.IsDiscovered )
                    building.Discover();
            }
            else
            {
               //todo
            }
        }
    }

    private void UpdateFactoriesVisibility()
    {
        foreach (Factory factory in GameServices.GetControllerByTeam(ETeam.Red).GetFactoryList)
        {
            factory.Visibility?.SetVisible(true);
        }

        foreach (Factory factory in GameServices.GetControllerByTeam(ETeam.Red).GetFactoryList)
        {
            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, factory.Visibility.Position))
            {
                
                if (!factory.IsDiscovered)
                    factory.OnDiscoveredEvent?.Invoke();
            }
            else
            {
            }

            if (FOWSystem.WasVisible(1 << (int)ETeam.Red, factory.Visibility.Position))
            {
                //todo
            }
            else
            {
                //false, todo
            }
        }
    }
}
