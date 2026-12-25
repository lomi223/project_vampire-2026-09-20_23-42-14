using System;
using System.Collections.Generic;
using System.Linq;

// What a customer says or causes at one moment of the visit, written in the customer's JSON.
// A customer has a list of these. The first one that fits the moment and whose condition is true happens.
// Conditions and effects are the same as in dialogue, see DialogueTerm.
[Serializable]
public class CustomerReaction
{
    public const string Enter = "enter";                        // comes in
    public const string SoldOut = "soldOut";                    // no shelf has what they want
    public const string TooExpensive = "tooExpensive";
    public const string Paid = "paid";                          // the last item was scanned
    public const string TiredOfWaiting = "tiredOfWaiting";      // leaves the line without paying
    public const string Steal = "steal";                        // starts running to the door
    public const string Caught = "caught";                      // the player stopped them
    public const string Escape = "escape";                      // got away with the goods
    public const string Leave = "leave";                        // walks to the door

    // A new moment needs a name here and a call of React in ShopCustomer
    public static readonly List<string> Moments = new List<string>
    {
        Enter, SoldOut, TooExpensive, Paid, TiredOfWaiting, Steal, Caught, Escape, Leave
    };

    public string when;                 // one of Moments
    public string condition;            // e.g. "like>=30", empty = always
    public List<string> lines = new List<string>();     // one of them is said, {item} and {price} are filled in. Empty = says nothing
    public string effect;               // e.g. "money+30;like+10"
    public float customerRate;          // 1.5 = 50% more other customers come, 0.5 = half as many, 0 = no change
    public float rateSeconds;           // how long customerRate works, 0 = until this customer has left

    public bool IsTrue(GameState state, CharacterInfo character)
    {
        return DialogueTerm.ParseConditions(condition, new List<string>()).All(c => c.IsTrue(state, character));
    }

    public void Validate(List<string> errors)
    {
        List<string> problems = new List<string>();
        if (!Moments.Contains(when)) problems.Add($"unknown moment, use one of: {string.Join(", ", Moments)}");
        DialogueTerm.CheckOutsideDialogue(condition, effect, problems);
        if (customerRate < 0) problems.Add("customerRate can not be below 0");
        if (rateSeconds < 0) problems.Add("rateSeconds can not be below 0");
        errors.AddRange(problems.Select(p => $"reaction '{when}': {p}"));
    }

    // Problems that only show together with the items
    public void CheckReferences(List<string> errors)
    {
        List<string> ignored = new List<string>();      // Validate has reported these
        foreach (DialogueTerm term in DialogueTerm.ParseConditions(condition, ignored).Concat(DialogueTerm.ParseEffects(effect, ignored)))
            DialogueFile.CheckReferences(term, $"reaction '{when}'", errors);
    }
}
