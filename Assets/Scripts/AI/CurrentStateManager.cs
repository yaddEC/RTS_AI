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
    public int aiLightUnitCount;
    [SerializeField]
    public int aiHeavyUnitCount;

    [SerializeField]
    int estimated_playerUnitTotalCount;
    [SerializeField]
    public int estimated_playerLightUnitCount;
    [SerializeField]
    public int estimated_playerHeavyUnitCount;
    [SerializeField]
    public float aiTotalDPS;
    [SerializeField]
    public float estimated_playerTotalDPS;

    int aiControlledTowerCount;
    [SerializeField]
    int estimated_playerControlledTowerCount;
    [SerializeField]
    int controlPoints;

    
    List<Unit> visiblePlayerUnit;
    public List<Factory> visiblePlayerFactory;
    [SerializeField]
    public List<TargetBuilding> visiblePlayerTower;

  
    List<Unit> aiUnit;
    List<Factory> aiFactory;
    [SerializeField]
    List<TargetBuilding> aiTower;


    public int ScoutingNeeds = 0;

    public int ScoutingForce = 0;

    public static CurrentStateManager Instance { get; private set; }

    public List<Unit> PlayerUnits { get { return visiblePlayerUnit; } }
    public List<Unit> AIUnits { get { return aiUnit; } }
    public List<Factory> PlayerFactories { get { return visiblePlayerFactory; } }
    public List<Factory> AIFactories { get { return aiFactory; } }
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
        controlPoints = GameServices.GetControllerByTeam(ETeam.Red).TotalBuildPoints;
        if(Input.GetKeyDown(KeyCode.LeftAlt)) 
        {
            Debug.Log(GetMapSeenPercent());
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
                if (!unit.IsDiscovered)
                {
                    visiblePlayerUnit.Add(unit);
                    unit.OnDiscoveredEvent?.Invoke();
                }
            }
            else
            {
                visiblePlayerUnit.Remove(unit);
            }
        }
        foreach (Unit unit in GameServices.GetControllerByTeam(ETeam.Red).UnitList)
        {

            if (FOWSystem.IsVisible(1 << (int)ETeam.Red, unit.Visibility.Position))
            {
                if (!unit.IsDiscovered)
                {
                    aiUnit.Add(unit);
                    unit.OnDiscoveredEvent?.Invoke();
                }
            }
            else
            {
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

    public static bool IsVisible(Vector2 position)
    {
        return Instance.FOWSystem.IsVisible(1 << (int)ETeam.Red, position);
    }
    public static bool WasVisible(Vector2 position)
    {
        return Instance.FOWSystem.WasVisible(1 << (int)ETeam.Red, position);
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

    public static float GetMapSeenPercent() 
    {
        return Instance.FOWSystem.MapSeenPercent();

    }
    public static bool IsPositionWalkable(Vector3 position)
    {
        UnityEngine.AI.NavMeshHit hit;

 
        float min = 50; 
        float max = 445;  

        // Check if the position is within these boundaries
        if (position.x < min || position.x > max || position.z < min || position.z > max)
        {
            return false;
        }

        if (UnityEngine.AI.NavMesh.SamplePosition(position, out hit, 0.1f, UnityEngine.AI.NavMesh.AllAreas))
        {
            int walkableMask = 1 << UnityEngine.AI.NavMesh.GetAreaFromName("Walkable");
            if ((hit.mask & walkableMask) != 0)
            {
                return true;
            }
        }

        return false;
    }

    public int GetValidePointByTeam(ETeam team)
    {
        UnitController controller = GameServices.GetControllerByTeam(team);
        return controller.GetStartingPoints + controller.CapturedTargets - controller.TotalBuildPoints;
    }

}
