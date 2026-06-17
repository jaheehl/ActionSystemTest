using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ActionSystem : Singleton<ActionSystem>
{
    private List<GameAction> reactions = new();
    public bool IsPerforming { get; private set; } = false;
    private static Dictionary<Type, List<(Action<GameAction> wrapper, Delegate original)>> preSubs = new();
    private static Dictionary<Type, List<(Action<GameAction> wrapper, Delegate original)>> postSubs = new();
    private static Dictionary<Type, Func<GameAction, IEnumerator>> performers = new();
    
    ///执行（动作行为，执行完回调行为（可选））
    public void Perform(GameAction action, System.Action OnPerformFinished = null)
    {
        if (IsPerforming) return;
        IsPerforming = true;
        StartCoroutine(Flow(action, () =>
         {
             IsPerforming = false;
             OnPerformFinished?.Invoke();
         }));

    }

    /// <summary>
    /// 添加触发反应
    /// </summary>
    /// <param name="gameAction"></param>
    public void AddReaction(GameAction gameAction) 
    {
        reactions?.Add(gameAction);
    }

    ///流程
    private IEnumerator Flow(GameAction action, Action OnFlowFinished = null)
    {
        reactions = action.PreReactions;
        PerformSubscribers(action, preSubs);
        yield return PerformReactions();

        reactions = action.PerformReactions;
        yield return PerformPerformer(action);
        yield return PerformReactions();

        reactions = action.PostReactions;
        PerformSubscribers(action, postSubs);
        yield return PerformReactions();

        OnFlowFinished?.Invoke();
    }
    
    ///执行者
    private IEnumerator PerformPerformer(GameAction action)
    {
        Type type = action.GetType();
        if (performers.ContainsKey(type))
        {
            yield return performers[type](action);
        }
    }

    ///执行=>订阅者
    /*private void PerformSubscribers(GameAction action, Dictionary<Type, List<Action<GameAction>>> subs)
    {
        Type type = action.GetType();
        if (subs.ContainsKey(type))
        {
            foreach (var sub in subs[type])
            {
                sub(action);
            }

        }
    }*/
    private static void PerformSubscribers(GameAction action, Dictionary<Type, List<(Action<GameAction> wrapper, Delegate original)>> subsDict)
    {
        Type type = action.GetType();
        if (subsDict.TryGetValue(type, out var list))
        {
            foreach (var entry in list)
            {
                entry.wrapper(action);
            }
        }
    }

    /// 执行反应
    private IEnumerator PerformReactions()
    {
        if (reactions == null) yield break;
        foreach (var reaction in reactions)
        {
            yield return Flow(reaction);
        }
    }

    /// <summary>
    /// 添加执行者（谁掌管执行）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="performer"></param>
    public static void AttachPerformer<T>(Func<T, IEnumerator> performer) where T : GameAction
    {
        Type type = typeof(T);
        IEnumerator wrappedPerformer(GameAction action) => performer((T)action);
        if (performers.ContainsKey(type)) performers[type] = wrappedPerformer;
        else performers.Add(type, wrappedPerformer);
    }
   
    /// 分离执行者（取消掌管执行）
    public static void DetachPerformer<T>() where T : GameAction
    {
        Type type = typeof(T);
        if (performers.ContainsKey(type)) performers.Remove(type);
    }

    /// <summary>
    /// 订阅动作（谁会监听）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="reaction"></param>
    /// <param name="timing"></param>

    public static void Subscribeaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        var subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        Type type = typeof(T);
        Action<GameAction> wrapper = action => reaction((T)action);

        if (!subs.ContainsKey(type))
            subs[type] = new List<(Action<GameAction>, Delegate)>();
        subs[type].Add((wrapper, reaction));

        /* Dictionary<Type, List<Action<GameAction>>> subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
         void wrappedReaction(GameAction action) => reaction((T)action);
         if (subs.ContainsKey(typeof(T)))
         {
             subs[typeof(T)].Add(wrappedReaction);
         }
         else
         {
             subs.Add(typeof(T), new());
             subs[typeof(T)].Add(wrappedReaction);
         }*/
    }

    /// <summary>
    /// 取消订阅反应（谁取消监听）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="reaction"></param>
    /// <param name="timing"></param>
    public static void UnsubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        var subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        Type type = typeof(T);
        if (subs.TryGetValue(type, out var list))
        {
            // 查找原始委托相等的条目并移除
            int index = list.FindIndex(entry => entry.original == (Delegate)reaction);
            if (index != -1)
                list.RemoveAt(index);
        }
        /* Dictionary<Type, List<Action<GameAction>>> subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
         if (subs.ContainsKey(typeof(T)))
         {
             void wrappedReaction(GameAction action) => reaction((T)action);
             subs[typeof(T)].Remove(wrappedReaction);
         }*/
    }
}
