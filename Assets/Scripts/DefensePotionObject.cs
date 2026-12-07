using UnityEngine;

public class DefensePotionObject : CellObject
{
    public int DefenseBonus = 1;

    public override void PlayerEntered()
    {
        GameManager.Instance.PlayPickupSound();
        GameManager.Instance.PlayerController.AddDefense(DefenseBonus);
        Destroy(gameObject);
    }
}