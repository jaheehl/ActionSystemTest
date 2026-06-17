using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DamageSystem : MonoBehaviour
{
    [SerializeField] private Knife knife;
    [SerializeField] private Health health;
    private void OnEnable()
    {
        print("伤害系统——》订阅DealDamageGA，执行者");
        ActionSystem.AttachPerformer<DealDamageGA>(DealDmagePerformer);
    }
    private void OnDisable()
    {
        ActionSystem.DetachPerformer<DealDamageGA>();
    }
    private IEnumerator DealDmagePerformer(DealDamageGA dealDamageGA)
    {
        print("伤害系统——》执行DealDamageGA伤害");
        int damageAmount = dealDamageGA.Amount;
        Vector2 knifeStart = knife.transform.position;
        Tween tween = knife.transform.DOMove(health.transform.position, 0.25f);
        yield return tween.WaitForCompletion();
        knife.transform.DOMove(knifeStart, 0.5f);
        yield return health.ReduceHealth(damageAmount);
    }
}
