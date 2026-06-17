using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CardSystem : MonoBehaviour
{
    [SerializeField] private Card cardPerfab;
    [SerializeField] private Transform spawn;
    [SerializeField] private Transform hand;
    private void OnEnable()
    {
        print("卡牌系统——》订阅DrawCardGA，执行者");
        ActionSystem.AttachPerformer<DrawCardGA>(DrawCardPerformer);
    }
    private void OnDisable()
    {
        ActionSystem.DetachPerformer<DrawCardGA>();
    }
    private IEnumerator DrawCardPerformer(DrawCardGA drawCardGA) 
    {
        print("卡牌系统——》执行DrawCardGA行为");
        Card card = Instantiate(cardPerfab, spawn.position, Quaternion.identity);
        Tween tween = card.transform.DOMove(hand.position, 0.5f);
        yield return tween.WaitForCompletion();
    }

}
