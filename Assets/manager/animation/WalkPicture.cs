using UnityEngine;

// Chooses the picture of a person in the shop from the states in their JSON: "default" while standing,
// "walk" while walking. "walk_right", "walk_left", "walk_up" and "walk_down" are used for that direction if they exist.
// Somebody with the state "InShop" has other clothes in the shop: "InShop" instead of "default", "InShop_walk" instead of "walk"...
public class WalkPicture
{
    public const string Standing = "default";
    public const string Walking = "walk";
    public const string InShop = "InShop";

    private readonly CharacterInfo character;
    private readonly float pixelsPerUnit;
    private readonly string standing;
    private readonly string prefix;     // of the walking states
    private string state;
    private float seconds;              // since this state is shown
    private bool looksLeft;             // the last side they walked to

    public string State => state;
    public bool IsMirrored { get; private set; }
    public bool IsDrawnWalk { get; private set; }       // walks with a picture of its own

    public WalkPicture(CharacterInfo character, float pixelsPerUnit)
    {
        this.character = character;
        this.pixelsPerUnit = pixelsPerUnit;
        standing = StandingState(character);
        prefix = standing == InShop ? InShop + "_" : "";
        state = standing;
    }

    // Which picture somebody has in the shop while they stand
    public static string StandingState(CharacterInfo character) =>
        character.Images.Exists(i => i.state == InShop) ? InShop : Standing;

    // Call every frame. step = how far they moved, zero = keeps the direction.
    // null = there is no picture for this, which was reported when the person came in
    public Sprite Next(bool isWalking, Vector2 step, float deltaTime)
    {
        string before = state;
        if (!isWalking || AnimationData.Current.speed <= 0) Use(standing, false);
        else if (step != Vector2.zero) ChooseWalk(step);
        seconds = state == before ? seconds + deltaTime : 0;
        return !Has(state) ? null : CharacterSprites.Get(character, state, pixelsPerUnit, seconds);
    }

    private void ChooseWalk(Vector2 step)
    {
        // a bit more than half, or somebody who walks exactly diagonally changes their picture all the time
        bool isSideways = Mathf.Abs(step.x) >= Mathf.Abs(step.y) * 0.9f;
        if (step.x != 0) looksLeft = step.x < 0;
        string upOrDown = prefix + (step.y > 0 ? "walk_up" : "walk_down");
        if (!isSideways && Has(upOrDown)) Use(upOrDown, false);
        else if (isSideways && UseSide()) { }
        else if (Has(prefix + Walking)) Use(prefix + Walking, false);
        else if (!UseSide()) Use(standing, false);
    }

    // One side is enough, the other one is its mirror image
    private bool UseSide()
    {
        string side = prefix + (looksLeft ? "walk_left" : "walk_right");
        string otherSide = prefix + (looksLeft ? "walk_right" : "walk_left");
        if (Has(side)) Use(side, false);
        else if (Has(otherSide)) Use(otherSide, true);
        else return false;
        return true;
    }

    private bool Has(string name) => character.Images.Exists(i => i.state == name);

    private void Use(string newState, bool mirrored)
    {
        state = newState;
        IsMirrored = mirrored;
        IsDrawnWalk = newState != standing;
    }
}
