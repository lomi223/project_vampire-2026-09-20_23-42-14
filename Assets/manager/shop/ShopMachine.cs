using UnityEngine;

// Makes goods from an ingredient. For customers and staff it is a shelf, so they need nothing new.
public class ShopMachine : Shelf
{
    private bool wasWorking;

    public MachineInfo Machine => (MachineInfo)Info;

    public override string GetPrompt(ShopManager shop)
    {
        FurnitureDay day = shop.Day.Furniture;
        string amount = $"{Stock.count}/{Capacity}";
        if (day.IsWorking(Machine)) return $"{Machine.name}: ready in {Mathf.CeilToInt(day.SecondsLeft(Machine))} s ({amount})";
        if (day.CanStartBatch(Machine)) return $"Make {Machine.amount} {NameOf(Machine.makes)} ({amount})";
        return day.HasRoom(Machine) ? $"{Machine.name}: needs {NameOf(Machine.from)} ({amount})" : $"{Machine.name}: full ({amount})";
    }

    public static string NameOf(string itemId) => ItemDatabase.Get(itemId)?.name ?? itemId;

    // Starts right away if it can, and opens the window for the price
    public override void Interact(ShopManager shop)
    {
        shop.Day.Furniture.StartBatch(Machine);
        shop.ShowScreen(this, new MachineScreen(shop, this));
    }

    public override void ShowState(ShopManager shop)
    {
        bool isWorking = shop.Day.Furniture.IsWorking(Machine);
        if (wasWorking && !isWorking) GameAnimations.Play("machine_ready", this, null, "+" + Machine.amount, ItemDatabase.Get(Machine.makes));
        wasWorking = isWorking;
    }

    public override float GetMeter(ShopManager shop) => shop.Day.Furniture.PartDone(Machine);
}
