using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 属性增强系统
/// </summary>
public class IncreaseStatsGA : GameAction
{
    public Boss Target;
    public int AttackIncreaseAmount;
    public int HealthIncreaseAmount;
    public IncreaseStatsGA(Boss target, int attackIncreaseAmount, int healthIncreaseAmount)
    {
        Target = target;
        AttackIncreaseAmount = attackIncreaseAmount;
        HealthIncreaseAmount = healthIncreaseAmount;
    }
}
