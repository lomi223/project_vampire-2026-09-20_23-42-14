using System.Collections.Generic;
using UnityEngine;

// Customers wait here in a line. Each interaction scans one item of the first customer.
public class Counter : ShopObject
{
    public Vector2Int lineDirection = Vector2Int.down;      // the line starts one cell from the counter and grows this way

    private readonly List<ShopCustomer> line = new List<ShopCustomer>();

    public bool HasLine => line.Count > 0;
    public Vector2Int FirstPlace => Cells[0] + lineDirection;

    public void Join(ShopCustomer customer) => line.Add(customer);
    public void Leave(ShopCustomer customer) => line.Remove(customer);

    // If the line is longer than the free floor, the last customers share a cell.
    public Vector2Int PlaceOf(ShopCustomer customer, ShopMap map)
    {
        Vector2Int place = FirstPlace;
        for (int i = line.IndexOf(customer); i > 0 && map.IsWalkable(place + lineDirection); i--)
        {
            place += lineDirection;
        }
        return place;
    }

    private ShopCustomer ReadyCustomer => line.Count > 0 && line[0].IsWaiting ? line[0] : null;

    public override string GetPrompt(ShopManager shop)
    {
        ShopCustomer customer = ReadyCustomer;
        return customer == null ? "Nobody is waiting" : $"Scan item ({customer.ItemsLeft} left)";
    }

    public override void Interact(ShopManager shop)
    {
        ShopCustomer customer = ReadyCustomer;
        if (customer == null) return;
        ItemInfo item = customer.NextItem;
        int price = customer.ScanOne();
        shop.Day.SellOne(price);
        GameAnimations.Play("item_sold", this, null, price.ToString(), item);
        // the next customer moves up as soon as this one has paid
        if (customer.ItemsLeft == 0)
        {
            Leave(customer);
            shop.Day.Report.customersPaid++;
            customer.HasPaid();
            GameAnimations.Play("customer_paid", customer);
        }
    }
}
