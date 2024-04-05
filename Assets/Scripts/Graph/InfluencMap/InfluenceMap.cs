using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfluenceMap : Graph
{

    static InfluenceMap _Instance = null;
    static public InfluenceMap Instance
    {
        get
        {
            if (_Instance == null)
                _Instance = FindObjectOfType<InfluenceMap>();
            return _Instance;
        }
    }

    public float UpdateFrequency = 0.5f;
    private float LastUpdateTime = float.MinValue;

    public ETeam InfluenceTeam = ETeam.Blue;

    private bool IsGraphCreated = false;

    [SerializeField]
    private List<InfluenceNode> DiscoveredNodes = new List<InfluenceNode>();


    private void Awake()
    {
        CreateTiledGrid();
        OnGraphCreated += () => { IsGraphCreated = true; };
        LastUpdateTime = Time.time;
    }
    private void LateUpdate()
    {
        if (!IsGraphCreated)
            return;

        UpdateNode();
        // TODO : don't update influence map if no Unit has moved
        if (Time.time - LastUpdateTime > UpdateFrequency)
        {
            ComputeInfluence();
            LastUpdateTime = Time.time;
        }
    }

    private void OnDestroy()
    {
        //UpdateVisibleNode.Abort();
    }
    protected override Node CreateNode()
    {
        return new InfluenceNode();
    }

    private void UpdateNode()
    {
        foreach (Node node in NodeList)
        {
            if (!DiscoveredNodes.Contains(node as InfluenceNode))
            {
                if (CurrentStateManager.Instance.GetFogOfWarSystem.WasVisible((int)InfluenceTeam, new Vector2(node.Position.x, node.Position.z)) ||
                    CurrentStateManager.Instance.GetFogOfWarSystem.IsVisible((int)InfluenceTeam, new Vector2(node.Position.x, node.Position.z)))
                {
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawSphere(node.Position, 3);
                    DiscoveredNodes.Add(node as InfluenceNode);
                }
            }
        }
    }

    #region Influence Map
    public void ComputeInfluence()
    {
        // Reset all influence nodes
        foreach (InfluenceNode node in NodeList)
            node.SetValue(ETeam.Neutral, 0f);

        List<InfluenceNode> pending = new List<InfluenceNode>();
        List<InfluenceNode> visited = new List<InfluenceNode>();
        List<InfluenceNode> frontier;
        ////Set node value for unit
        //List<Unit> units = new List<Unit>(CurrentStateManager.Instance.aiUnit);
        //units.AddRange(CurrentStateManager.Instance.visiblePlayerUnit);
        foreach (Unit u in CurrentStateManager.Instance.AllUnits)
        {
            if (u.NavMeshAgent.isStopped) continue;
            pending.Clear();
            visited.Clear();
            Vector3 uPos = u.transform.position;
            InfluenceNode node = GetNode(uPos) as InfluenceNode;
            pending.Add(node);
            for (int i = 1; i <= u.GetUnitData.Radius; i++)
            {
                frontier = new List<InfluenceNode>();
                foreach (InfluenceNode n in pending)
                {
                    if (visited.Contains(n))
                        continue;
                    visited.Add(n);
                    n.SetValue(u.GetTeam(), CalculateInfluence(u.GetUnitData.Influence, u.GetUnitData.Radius, i));

                    foreach (Node neighbour in n.Neighbours)
                        frontier.Add(neighbour as InfluenceNode);
                }
                pending = new List<InfluenceNode>(frontier);
            }
        }

        //Set node value for factory
        //List<Factory> factories = new List<Factory>(CurrentStateManager.Instance.aiFactory);
        //factories.AddRange(CurrentStateManager.Instance.visiblePlayerFactory);
        foreach (Factory u in CurrentStateManager.Instance.AllFactories)
        {
            pending.Clear();
            visited.Clear();
            Vector3 uPos = u.transform.position;
            InfluenceNode node = GetNode(uPos) as InfluenceNode;
            pending.Add(node);
            for (int i = 1; i <= u.GetFactoryData.Radius; i++)
            {
                frontier = new List<InfluenceNode>();
                foreach (InfluenceNode n in pending)
                {
                    if (visited.Contains(n))
                        continue;
                    visited.Add(n);
                    n.SetValue(u.GetTeam(), CalculateInfluence(u.GetFactoryData.Influence, u.GetFactoryData.Radius, i));

                    foreach (Node neighbour in n.Neighbours)
                        frontier.Add(neighbour as InfluenceNode);
                }
                pending = new List<InfluenceNode>(frontier);
            }
        }

        //List<TargetBuilding> towers = new List<TargetBuilding>(CurrentStateManager.Instance.visiblePlayerTower);
        //towers.AddRange(CurrentStateManager.Instance.aiTower);
        //Set node value for tower
        foreach (TargetBuilding u in CurrentStateManager.Instance.AvailableTowers)
        {
            pending.Clear();
            visited.Clear();
            Vector3 uPos = u.transform.position;
            InfluenceNode node = GetNode(uPos) as InfluenceNode;
            pending.Add(node);
            for (int i = 1; i <= u.GetRadius; i++)
            {
                frontier = new List<InfluenceNode>();
                foreach (InfluenceNode n in pending)
                {
                    if (visited.Contains(n))
                        continue;
                    visited.Add(n);
                    n.SetValue(u.GetTeam(), CalculateInfluence(u.GetInfluence, u.GetRadius, i));

                    foreach (Node neighbour in n.Neighbours)
                        frontier.Add(neighbour as InfluenceNode);
                }
                pending = new List<InfluenceNode>(frontier);
            }
        }
    }

    private void AssigningInfluence(Vector3 entityPos, ETeam team, int radius, float influence)
    {
        List<InfluenceNode> pending = new List<InfluenceNode>();
        List<InfluenceNode> visited = new List<InfluenceNode>();
        List<InfluenceNode> frontier;
        InfluenceNode node = GetNode(entityPos) as InfluenceNode;
        pending.Add(node);

        //BFS for assigning influence
        for (int i = 1; i <= radius; i++)
        {
            frontier = new List<InfluenceNode>();
            foreach (InfluenceNode n in pending)
            {
                if (visited.Contains(n))
                    continue;
                visited.Add(n);
                n.SetValue(team, CalculateInfluence(influence, radius, i));

                foreach (Node neighbour in n.Neighbours)
                    frontier.Add(neighbour as InfluenceNode);
            }
            pending = new List<InfluenceNode>(frontier);
        }
    }

    private float CalculateInfluence(float influence, int radius, int locationDistance)
    {
        return influence - influence / radius * locationDistance;
    }
    
    #endregion

    #region Gizmos

    protected override void DrawNodesGizmo()
    {
        for (int i = 0; i < NodeList.Count; i++)
        {
            InfluenceNode node = NodeList[i] as InfluenceNode;
            if (node != null)
            {
                Color nodeColor = node.faction switch
                {
                    ETeam.Blue => Color.blue,
                    ETeam.Red => Color.red,
                    ETeam.Neutral => Color.black,
                    _ => throw new System.NotImplementedException()
                };

                nodeColor.a = Mathf.Max(node.value, 0.1f);
                Gizmos.color = nodeColor;
                Gizmos.DrawCube(node.Position, Vector3.one * SquareSize * 0.95f);
            }
        }
    }
    #endregion
}
