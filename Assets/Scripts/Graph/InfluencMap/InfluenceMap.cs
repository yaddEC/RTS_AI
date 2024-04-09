using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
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
            node.SetValue(ETeam.Neutral, 0.2f);

        //Set node value for unit
        foreach (Unit u in CurrentStateManager.Instance.AIUnits)
        {
            AssigningInfluence(u.transform.position, u.GetTeam(), u.GetUnitData.Radius, u.GetUnitData.Influence) ;
        }
        foreach (Unit u in CurrentStateManager.Instance.PlayerUnits)
        {
            AssigningInfluence(u.transform.position, u.GetTeam(), u.GetUnitData.Radius, u.GetUnitData.Influence);
        }
        //Set node value for factory
        foreach (Factory u in CurrentStateManager.Instance.AIFactories)
        {
            AssigningInfluence(u.transform.position, u.GetTeam(), u.GetFactoryData.Radius, u.GetFactoryData.Influence);
        }
        foreach (Factory u in CurrentStateManager.Instance.PlayerFactories)
        {
            AssigningInfluence(u.transform.position, u.GetTeam(), u.GetFactoryData.Radius, u.GetFactoryData.Influence);
        }

        //Set node value for tower
        foreach (TargetBuilding u in GameServices.GetTargetBuildings())
        {
            AssigningInfluence(u.transform.position, u.GetTeam(), u.GetRadius, u.GetInfluence);
        }
    }

    private void AssigningInfluence(Vector3 entityPos, ETeam team, int radius, float influence)
    {
        List<InfluenceNode> visited = new List<InfluenceNode>();
        InfluenceNode node = GetNode(entityPos) as InfluenceNode;

        // BFS for assigning influence
        Queue<InfluenceNode> frontier = new Queue<InfluenceNode>();
        frontier.Enqueue(node);

        int currentRadius = 1;
        int nodesLeftInLayer = 1;
        int nodesInNextLayer = 0;

        while (currentRadius < radius)
        {
            InfluenceNode currentNode = frontier.Dequeue();
            nodesLeftInLayer--;

            if (!visited.Contains(currentNode))
            {
                visited.Add(currentNode);
                currentNode.SetValue(team, CalculateInfluence(influence, radius, currentRadius));

                foreach (InfluenceNode neighbour in currentNode.Neighbours)
                {
                    if (!visited.Contains(neighbour))
                    {
                        frontier.Enqueue(neighbour);
                        nodesInNextLayer++;
                    }
                }
            }

            if (nodesLeftInLayer == 0)
            {
                nodesLeftInLayer = nodesInNextLayer;
                nodesInNextLayer = 0;
                currentRadius++;
            }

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
            if (node != null && node.team != ETeam.Neutral)
            {
                Color nodeColor = node.team switch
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
