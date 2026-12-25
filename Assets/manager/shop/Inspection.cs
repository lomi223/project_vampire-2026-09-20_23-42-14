using System;

public enum InspectionStage
{
    Waiting,        // comes later today
    Announced,      // the player has time to hide the vampires
    AtDoor,         // time is up, ShopManager lets the inspector in
    Inside,
    Over            // left, or does not come today
}

// The rules of the inspector's visit on one shop day. Knows nothing about the scene.
public class Inspection
{
    private const int RandomIndex = -2;     // see GameState.RandomFor

    public InspectionStage Stage { get; private set; } = InspectionStage.Over;
    public float SecondsLeft { get; private set; }          // until the next stage
    public CharacterInfo Seen { get; private set; }         // the vampire who was not hidden, null = nobody

    // From the warning until the inspector has left
    public bool IsActive => Stage != InspectionStage.Waiting && Stage != InspectionStage.Over;

    private static InspectorDefaults Settings => GameDefaults.Current.inspector;

    // Decided by the seed and the day
    public Inspection(GameState state, float openSeconds)
    {
        Random random = state.RandomFor(RandomIndex);
        bool comes = random.NextDouble() < GameEvents.Get("inspector_chance", Settings.chancePerDay);
        float part = 0.2f + 0.5f * (float)random.NextDouble();      // not right after opening, not at the very end
        if (!comes || state.day < Settings.firstDay) return;
        Stage = InspectionStage.Waiting;
        SecondsLeft = openSeconds * part;
    }

    public void Tick(float deltaTime)
    {
        if (Stage != InspectionStage.Waiting && Stage != InspectionStage.Announced) return;
        SecondsLeft -= deltaTime;
        if (SecondsLeft > 0) return;
        if (Stage == InspectionStage.Waiting)
        {
            Stage = InspectionStage.Announced;
            SecondsLeft = Settings.warningSeconds;
        }
        else Stage = InspectionStage.AtDoor;
    }

    // The shop closed early. After the warning the inspector comes anyway, so closing is no way out.
    public void CancelIfNotAnnounced()
    {
        if (Stage == InspectionStage.Waiting) Stage = InspectionStage.Over;
    }

    // True once, when the inspector should come in
    public bool TryEnter()
    {
        if (Stage != InspectionStage.AtDoor) return false;
        Stage = InspectionStage.Inside;
        return true;
    }

    // False if the inspector is not looking, or has already seen someone
    public bool See(CharacterInfo vampire)
    {
        if (Stage != InspectionStage.Inside || Seen != null) return false;
        Seen = vampire;
        return true;
    }

    public void Leave() => Stage = InspectionStage.Over;
}
