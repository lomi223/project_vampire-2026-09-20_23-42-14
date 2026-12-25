using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the bought furniture does on one shop day: boosts, machines and the tip jar. Part of ShopDay, knows nothing about the scene.
// Nothing here has to be saved, because a save is always the start of a day. Goods in a machine are saved like goods on a shelf.
public class FurnitureDay
{
    private const int RandomIndex = -9;     // see GameState.RandomFor

    private class BoostState
    {
        public bool isOn;
        public float secondsLeft;           // while it is on
        public float restLeft;              // until it can be used again
        public int uses;
    }

    public int Tips { get; private set; }   // in the jar now

    private readonly GameState state;
    private readonly Dictionary<BoostInfo, BoostState> boosts = new Dictionary<BoostInfo, BoostState>();
    private readonly Dictionary<MachineInfo, float> batches = new Dictionary<MachineInfo, float>();     // seconds left
    private readonly System.Random tipRandom;

    public FurnitureDay(GameState state)
    {
        this.state = state;
        tipRandom = state.RandomFor(RandomIndex);
    }

    public void Tick(float deltaTime)
    {
        foreach (KeyValuePair<BoostInfo, BoostState> b in boosts)
        {
            if (!b.Value.isOn) b.Value.restLeft = Mathf.Max(0, b.Value.restLeft - deltaTime);
            else if (b.Key.seconds > 0 && (b.Value.secondsLeft -= deltaTime) <= 0) SwitchOff(b.Key);
        }
        foreach (MachineInfo machine in batches.Keys.ToList())
        {
            batches[machine] -= deltaTime;
            if (batches[machine] <= 0) FinishBatch(machine);
        }
    }

    // Machines finish what they started, so no ingredient is lost
    public void EndDay()
    {
        foreach (MachineInfo machine in batches.Keys.ToList()) FinishBatch(machine);
    }

    // From everything the player owns, always on
    public float MoreCustomersPerMinute => ItemDatabase.GetItems<FurnitureInfo>().Where(f => state.Owns(f.id)).Sum(f => f.moreCustomersPerMinute);

    // ---- boosts ----

    private BoostState StateOf(BoostInfo boost)
    {
        if (!boosts.TryGetValue(boost, out BoostState s)) boosts.Add(boost, s = new BoostState());
        return s;
    }

    public bool IsOn(BoostInfo boost) => StateOf(boost).isOn;
    public float RestLeft(BoostInfo boost) => StateOf(boost).restLeft;
    public bool IsUsedUp(BoostInfo boost) => boost.usesPerDay > 0 && StateOf(boost).uses >= boost.usesPerDay;

    // 1 = just started, 0 = off or without a time
    public float PartLeft(BoostInfo boost) => IsOn(boost) && boost.seconds > 0 ? StateOf(boost).secondsLeft / boost.seconds : 0;

    public bool CanSwitchOn(BoostInfo boost) =>
        !IsOn(boost) && RestLeft(boost) <= 0 && !IsUsedUp(boost) && state.player.money >= boost.costPerUse;

    public bool SwitchOn(BoostInfo boost)
    {
        if (!CanSwitchOn(boost)) return false;
        state.player.money -= boost.costPerUse;
        BoostState s = StateOf(boost);
        s.isOn = true;
        s.secondsLeft = boost.seconds;
        s.uses++;
        return true;
    }

    public void SwitchOff(BoostInfo boost)
    {
        BoostState s = StateOf(boost);
        if (!s.isOn) return;
        s.isOn = false;
        s.restLeft = boost.restSeconds;
    }

    // Everything that is on, multiplied. 1 = no change. type is one of FurnitureEffect.Types
    public float BoostOf(string type)
    {
        float value = 1;
        foreach (KeyValuePair<BoostInfo, BoostState> b in boosts)
        {
            if (!b.Value.isOn) continue;
            foreach (FurnitureEffect e in b.Key.effects)
            {
                if (e.type == type) value *= e.value;
            }
        }
        return value;
    }

    // ---- machines ----

    public bool IsWorking(MachineInfo machine) => batches.ContainsKey(machine);

    public float SecondsLeft(MachineInfo machine) => batches.TryGetValue(machine, out float left) ? left : 0;

    // 0 = just started, 1 = done
    public float PartDone(MachineInfo machine) => IsWorking(machine) && machine.seconds > 0 ? 1 - SecondsLeft(machine) / machine.seconds : 0;

    public bool HasRoom(MachineInfo machine) => state.GetShelf(machine.id).count < state.CapacityOf(machine.id);

    public bool CanStartBatch(MachineInfo machine) =>
        !IsWorking(machine) && HasRoom(machine) && state.player.HeldCount(machine.from) > 0;

    public bool StartBatch(MachineInfo machine)
    {
        if (!CanStartBatch(machine)) return false;
        state.player.RemoveHeld(machine.from);
        batches.Add(machine, machine.seconds);
        return true;
    }

    // What does not fit goes to the storage
    private void FinishBatch(MachineInfo machine)
    {
        batches.Remove(machine);
        for (int i = 0; i < machine.amount; i++) state.player.AddHeld(machine.makes);
        ShelfStock stock = state.GetShelf(machine.id);
        stock.Fill(state.player, machine.makes, state.CapacityOf(machine.id));
    }

    // ---- tips ----

    // For each scanned item
    public void AddTip(int price)
    {
        // always one random number for each item, so buying the jar changes nothing else
        double roll = tipRandom.NextDouble();
        foreach (TipJarInfo jar in ItemDatabase.GetItems<TipJarInfo>())
        {
            if (!state.Owns(jar.id) || roll >= jar.chance) continue;
            Tips = Math.Max(Tips, Math.Min(jar.room, Tips + Math.Max(1, Mathf.RoundToInt(price * jar.part))));
        }
    }

    public int TakeTips()
    {
        int tips = Tips;
        Tips = 0;
        return tips;
    }
}
