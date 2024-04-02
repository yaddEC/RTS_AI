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

    [SerializeField]
    List<Unit> visibleUnit;
    [SerializeField]
    List<Factory> visibleFactory;
    [SerializeField]
    List<TargetBuilding> visibleTower;

    public static CurrentStateManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            visibleUnit = new List<Unit>();
            visibleFactory = new List<Factory>();
            visibleTower = new List<TargetBuilding>();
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
                visibleUnit.Add(unit);
                if (!unit.IsDiscovered )
                    unit.OnDiscoveredEvent?.Invoke();
            }
            else
            {
               visibleUnit.Remove(unit);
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
                {
                   building.Discover();
                   visibleTower.Add(building);
                }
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
            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, factory.Visibility.Position))
            {
                
                if (!factory.IsDiscovered)
                {
                    visibleFactory.Add(factory);
                    factory.OnDiscoveredEvent?.Invoke();
                }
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
