using UnityEngine;

public class FoodObject : CellObject
{
    public int AmountGranted = 10;

    public override void PlayerEntered()
    {
        GameManager.Instance.PlayPickupSound();
        Destroy(gameObject);

        GameManager.Instance.ChangeFood(AmountGranted);
    }
}