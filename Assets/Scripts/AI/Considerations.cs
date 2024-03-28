using System.Collections.Generic;
using UnityEngine;

public interface IConsideration
{
    float EvaluateRank() { return 0; }
    float EvaluateBonus() { return 1; }
    float EvaluateMultiplier() { return 1; }
}