using System;
using System.Collections.Generic;
using System.Linq;

// One thing a vampire with a job asks for today. The player may give it or ignore it.
public class StaffNeed
{
    private const int RandomIndex = -3;     // see GameState.RandomFor

    public CharacterInfo vampire;
    public string itemId;
    public float askAt;         // seconds after opening
    public bool isMet;

    // Who asks for what today. Decided by the seed and the day.
    public static List<StaffNeed> ForToday(GameState state, List<CharacterInfo> staff, float openSeconds)
    {
        List<StaffNeed> needs = new List<StaffNeed>();
        Random random = state.RandomFor(RandomIndex);
        foreach (CharacterInfo c in staff.Where(c => c.HasShopJob).OrderBy(c => c.folderName, StringComparer.Ordinal))
        {
            List<string> known = c.needs.Where(id => ItemDatabase.Get(id) != null).ToList();     // ShopManager reports the others
            if (known.Count == 0) continue;
            // always the same amount of random numbers, so one vampire's luck does not change the others
            bool asks = random.NextDouble() < GameDefaults.Current.staff.needChance;
            string itemId = known[random.Next(known.Count)];
            float askAt = openSeconds * 0.6f * (float)random.NextDouble();      // early enough to react
            if (asks) needs.Add(new StaffNeed { vampire = c, itemId = itemId, askAt = askAt });
        }
        return needs;
    }
}
