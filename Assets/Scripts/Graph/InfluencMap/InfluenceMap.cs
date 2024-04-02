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

    public List<Unit> AllUnitList;
    public List<Factory> AllFactoryList;
    public List<TargetBuilding> AllTowerList;

    private bool IsGraphCreated = false;
    private bool IsInitialized = false;


    private void Awake()
    {
        CreateTiledGrid();
        OnGraphCreated += () => { IsGraphCreated = true; };
    }

    private void Update()
    {
        if (!IsGraphCreated)
            return;

        if (!IsInitialized)
        {
            //UnitList.Clear();
            //UnitList.AddRange(FindObjectsOfType<Unit>());
            IsInitialized = true;
        }

        // TODO : don't update influence map if no Unit has moved
        if (Time.time - LastUpdateTime > UpdateFrequency)
        {
            ComputeInfluence();
        }
    }

    protected override Node CreateNode()
    {
        return new InfluenceNode();
    }

    #region Influence Map
    public void AddUnit(Unit u)
    {
        //if (UnitList.Contains(u))
        //    return;
        //UnitList.Add(u);
    }

    public void RemoveUnit(Unit u)
    {
        //UnitList.Remove(u);
    }

    public void ComputeInfluence()
    {
        // Reset all influence nodes
        foreach (InfluenceNode node in NodeList)
            node.SetValue(ETeam.Neutral, 0f);

        List<InfluenceNode> pending = new List<InfluenceNode>();
        List<InfluenceNode> visited = new List<InfluenceNode>();
        List<InfluenceNode> frontier;

        //Set node value for unit
        foreach (Unit u in AllUnitList)
        {
            pending.Clear();
            visited.Clear();
            Vector3 uPos = u.transform.position;
            InfluenceNode node = GetNode(uPos) as InfluenceNode;
            pending.Add(node);

            //BFS for assigning influence
            for (int i = 1; i <= u.GetUnitData.Radius; i++)
            {
                frontier = new List<InfluenceNode>();
                foreach (InfluenceNode n in pending)
                {
                    if (visited.Contains(n))
                        continue;
                    visited.Add(n);
                    n.SetValue(u.GetTeam(), u.GetUnitData.GetInfluence(i));

                    foreach (Node neighbour in n.Neighbours)
                        frontier.Add(neighbour as InfluenceNode);
                }
                pending = new List<InfluenceNode>(frontier);
            }
        }

        //Set node value for factory
        foreach (Factory u in AllFactoryList)
        {
            pending.Clear();
            visited.Clear();
            Vector3 uPos = u.transform.position;
            InfluenceNode node = GetNode(uPos) as InfluenceNode;
            pending.Add(node);

            //BFS for assigning influence
            for (int i = 1; i <= u.GetFactoryData.Radius; i++)
            {
                frontier = new List<InfluenceNode>();
                foreach (InfluenceNode n in pending)
                {
                    if (visited.Contains(n))
                        continue;
                    visited.Add(n);
                    n.SetValue(u.GetTeam(), u.GetFactoryData.GetInfluence(i));

                    foreach (Node neighbour in n.Neighbours)
                        frontier.Add(neighbour as InfluenceNode);
                }
                pending = new List<InfluenceNode>(frontier);
            }
        }

        //Set node value for tower
        foreach (TargetBuilding u in AllTowerList)
        {
            pending.Clear();
            visited.Clear();
            Vector3 uPos = u.transform.position;
            InfluenceNode node = GetNode(uPos) as InfluenceNode;
            pending.Add(node);

            //BFS for assigning influence
            for (int i = 1; i <= u.GetRadius; i++)
            {
                frontier = new List<InfluenceNode>();
                foreach (InfluenceNode n in pending)
                {
                    if (visited.Contains(n))
                        continue;
                    visited.Add(n);
                    n.SetValue(u.GetTeam(), u.GetInfluence(i));

                    foreach (Node neighbour in n.Neighbours)
                        frontier.Add(neighbour as InfluenceNode);
                }
                pending = new List<InfluenceNode>(frontier);
            }
        }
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
