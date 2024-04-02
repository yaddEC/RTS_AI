using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class CurrentStateManager : MonoBehaviour
{
    [SerializeField]
    private FogOfWarSystem FOWSystem;

    float GameDuration;
    public int ExistingTower;
    int AvailableTower;

    [SerializeField]
    int aiUnitTotalCount;
    [SerializeField]
    int aiLightUnitCount;
    [SerializeField]
    int aiHeavyUnitCount;

    [SerializeField]
    int estimated_playerUnitTotalCount;
    [SerializeField]
    int estimated_playerLightUnitCount;
    [SerializeField]
    int estimated_playerHeavyUnitCount;

    float aiTotalDPS;
    [SerializeField]
    float estimated_playerTotalDPS;

    int aiBuildingCount;
    int playerBuildingCount;

    int aiControlledTowerCount;
    [SerializeField]
    int estimated_playerControlledTowerCount;

    int controlPoints;

    [SerializeField]
    List<Unit> visiblePlayerUnit;
    [SerializeField]
    List<Factory> visiblePlayerFactory;
    [SerializeField]
    List<TargetBuilding> visiblePlayerTower;

    [SerializeField]
    List<Unit> aiUnit;
    [SerializeField]
    List<Factory> aiFactory;
    [SerializeField]
    List<TargetBuilding> aiPlayerTower;

    public static CurrentStateManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            visiblePlayerUnit = new List<Unit>();
            visiblePlayerFactory = new List<Factory>();
            visiblePlayerTower = new List<TargetBuilding>();
            Instance = this;
            estimated_playerTotalDPS = 0;
            estimated_playerLightUnitCount = 0;
            estimated_playerHeavyUnitCount = 0;
            estimated_playerControlledTowerCount = 0;
            estimated_playerUnitTotalCount = 0;
            aiUnitTotalCount = 0;
            aiLightUnitCount = 0;
            aiHeavyUnitCount = 0;

            DontDestroyOnLoad(gameObject);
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
    }

    public static void NewLUDiscovered(ETeam team)
    {
        switch (team)
        {
            case ETeam.Red:
                Instance.estimated_playerUnitTotalCount += 1;
                Instance.estimated_playerLightUnitCount += 1;
                break;

            case ETeam.Blue:
                Instance.aiUnitTotalCount += 1;
                Instance.aiLightUnitCount += 1;
                break;

        }

    }

    public static void NewHUDiscovered(ETeam team)
    {
        switch (team)
        {
            case ETeam.Red:
                Instance.estimated_playerUnitTotalCount += 1;
                Instance.estimated_playerLightUnitCount += 1;
                break;

            case ETeam.Blue:
                Instance.aiUnitTotalCount += 1;
                Instance.aiHeavyUnitCount += 1;
                break;

        }

    }

    public static void addPlayerDPS(int DPS, ETeam team)
    {
        switch(team)
        {
            case ETeam.Red:
                 Instance.aiTotalDPS += DPS;
            break;
            
            case ETeam.Blue:
                Instance.estimated_playerTotalDPS += DPS;
            break;

        }

    }
    private void UpdateUnitVisibility()
    {
        List<Unit> allUnits = GameServices.GetControllerByTeam(ETeam.Blue).UnitList;
        allUnits.AddRange(GameServices.GetControllerByTeam(ETeam.Red).UnitList);

        foreach (Unit unit in allUnits)
        {

            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, unit.Visibility.Position))
            {
                switch (unit.GetTeam())
                {
                    case ETeam.Red:
                        if(!aiUnit.Contains(unit))
                            aiUnit.Add(unit);
                        break;

                    case ETeam.Blue:
                        if (!visiblePlayerUnit.Contains(unit))
                            visiblePlayerUnit.Add(unit);
                        break;

                }

                if (!unit.IsDiscovered )
                    unit.OnDiscoveredEvent?.Invoke();
            }
            else
            {
                switch (unit.GetTeam())
                {
                    case ETeam.Red:
                        aiUnit.Remove(unit);
                        break;

                    case ETeam.Blue:
                        visiblePlayerUnit.Remove(unit);
                        break;

                }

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
                    visiblePlayerTower.Add(building);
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
        List<Factory> allFactories = GameServices.GetControllerByTeam(ETeam.Blue).GetFactoryList;
        allFactories.AddRange(GameServices.GetControllerByTeam(ETeam.Red).GetFactoryList);

        foreach (Factory factory in allFactories)
        {
            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, factory.Visibility.Position))
            {
                
                if (!factory.IsDiscovered)
                {
                    switch (factory.GetTeam())
                    {
                        case ETeam.Red:
                            aiFactory.Add(factory);
                            break;

                        case ETeam.Blue:
                            visiblePlayerFactory.Add(factory);
                            break;

                    }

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
