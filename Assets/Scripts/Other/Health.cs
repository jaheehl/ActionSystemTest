using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private int health;
    private void Awake()
    {
        healthText.text = health.ToString();
    }

    public IEnumerator ReduceHealth(int amount)
    {
        // 扣血逻辑，可能包含等待动画等
        print("受伤："+amount);
        health -= amount;
        healthText.text = health.ToString();
        yield return null; 
    }
}
