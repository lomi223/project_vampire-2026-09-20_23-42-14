using System;
using System.Collections.Generic;
using System.Linq;

// One special customer who comes today. They come on top of the normal customers.
public class SpecialVisit
{
    private const int RandomIndex = -10;    // who comes today. -11, -12... = what they do. See GameState.RandomFor

    public CustomerInfo customer;
    public float comeAt;                    // seconds after opening
    public Random random;                   // for this customer's choices

    // Who comes today, and when. Decided by the seed, the day and appearCondition.
    public static List<SpecialVisit> ForToday(GameState state, List<CustomerInfo> allCustomers, float openSeconds)
    {
        List<SpecialVisit> visits = new List<SpecialVisit>();
        List<(CustomerInfo customer, double luck)> coming = new List<(CustomerInfo, double)>();
        Random random = state.RandomFor(RandomIndex);
        foreach (CustomerInfo c in allCustomers.Where(c => c.isSpecial).OrderBy(c => c.folderName, StringComparer.Ordinal))
        {
            // always the same amount of random numbers, so one customer does not change the others
            double roll = random.NextDouble(), luck = random.NextDouble();
            // someone who always comes is important for the story, so they are chosen first
            if (roll < c.chancePerDay && CanAppear(state, c)) coming.Add((c, c.chancePerDay >= 1 ? 1 : luck));
        }
        int most = GameDefaults.Current.specialCustomers.mostPerDay;
        foreach (CustomerInfo c in coming.OrderByDescending(v => v.luck).Take(most).Select(v => v.customer))
        {
            Random own = state.RandomFor(RandomIndex - 1 - visits.Count);
            float part = 0.1f + 0.6f * (float)own.NextDouble();     // not right after opening, not at the very end
            visits.Add(new SpecialVisit { customer = c, comeAt = openSeconds * part, random = own });
        }
        return visits;
    }

    private static bool CanAppear(GameState state, CustomerInfo c)
    {
        return DialogueTerm.ParseConditions(c.appearCondition, new List<string>()).All(term => term.IsTrue(state, c));
    }
}
