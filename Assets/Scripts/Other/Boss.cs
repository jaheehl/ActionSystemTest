using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class Boss : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text attckText;
    [SerializeField] private int attck = 1;
    [SerializeField] private int health = 1;


    private void OnEnable()
    {
        ActionSystem.Subscribeaction<DealDamageGA>(DealDamgeReaction, ReactionTiming.POST);
    }
    private void OnDisable()
    {
        ActionSystem.UnsubscribeReaction<DealDamageGA>(DealDamgeReaction, ReactionTiming.POST);
    }

    private void DealDamgeReaction(DealDamageGA dealDamageGA)
    {

        IncreaseStatsGA increaseStatsGA = new(this, dealDamageGA.Amount, dealDamageGA.Amount);
        ActionSystem.Instance.AddReaction(increaseStatsGA);
    }

    public IEnumerator IncreaseAttackAndHealth(int attck, int health) 
    {
        this.attck += attck;
        this.health += health;

        healthText.text = this.health.ToString();
        attckText.text = this.attck.ToString();
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOScale(1.3f, 0.2f));
        seq.Append(transform.DOScale(1f, 0.2f));
        yield return seq.WaitForCompletion();
    }
}   
