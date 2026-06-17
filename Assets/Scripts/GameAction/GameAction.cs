using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GameAction 
{
    /// <summary>
    ///预反应   PreReaction
    ///执行反应 PerformReactions
    /// 后反应  PostReactions
    /// </summary>
    public List<GameAction> PreReactions { get; private set; } = new();
    public List<GameAction> PerformReactions { get; private set; } = new();
    public List<GameAction> PostReactions { get; private set; } = new();

}
