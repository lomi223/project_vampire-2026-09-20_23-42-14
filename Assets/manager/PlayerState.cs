using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class ItemCount
{
    public string id;
    public int count;
}

// What changes for the player during a game: money, items, serums taken and upgrades.
// Holds only simple data, because SaveGames writes it to a file as JSON.
[System.Serializable]
public class PlayerState
{
    public int money;
    public List<ItemCount> held = new List<ItemCount>();        // goods, tools and serums not taken yet
    public List<ItemCount> active = new List<ItemCount>();      // serums taken, upgrades and furniture bought

    public static PlayerState NewGame()
    {
        return new PlayerState { money = GameDefaults.Current.player.startMoney };
    }

    // ---- values used by the game ----

    public float Speed => GameDefaults.Current.player.speed.AtLevel(GetStatLevel("speed")) * GameEvents.Factor("player_speed");
    public int Charm => GameDefaults.Current.player.charm.CountAtLevel(GetStatLevel("charm"));
    public int BonusPerVampire => GameDefaults.Current.night.bonusPerVampire + GameDefaults.Current.night.bonusIncrease * GetStatLevel("bonus");
    public int FilesPerNight => GameDefaults.Current.night.filesPerNight.CountAtLevel(GetStatLevel("filesPerNight"));

    // For the strong vampires' comments. Changes nothing else.
    public int SerumsTaken => active.Where(a => ItemDatabase.Get(a.id) is SerumInfo).Sum(a => a.count);

    // Levels from every serum taken and upgrade bought for this stat
    public int GetStatLevel(string stat)
    {
        int level = 0;
        foreach (ItemCount a in active)
        {
            if (ItemDatabase.Get(a.id) is StatItemInfo item && item.stat == stat) level += item.levels * a.count;
        }
        return level;
    }

    // ---- resident files ----

    public bool FileShows(string field)
    {
        if (field == "name" || GameDefaults.Current.night.startFileFields.Contains(field) || GameEvents.ShowsField(field)) return true;
        return active.Any(a => ItemDatabase.Get(a.id) is UpgradeInfo upgrade && upgrade.unlockFileFields.Contains(field));
    }

    // A clue only helps if the file shows the field it differs from.
    // Check this before choosing tonight's vampires, so none of them is impossible to find.
    public bool CanBeFound(ResidentInfo vampire)
    {
        return vampire.clues.Any(clue => FileShows(clue.field));
    }

    // ---- buying and using ----

    public int HeldCount(string id) => CountIn(held, id);

    // Held and used together. Decides the next price and the limit.
    public int OwnedCount(string id) => CountIn(held, id) + CountIn(active, id);

    public int NextPrice(ItemInfo item) => PriceOfMany(item, 1);

    public bool IsSoldOut(ItemInfo item) => item.maxCount > 0 && OwnedCount(item.id) >= item.maxCount;

    public int PriceOfMany(ItemInfo item, int amount)
    {
        int count = OwnedCount(item.id);
        float factor = GameEvents.Factor("buy_price", item.id);
        if (item.seller == "supplier") factor *= 1 - System.Math.Min(0.9f, GameDefaults.Current.player.bargain.AtLevel(GetStatLevel("bargain")));
        if (factor == 1) return item.PriceOfMany(count, amount);
        int total = 0;
        for (int i = 0; i < amount; i++) total += System.Math.Max(1, (int)System.Math.Round(item.PriceAt(count + i) * (double)factor));
        return total;
    }

    public bool CanBuy(ItemInfo item, int amount = 1)
    {
        if (amount <= 0 || item.maxCount > 0 && OwnedCount(item.id) + amount > item.maxCount) return false;
        return money >= PriceOfMany(item, amount);
    }

    // The most the player can buy at once, never more than limit
    public int MostAffordable(ItemInfo item, int limit)
    {
        int amount = 0;
        while (amount < limit && CanBuy(item, amount + 1)) amount++;
        return amount;
    }

    public bool Buy(ItemInfo item, int amount = 1)
    {
        if (!CanBuy(item, amount)) return false;
        money -= PriceOfMany(item, amount);
        Change(item is UpgradeInfo || item is FurnitureInfo ? active : held, item.id, amount);
        return true;
    }

    public bool TakeSerum(SerumInfo serum)
    {
        if (!RemoveHeld(serum.id)) return false;
        Change(active, serum.id, 1);
        return true;
    }

    // For give:<id> and take:<id> in dialogue, and for goods put on a shelf
    public void AddHeld(string id) => Change(held, id, 1);

    public bool RemoveHeld(string id)
    {
        if (HeldCount(id) == 0) return false;
        Change(held, id, -1);
        return true;
    }

    private static int CountIn(List<ItemCount> list, string id)
    {
        ItemCount entry = list.Find(i => i.id == id);
        return entry == null ? 0 : entry.count;
    }

    private static void Change(List<ItemCount> list, string id, int amount)
    {
        ItemCount entry = list.Find(i => i.id == id);
        if (entry == null)
        {
            entry = new ItemCount { id = id };
            list.Add(entry);
        }
        entry.count += amount;
        if (entry.count <= 0) list.Remove(entry);
    }
}
