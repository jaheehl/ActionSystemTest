using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ¿¨Æ¬±¾Ìå
/// </summary>
public class Card : MonoBehaviour
{
    private void OnMouseDown()
    {
        if (ActionSystem.Instance.IsPerforming) return;
        DrawCardGA drawCardGA = new();
        ActionSystem.Instance.Perform(drawCardGA);
        Destroy(gameObject);
    }

}
