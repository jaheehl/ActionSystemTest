using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 刀本体
/// </summary>
public class Knife : MonoBehaviour
{
    private void OnEnable()
    {
        print("刀——》订阅DrawCardGA响应，订阅者");
        ActionSystem.Subscribeaction<DrawCardGA>(DrawCardReaction, ReactionTiming.POST);
    }
    void OnDisable()
    {
        print("刀——》取消订阅DrawCardGA响应，订阅者");
        ActionSystem.UnsubscribeReaction<DrawCardGA>(DrawCardReaction, ReactionTiming.POST);
    }
    /// <summary>
    /// 刀功能
    /// </summary>
    /// <param name="drawCardGA"></param>
    private void DrawCardReaction(DrawCardGA drawCardGA)
    {
        print("刀——响应DrawCardGA，检测到抽卡行为，添加dealDamageGA反应");
        DealDamageGA dealDamageGA = new(3);
        ActionSystem.Instance.AddReaction(dealDamageGA);
    }
}
