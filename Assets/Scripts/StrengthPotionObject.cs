using UnityEngine;

public class StrengthPotionObject : CellObject
{
    public int StrengthBonus = 1;

    public override void PlayerEntered()
    {
        GameManager.Instance.PlayPickupSound();
        GameManager.Instance.PlayerController.AddStrength(StrengthBonus);
        Destroy(gameObject);
    }
}