using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class CurrentStateManager : MonoBehaviour
{
    [SerializeField]
    private FogOfWarSystem FOWSystem;
    
    [SerializeField]
    float GameDuration;

    public int ExistingTower;
    [SerializeField]
    public List<TargetBuilding> AvailableTowers;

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
    [SerializeField]
    float aiTotalDPS;
    [SerializeField]
    float estimated_playerTotalDPS;

    int aiControlledTowerCount;
    [SerializeField]
    int estimated_playerControlledTowerCount;
    [SerializeField]
    int controlPoints;

    
    public List<Unit> visiblePlayerUnit;
    public List<Factory> visiblePlayerFactory;
    [SerializeField]
    public List<TargetBuilding> visiblePlayerTower;

  
    public List<Unit> aiUnit;
    public List<Factory> aiFactory;
    [SerializeField]
    public List<TargetBuilding> aiTower;

    public static CurrentStateManager Instance { get; private set; }

    public List<Unit> AllUnits
    {
        get
        {
            List<Unit> result = new List<Unit>(GameServices.GetControllerByTeam(ETeam.Blue).UnitList);
            result.AddRange(GameServices.GetControllerByTeam(ETeam.Red).UnitList);
            return result;
        }
    }

    public List<Factory> AllFactories
    {
        get
        {
            List<Factory> result = new List<Factory>(GameServices.GetControllerByTeam(ETeam.Blue).GetFactoryList);
            result.AddRange(GameServices.GetControllerByTeam(ETeam.Red).GetFactoryList);
            return result;
        }
    }
    public FogOfWarSystem GetFogOfWarSystem { get { return FOWSystem; } }
    void Awake()
    {
        if (Instance == null)
        {
            visiblePlayerUnit = new List<Unit>();
            visiblePlayerFactory = new List<Factory>();
            visiblePlayerTower = new List<TargetBuilding>();

            aiUnit = new List<Unit>();
            aiFactory = new List<Factory>();
            aiTower = new List<TargetBuilding>();

            Instance = this;
            estimated_playerTotalDPS = 0;
            estimated_playerLightUnitCount = 0;
            estimated_playerHeavyUnitCount = 0;
            estimated_playerControlledTowerCount = 0;
            estimated_playerUnitTotalCount = 0;
            aiUnitTotalCount = 0;
            aiLightUnitCount = 0;
            aiHeavyUnitCount = 0;
            aiTotalDPS = 0;

            GameDuration = 0;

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


    void FixedUpdate()
    {
        GameDuration = Time.realtimeSinceStartup;
        controlPoints = GameServices.GetControllerByTeam(ETeam.Red).TotalBuildPoints;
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

                
            }
        }
    }

    private void UpdateBuildingVisibility()
    {

        foreach (TargetBuilding building in GameServices.GetTargetBuildings())
        {
            if (visiblePlayerTower.Contains(building) && building.GetTeam() != ETeam.Blue)
            {
                visiblePlayerTower.Remove(building);
                aiTower.Add(building);
            }

            else if (aiTower.Contains(building) && building.GetTeam() != ETeam.Red)
            {
                aiTower.Remove(building);
                visiblePlayerTower.Add(building);
                AvailableTowers.Add(building);
            }

            else if (AvailableTowers.Contains(building) && building.GetTeam() != ETeam.Neutral)
            {
                AvailableTowers.Remove(building);

                switch (building.GetTeam())
                {
                    case ETeam.Red:
                        aiTower.Add(building);
                        break;

                    case ETeam.Blue:
                        visiblePlayerTower.Add(building);
                        break;

                }
            }

            if (FOWSystem.WasVisible(1 << (int)ETeam.Red, building.Visibility.Position))
            {

                if (!building.IsDiscovered )
                {
                    building.Discover();
                    AvailableTowers.Add(building);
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
