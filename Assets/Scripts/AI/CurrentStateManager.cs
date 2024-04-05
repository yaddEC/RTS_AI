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
        if(Input.GetKeyDown(KeyCode.LeftAlt)) 
        {
            Debug.Log(FOWSystem.MapSeenPercent());
        }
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
        foreach (Unit unit in GameServices.GetControllerByTeam(ETeam.Blue).UnitList)
        {

            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, unit.Visibility.Position))
            {

                if (unit.GetTeam() == ETeam.Blue)
                    if (!visiblePlayerUnit.Contains(unit))
                        visiblePlayerUnit.Add(unit);


                if (!unit.IsDiscovered)
                    unit.OnDiscoveredEvent?.Invoke();
            }
            else
            {
                if (unit.GetTeam() == ETeam.Blue)
                    visiblePlayerUnit.Remove(unit);



            }
        }
        foreach (Unit unit in GameServices.GetControllerByTeam(ETeam.Red).UnitList)
        {

            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, unit.Visibility.Position))
            {

                if (unit.GetTeam() == ETeam.Red)
                    if (!visiblePlayerUnit.Contains(unit))
                        aiUnit.Add(unit);


                if (!unit.IsDiscovered)
                    unit.OnDiscoveredEvent?.Invoke();
            }
            else
            {
                if (unit.GetTeam() == ETeam.Red)
                    aiUnit.Remove(unit);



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

        }
    }

    private void UpdateFactoriesVisibility()
    {
    //Fusing list to do one loop is more memory expensive...

        foreach (Factory factory in GameServices.GetControllerByTeam(ETeam.Blue).GetFactoryList)
        {
            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, factory.Visibility.Position))
            {
                
                if (!factory.IsDiscovered)
                {
                 visiblePlayerFactory.Add(factory);
                  factory.OnDiscoveredEvent?.Invoke();
                }
            }
        }

        foreach (Factory factory in GameServices.GetControllerByTeam(ETeam.Red).GetFactoryList)
        {
            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, factory.Visibility.Position))
            {

                if (!factory.IsDiscovered )
                {
                    aiFactory.Add(factory);
                    factory.OnDiscoveredEvent?.Invoke();
                }
            }
        }
    }

    public static bool isEarlyGame()
    {
        if(Instance.GameDuration < 350)
            return true;
        return false;
    }

    public static bool isMidGame()
    {
        if (Instance.GameDuration > 350 && Instance.GameDuration < 600)
            return true;

        return false;
    }

    public static bool isLateGame()
    {
        if (Instance.GameDuration >600)
            return true;

        return false;
    }
}
