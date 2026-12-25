using UnityEngine;

// Something the player can walk up to and use with E: furniture (ShopObject), staff (ShopStaff)
// and special customers (ShopCustomer).
public interface IShopInteractable
{
    Transform transform { get; }                // every MonoBehaviour already has this
    bool IsInReach(Vector2Int cell);
    string GetPrompt(ShopManager shop);         // what the UI shows when the player is next to it
    void Interact(ShopManager shop);
}
