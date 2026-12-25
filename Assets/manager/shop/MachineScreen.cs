using UnityEngine;

// The window of one machine: make more, and the price of what it makes.
public class MachineScreen : ShelfScreen
{
    private readonly MachineInfo machine;

    public MachineScreen(ShopManager shop, ShopMachine shelf) : base(shop, shelf)
    {
        machine = shelf.Machine;
    }

    protected override string Title => $"{machine.name}   {shelf.Stock.count} / {shelf.Capacity}";

    protected override void Build()
    {
        if (ItemDatabase.Get(machine.makes) is GoodsInfo goods) AddGoods(goods, 178);

        FurnitureDay day = shop.Day.Furniture;
        string from = ShopMachine.NameOf(machine.from);
        int held = Game.player.HeldCount(machine.from);
        const float y = 270;
        AddPicture(new Rect(Left, y + 4, 50, 50), ItemDatabase.Get(machine.from)?.Picture);
        AddLabel(new Rect(Left + 60, y + 2, 440, 26), $"1 {from} makes {machine.amount} in {machine.seconds:0.#} seconds", 17, TextAnchor.MiddleLeft, true);
        AddLabel(new Rect(Left + 60, y + 27, 440, 24), held > 0 ? $"In storage: {held}" : $"No {from} left, order it at the computer", 14);

        string text = day.IsWorking(machine) ? "Working" : !day.HasRoom(machine) ? "Full" : held == 0 ? "None left" : "Make";
        AddButton(new Rect(Left + 526, y + 10, Right - Left - 526, 38), text, () => day.StartBatch(machine), day.CanStartBatch(machine));
        if (day.IsWorking(machine)) AddMeter(new Rect(Left, y + 72, Right - Left, 10), day.PartDone(machine), new Color(0.35f, 0.8f, 0.45f));
    }
}
