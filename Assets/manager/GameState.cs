using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What is on one shelf. A shelf holds one kind of goods at a time.
[System.Serializable]
public class ShelfStock
{
    public string shelfId;
    public string itemId;
    public int count;

    // Moves goods from the player's storage to the shelf until it is full. Returns how many were moved.
    public int Fill(PlayerState player, string newItemId, int capacity)
    {
        if (!(ItemDatabase.Get(newItemId) is GoodsInfo)) return 0;
        if (count > 0 && itemId != newItemId) Clear(player);
        itemId = newItemId;
        int moved = 0;
        while (count < capacity && player.RemoveHeld(itemId))
        {
            count++;
            moved++;
        }
        return moved;
    }

    // Puts everything back in the player's storage
    public void Clear(PlayerState player)
    {
        for (; count > 0; count--) player.AddHeld(itemId);
        itemId = null;
    }

    public bool TakeOne()
    {
        if (count <= 0) return false;
        count--;
        return true;
    }
}

// What the player asks for one kind of goods
[System.Serializable]
public class ItemPrice
{
    public string itemId;
    public int price;
}

// Money from the bank. Each loan has its own due day.
[System.Serializable]
public class Loan
{
    public int amount;
    public int dayTaken;

    public int DueDay => dayTaken + GameDefaults.Current.loan.daysToPay;

    // The amount and the interest until this day
    public int OwedOn(int day)
    {
        return amount + Mathf.RoundToInt(amount * GameDefaults.Current.loan.dailyInterestRate * (day - dayTaken));
    }
}

public enum CharacterFate
{
    Free,
    TurnedIn,       // taken by the organization
    Signed          // works for the player
}

// A tool the player used on one character
[System.Serializable]
public class ToolUse
{
    public string tool;                 // item id
    public string note;                 // for the file, can be empty
}

// What the player did with one character so far
[System.Serializable]
public class CharacterState
{
    public string id;                   // folderName
    public int likeability;             // 0 to 100
    public int visits;
    public List<string> heard = new List<string>();     // file fields they already talked about, see Clue.Fields
    public List<ToolUse> toolUses = new List<ToolUse>();    // one for each tool
    public CharacterFate fate;
    public List<string> stoppedJobs = new List<string>();   // staff only: jobs from shopEffects they should not do

    public bool DoesJob(string job) => !stoppedJobs.Contains(job);

    public void SetJob(string job, bool on)
    {
        stoppedJobs.Remove(job);
        if (!on) stoppedJobs.Add(job);
    }

    public void ChangeLikeability(int amount)
    {
        likeability = Mathf.Clamp(likeability + amount, 0, 100);
    }

    // A new note replaces the old one, but using the tool again without a note keeps it
    public void AddToolUse(string tool, string note)
    {
        ToolUse use = toolUses.Find(u => u.tool == tool);
        if (use == null)
        {
            use = new ToolUse { tool = tool };
            toolUses.Add(use);
        }
        if (!string.IsNullOrEmpty(note)) use.note = note;
    }
}

// Everything that has to survive from the shop phase to the night phase and to the next day.
// Holds only simple data, because SaveGames writes it to a file as JSON.
[System.Serializable]
public class GameState
{
    private static GameState current;
    public static GameState Current
    {
        get
        {
            if (current == null) current = NewGame(System.Environment.TickCount);
            return current;
        }
    }

    public int seed;
    public int day = 1;
    public int shopLevel;
    public PlayerState player;
    public List<ShelfStock> shelves = new List<ShelfStock>();
    public List<ItemPrice> prices = new List<ItemPrice>();                  // only goods with a changed price
    public List<Loan> loans = new List<Loan>();
    public List<CharacterState> characters = new List<CharacterState>();
    public List<string> flags = new List<string>();                         // set by dialogue
    public List<EventRecord> events = new List<EventRecord>();              // special events that happened
    public int humansTurnedIn;
    public int timesVampiresSeen;       // inspector visits where a vampire was not hidden
    public int finalDay;                // the story ends after this night, 0 = not known yet

    public static GameState NewGame(int seed)
    {
        return new GameState
        {
            seed = seed,
            shopLevel = GameDefaults.Current.shop.startLevel,
            player = PlayerState.NewGame()
        };
    }

    // For "play again" after an ending
    public static void StartNewGame()
    {
        current = NewGame(System.Environment.TickCount);
    }

    // From a save file
    public static void GoOnWith(GameState saved)
    {
        current = saved;
    }

    public ShelfStock GetShelf(string shelfId)
    {
        ShelfStock shelf = shelves.Find(s => s.shelfId == shelfId);
        if (shelf == null)
        {
            shelf = new ShelfStock { shelfId = shelfId };
            shelves.Add(shelf);
        }
        return shelf;
    }

    // Most goods on this shelf, or in the furniture with this id
    public int CapacityOf(string shelfId)
    {
        LevelValue capacity = ItemDatabase.Get(shelfId) is StorageInfo storage ? storage.capacity : GameDefaults.Current.shop.shelfCapacity;
        return capacity.CountAtLevel(shopLevel);
    }

    public bool Owns(string furnitureId) => player.OwnedCount(furnitureId) > 0;

    // False for goods that need furniture the player does not have, so customers do not ask for them yet
    public bool CanOffer(string itemId)
    {
        if (!(ItemDatabase.Get(itemId) is GoodsInfo goods)) return true;
        if (goods.onlyIfOnShelf && !shelves.Exists(s => s.itemId == itemId && s.count > 0)) return false;
        return string.IsNullOrEmpty(goods.storedIn) || Owns(goods.storedIn);
    }

    // ---- shop level ----

    public int ShopUpgradePrice => GameDefaults.Current.shop.upgradePrice.CountAtLevel(shopLevel);

    public bool IsShopMaxLevel => GameDefaults.Current.shop.maxLevel > 0 && shopLevel >= GameDefaults.Current.shop.maxLevel;

    public bool UpgradeShop()
    {
        if (IsShopMaxLevel || player.money < ShopUpgradePrice) return false;
        player.money -= ShopUpgradePrice;
        shopLevel++;
        return true;
    }

    // ---- prices ----

    public int PriceOf(GoodsInfo goods)
    {
        ItemPrice changed = prices.Find(p => p.itemId == goods.id);
        return changed == null ? goods.sellPrice : changed.price;
    }

    public int HighestPrice(GoodsInfo goods) =>
        Mathf.Max(goods.sellPrice, Mathf.RoundToInt(goods.sellPrice * GameDefaults.Current.pricing.highestPrice));

    public void SetPrice(GoodsInfo goods, int price)
    {
        prices.RemoveAll(p => p.itemId == goods.id);
        price = Mathf.Clamp(price, 1, HighestPrice(goods));
        if (price != goods.sellPrice) prices.Add(new ItemPrice { itemId = goods.id, price = price });
    }

    // 0 to 1: how likely a customer who wants these goods takes them at the current price
    // customerImpact = how much this customer cares about prices, see CustomerInfo.priceImpact
    public float ChanceToBuy(GoodsInfo goods, float customerImpact = 1)
    {
        float difference = PriceOf(goods) / (goods.sellPrice * GameEvents.Factor("pay_more", goods.id)) - 1;
        return GameDefaults.Current.pricing.ChanceAt(1 + difference * goods.priceImpact * customerImpact);
    }

    // ---- characters and story ----

    public CharacterState GetCharacter(CharacterInfo character)
    {
        CharacterState found = characters.Find(c => c.id == character.folderName);
        if (found == null)
        {
            found = new CharacterState { id = character.folderName };
            if (character is ResidentInfo resident) found.likeability = resident.startLikeability;
            characters.Add(found);
        }
        return found;
    }

    // Only vampires stay with the organization, so this is also the number of vampires turned in
    public int VampiresTurnedIn => characters.Count(c => c.fate == CharacterFate.TurnedIn);

    // The resident talked about it, it does not match, and the file lets the player see that
    public bool HasFoundClue(ResidentInfo resident, string field)
    {
        return resident.HasClue(field) && player.FileShows(field) && GetCharacter(resident).heard.Contains(field);
    }

    public bool HasFlag(string flag) => flags.Contains(flag);

    public void SetFlag(string flag, bool on)
    {
        if (!on) flags.Remove(flag);
        else if (!flags.Contains(flag)) flags.Add(flag);
    }

    // ---- loans ----

    // How much more the bank lends. Paying a loan back makes room again.
    public int CreditLeft => GameDefaults.Current.loan.maxTotal - loans.Sum(l => l.amount);

    // What has to be paid at the end of today
    public int LoansDueToday => loans.Where(l => l.DueDay <= day).Sum(l => l.OwedOn(day));

    public bool Borrow(int amount)
    {
        if (amount <= 0 || amount > CreditLeft) return false;
        loans.Add(new Loan { amount = amount, dayTaken = day });
        player.money += amount;
        return true;
    }

    // Can be done before the due day, to save interest
    public bool Repay(Loan loan)
    {
        if (!loans.Contains(loan) || player.money < loan.OwedOn(day)) return false;
        player.money -= loan.OwedOn(day);
        loans.Remove(loan);
        return true;
    }

    // Random numbers that depend only on the seed, the day and the index (e.g. "customer number 5 of today").
    // What the player does can not change them, so the same seed gives the same customers.
    // Used so far: 1, 2, 3... customers, -1 night files, -2 inspector, -3 staff needs, -4 shop events, -5 night events, -9 tip jar, -10 and below special customers
    public System.Random RandomFor(int index)
    {
        unchecked
        {
            uint hash = (uint)seed;
            foreach (int value in new[] { day, index })
            {
                // mixes the bits, because System.Random gives similar numbers for similar seeds
                hash = (hash ^ (uint)value) * 0x9E3779B1u;
                hash ^= hash >> 15;
                hash *= 0x85EBCA77u;
                hash ^= hash >> 13;
            }
            return new System.Random((int)hash);
        }
    }

    // Domain reload is off in this project, so the last game has to be cleared by hand.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Clear()
    {
        current = null;
    }
}
