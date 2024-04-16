using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Unit : BaseEntity
{
    [SerializeField]
    UnitDataScriptable UnitData = null;

    Transform BulletSlot;
    float LastActionDate = 0f;
    BaseEntity EntityTarget = null;
    TargetBuilding CaptureTarget = null;
    public Squad currentSquad = null;
    public NavMeshAgent NavMeshAgent;
    public ApproachType individualApproach;
    public Vector3? squadFormationPos = null;
    public Vector3 squadFormationPos2 = Vector3.zero;
    public List<UtilityBehavior> behaviors;
    public UtilityBehavior currentBehavior;

    private float behaviorCheckInterval = 2.0f;
    private float timeSinceLastCheck = 0.0f;

    public bool isScout= false;
 
    public UnitDataScriptable GetUnitData { get { return UnitData; } }
    public int Cost { get { return UnitData.Cost; } }
    public int GetTypeId { get { return UnitData.TypeId; } }
    override public void Init(ETeam _team)
    {
        if (IsInitialized)
            return;

        base.Init(_team);

        HP = UnitData.MaxHP;
        OnDeadEvent += Unit_OnDead;
        OnDiscoveredEvent += Unit_OnDiscovered;

    }
    void Unit_OnDead()
    {
       
      
        
        if (IsCapturing())
            StopCapture();

        if (isScout)
            CurrentStateManager.Instance.ScoutingForce--;

        if (Team == ETeam.Red)
        {
            CurrentStateManager.Instance.aiTotalDPS -= UnitData.DPS;
        }
        else if (Team == ETeam.Blue)
        {
            CurrentStateManager.Instance.estimated_playerTotalDPS -= UnitData.DPS;
        }

        if (GetUnitData.DeathFXPrefab)
        {
            GameObject fx = Instantiate(GetUnitData.DeathFXPrefab, transform);
            fx.transform.parent = null;
        }
        if (Team == ETeam.Red)
        {
            CurrentStateManager.Instance.aiUnit.Remove(this);
            if (!isScout)
                currentSquad.RemoveUnit(this);
        }
        else
        {
            if(CurrentStateManager.Instance.visiblePlayerUnit.Contains(this))
                CurrentStateManager.Instance.visiblePlayerUnit.Remove(this);
        }

            

       Destroy(gameObject);
    }
    void Unit_OnDiscovered()
    {
        IsDiscovered = true;
        if (UnitData.MaxHP <= 100)
            CurrentStateManager.NewLUDiscovered(Team);
        else
            CurrentStateManager.NewHUDiscovered(Team);

        CurrentStateManager.addPlayerDPS(UnitData.DPS,Team);
   


    }

    #region MonoBehaviour methods
    override protected void Awake()
    {
        base.Awake();

        NavMeshAgent = GetComponent<NavMeshAgent>();
        BulletSlot = transform.Find("BulletSlot");
        behaviors = new List<UtilityBehavior>();

        // fill NavMeshAgent parameters
        NavMeshAgent.speed = GetUnitData.Speed;
        NavMeshAgent.angularSpeed = GetUnitData.AngularSpeed;
        NavMeshAgent.acceleration = GetUnitData.Acceleration;
    }
    override protected void Start()
    {
        // Needed for non factory spawned units (debug)
        if (!IsInitialized)
            Init(Team);

        base.Start();

        if(Team==ETeam.Red)
        {
           if (isScout)
             {
                 behaviors.Add(gameObject.AddComponent<CaptureTowerBehavior>());
                 behaviors.Add(gameObject.AddComponent<RepairBehavior>());
                 behaviors.Add(gameObject.AddComponent<ScoutBehavior>());
                behaviors.Add(gameObject.AddComponent<RetreatBehavior>());
             }
             else
             {
                 behaviors.Add(gameObject.AddComponent<AttackEnemyBuildingBehavior>());
                 behaviors.Add(gameObject.AddComponent<AttackNearestUnitBehavior>());
                 behaviors.Add(gameObject.AddComponent<HoldBehavior>());
                 behaviors.Add(gameObject.AddComponent<FollowTargetPositionBehavior>());
             }
             
        }



    }
    override protected void Update()
    {
        if (Team == ETeam.Red)
        {
            if(squadFormationPos !=null)
                squadFormationPos2 = squadFormationPos.Value;

            timeSinceLastCheck += Time.deltaTime;
            if (timeSinceLastCheck >= behaviorCheckInterval)
            {
                currentBehavior = UtilityBehavior.GetBestBehavior(behaviors);
                timeSinceLastCheck = 0.0f;

                if (currentBehavior != null)
                    currentBehavior.Reset();
            }

            if (currentBehavior != null)
                currentBehavior.UpdateBehavior();
        }

        // Attack / repair task debug test $$$ to be removed for AI implementation
        if (EntityTarget != null)
        {
            if (EntityTarget.GetTeam() != GetTeam())
                ComputeAttack();
            else
                ComputeRepairing();
        }
        //Debug.Log(pos);
	}




    #endregion

    #region IRepairable
    override public bool NeedsRepairing()
    {
        return HP < GetUnitData.MaxHP;
    }
    override public void Repair(int amount)
    {
        HP = Mathf.Min(HP + amount, GetUnitData.MaxHP);
        base.Repair(amount);
    }
    override public void FullRepair()
    {
        Repair(GetUnitData.MaxHP);
    }
    #endregion

    #region Tasks methods : Moving, Capturing, Targeting, Attacking, Repairing ...

    // $$$ To be updated for AI implementation $$$

    // Moving Task
    public void SetTargetPos(Vector3 pos)
    {
        if (EntityTarget != null)
            EntityTarget = null;

        if (CaptureTarget != null)
            StopCapture();

        if (NavMeshAgent)
        {
            NavMeshAgent.SetDestination(pos);
            NavMeshAgent.isStopped = false;
        }
    }

    // Targetting Task - attack
    public void SetAttackTarget(BaseEntity target)
    {
        if (CanAttack(target) == false)
            return;

        if (CaptureTarget != null)
            StopCapture();

        if (target.GetTeam() != GetTeam())
            StartAttacking(target);
    }

    // Targetting Task - capture
    public void SetCaptureTarget(TargetBuilding target)
    {
        if (CanCapture(target) == false)
            return;

        if (EntityTarget != null)
            EntityTarget = null;

        if (IsCapturing())
            StopCapture();

        if (target.GetTeam() != GetTeam())
            StartCapture(target);
    }

    // Targetting Task - repairing
    public void SetRepairTarget(BaseEntity entity)
    {
        if (CanRepair(entity) == false)
            return;

        if (CaptureTarget != null)
            StopCapture();

        if (entity.GetTeam() == GetTeam())
            StartRepairing(entity);
    }
    public bool CanAttack(BaseEntity target)
    {
        if (target == null)
            return false;

        // distance check
        if ((target.transform.position - transform.position).sqrMagnitude > GetUnitData.AttackDistanceMax * GetUnitData.AttackDistanceMax)
            return false;

        return true;
    }

    // Attack Task
    public void StartAttacking(BaseEntity target)
    {
        EntityTarget = target;
    }
    public void ComputeAttack()
    {
        if (CanAttack(EntityTarget) == false)
            return;

        if (NavMeshAgent)
            NavMeshAgent.isStopped = true;

        transform.LookAt(EntityTarget.transform);
        // only keep Y axis
        Vector3 eulerRotation = transform.eulerAngles;
        eulerRotation.x = 0f;
        eulerRotation.z = 0f;
        transform.eulerAngles = eulerRotation;

        if ((Time.time - LastActionDate) > UnitData.AttackFrequency)
        {
            LastActionDate = Time.time;
            // visual only ?
            if (UnitData.BulletPrefab)
            {
                GameObject newBullet = Instantiate(UnitData.BulletPrefab, BulletSlot);
                newBullet.transform.parent = null;
                newBullet.GetComponent<Bullet>().ShootToward(EntityTarget.transform.position - transform.position, this);
            }
            // apply damages
            int damages = Mathf.FloorToInt(UnitData.DPS * UnitData.AttackFrequency);
            EntityTarget.AddDamage(damages);

            
        }
    }
    public bool CanCapture(TargetBuilding target)
    {
        if (target == null)
            return false;

        // distance check
        if ((target.transform.position - transform.position).sqrMagnitude > GetUnitData.CaptureDistanceMax * GetUnitData.CaptureDistanceMax)
            return false;

        return true;
    }

    // Capture Task
    public void StartCapture(TargetBuilding target)
    {
        if (CanCapture(target) == false)
            return;

        if (NavMeshAgent)
            NavMeshAgent.isStopped = true;

        CaptureTarget = target;
        CaptureTarget.StartCapture(this);
    }
    public void StopCapture()
    {
        if (CaptureTarget == null)
            return;

        CaptureTarget.StopCapture(this);
        CaptureTarget = null;
    }

    public bool IsCapturing()
    {
        return CaptureTarget != null;
    }

    // Repairing Task
    public bool CanRepair(BaseEntity target)
    {
        if (GetUnitData.CanRepair == false || target == null)
            return false;

        // distance check
        if ((target.transform.position - transform.position).sqrMagnitude > GetUnitData.RepairDistanceMax * GetUnitData.RepairDistanceMax)
            return false;

        return true;
    }
    public void StartRepairing(BaseEntity entity)
    {
        if (GetUnitData.CanRepair)
        {
            EntityTarget = entity;
        }
    }

    // $$$ TODO : add repairing visual feedback
    public void ComputeRepairing()
    {
        if (CanRepair(EntityTarget) == false)
            return;

        if (NavMeshAgent)
            NavMeshAgent.isStopped = true;

        transform.LookAt(EntityTarget.transform);
        // only keep Y axis
        Vector3 eulerRotation = transform.eulerAngles;
        eulerRotation.x = 0f;
        eulerRotation.z = 0f;
        transform.eulerAngles = eulerRotation;

        if ((Time.time - LastActionDate) > UnitData.RepairFrequency)
        {
            LastActionDate = Time.time;

            // apply reparing
            int amount = Mathf.FloorToInt(UnitData.RPS * UnitData.RepairFrequency);
            EntityTarget.Repair(amount);
        }
    }
    #endregion
}
