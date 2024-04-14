using UnityEngine;
public enum EntityType
{
    None,
    Heavy,
    Light,
} 
public class EntityDataScriptable : ScriptableObject
{
    [Header("Build Data")]
    public int TypeId = 0;
    public string Caption = "Unknown Unit";
    public int Cost = 1;
    public float BuildDuration = 1f;
    public EntityType EntityType = EntityType.None;

    [Header("Health Points")]
    public int MaxHP = 100;

    [Header("Influence Data")]
    public int Radius = 100;
    public float Influence = 1f;

    public float GetInfluence(int locationDist)
    {
        return Influence - Influence / Radius * locationDist;
    }
}
