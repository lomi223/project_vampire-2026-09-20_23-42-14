// Customers come in and leave here. The player opens and closes the shop here.
public class Entrance : ShopObject
{
    public override bool BlocksWalking => false;

    public override string GetPrompt(ShopManager shop)
    {
        switch (shop.Day.Phase)
        {
            case ShopPhase.Prepare: return "Open the shop";
            case ShopPhase.Open:    return "Close the shop";
            case ShopPhase.Closing: return "Send everyone out";
            default:                return "";
        }
    }

    public override void Interact(ShopManager shop)
    {
        switch (shop.Day.Phase)
        {
            case ShopPhase.Prepare: shop.OpenShop(); break;
            case ShopPhase.Open:    shop.Day.StopEntry(); break;
            case ShopPhase.Closing: shop.SendEveryoneOut(); break;
        }
    }
}
