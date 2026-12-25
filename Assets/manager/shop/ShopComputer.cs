// The player orders goods, upgrades the shop and borrows money here.
public class ShopComputer : ShopObject
{
    public override string GetPrompt(ShopManager shop) => "Use the computer";

    public override void Interact(ShopManager shop)
    {
        shop.ShowScreen(this, new ComputerScreen(shop));
    }
}
