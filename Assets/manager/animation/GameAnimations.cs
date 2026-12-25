using System.Collections.Generic;
using UnityEngine;

// Plays the moments of StreamingAssets/Json/animations.json. Only for the eyes: the rules of the game never wait for it.
//
//   GameAnimations.Play("item_sold", counter, null, "+15");            a person or thing in the shop
//   GameAnimations.Play("item_taken", shelf, customer, null, bread);   effects can fly to a target
//   GameAnimations.PlayAndRemove("customer_leaves", customer);         right before the object disappears
//   GameAnimations.PlayOnScreen("tool_used", new Vector2(590, 300));   on the 1280 x 720 screen of PackUI
//   PackUI.DrawMoved(GameAnimations.GetPose("window_opens", seconds), pivot, () => ...);      in OnGUI
//
// A new moment needs an entry in the JSON file. The game time counts, so everything stands still in the pause menu.
public class GameAnimations : MonoBehaviour
{
    private const float FlashSeconds = 0.5f;
    private const float FlashAlpha = 0.45f;
    private const float PixelsPerUnit = 100;        // on the 1280 x 720 screen

    private class Effect
    {
        public EffectData data;
        public MotionData motion;
        public Texture2D picture;
        public string text;
        public Color color;
        public bool isOnScreen;
        public Transform source;                    // the effect moves along with it, null = stays where it started
        public Vector3 offset;                      // from the source
        public Vector3 from;                        // in the world, or on the screen
        public Transform target;                    // null = does not fly
        public Vector3 to;                          // where the target was last seen
        public float age;                           // below 0 = has not started

        public float Seconds => motion == null ? 1 : motion.Seconds;
    }

    private static GameAnimations worldEffects;     // behind the windows
    private static GameAnimations screenEffects;    // in front of them

    private readonly List<Effect> effects = new List<Effect>();
    private Color flashColor;
    private float flashLeft;

    // ---- playing ----

    // value fills in {value}, item fills in "{item}"
    public static void Play(string moment, Component at, Component target = null, string value = null, ItemInfo item = null)
    {
        MomentData data = AnimationData.Current.GetMoment(moment);
        if (data == null || at == null) return;
        MotionData motion = AnimationData.Current.GetMotion(data.motion);
        if (motion != null && at.GetComponent<SpriteRenderer>() != null) MotionPlayer.For(at.gameObject).Play(motion);
        AddEffects(data, at.transform, at.transform.position, target, value, item);
    }

    public static void PlayOnScreen(string moment, Vector2 place, string value = null, ItemInfo item = null)
    {
        MomentData data = AnimationData.Current.GetMoment(moment);
        if (data != null) AddEffects(data, null, place, null, value, item, true);
    }

    // Plays with a copy of the picture, so the object can be destroyed or hidden right away
    public static void PlayAndRemove(string moment, Component at)
    {
        MomentData data = AnimationData.Current.GetMoment(moment);
        if (data == null) return;
        AddEffects(data, null, at.transform.position, null, null, null);
        MotionData motion = AnimationData.Current.GetMotion(data.motion);
        SpriteRenderer picture = at.GetComponent<SpriteRenderer>();
        if (motion == null || picture == null || picture.sprite == null) return;

        SpriteRenderer copy = new GameObject(at.name + " (leaving)").AddComponent<SpriteRenderer>();
        copy.transform.position = at.transform.position;
        copy.sprite = picture.sprite;
        copy.sharedMaterial = picture.sharedMaterial;
        copy.flipX = picture.flipX;
        copy.color = picture.color;
        copy.sortingLayerID = picture.sortingLayerID;
        copy.sortingOrder = picture.sortingOrder;
        MotionPlayer.For(copy.gameObject).Play(motion);
        Destroy(copy.gameObject, motion.Seconds / AnimationData.Current.speed);
    }

    // ---- for things that are drawn in OnGUI ----

    // How the moment looks this many seconds after its start. Below 0 = the first key.
    // A motion that does not loop stays at its last key.
    public static MotionPose GetPose(string moment, float seconds)
    {
        AnimationData all = AnimationData.Current;
        return all.GetMotion(all.GetMoment(moment)?.motion)?.PoseAt(seconds * all.speed) ?? MotionPose.Still;
    }

    // How long the motion of a moment takes, 0 = it has none
    public static float GetSeconds(string moment)
    {
        AnimationData all = AnimationData.Current;
        MotionData motion = all.GetMotion(all.GetMoment(moment)?.motion);
        return motion == null ? 0 : motion.Seconds / all.speed;
    }

    // ---- effects ----

    private static void AddEffects(MomentData moment, Transform source, Vector3 from, Component target, string value, ItemInfo item, bool isOnScreen = false)
    {
        if (!string.IsNullOrEmpty(moment.flashColor) && ColorUtility.TryParseHtmlString(moment.flashColor, out Color flash))
        {
            GetPlayer(true).flashColor = flash;
            GetPlayer(true).flashLeft = FlashSeconds;
        }
        foreach (EffectData data in moment.effects)
        {
            bool flies = data.fliesToTarget && target != null;
            for (int i = 0; i < Mathf.Max(1, data.count); i++)
            {
                Effect effect = new Effect
                {
                    data = data,
                    motion = AnimationData.Current.GetMotion(data.motion),
                    picture = GetPicture(data, item),
                    text = (data.text ?? "").Replace("{value}", value ?? "").Replace("{item}", item == null ? "" : item.name),
                    color = ColorUtility.TryParseHtmlString(data.color, out Color color) ? color : Color.white,
                    isOnScreen = isOnScreen,
                    source = source,
                    target = flies ? target.transform : null,
                    age = -data.delay * (i + 1)
                };
                // up is minus on the screen
                Vector3 offset = new Vector3(Random.Range(-data.spread, data.spread), data.height);
                effect.offset = offset;
                effect.from = isOnScreen ? from + new Vector3(offset.x, -offset.y) * PixelsPerUnit : from + offset;
                effect.to = flies ? target.transform.position + Vector3.up * data.height : effect.from;
                if (effect.picture != null || effect.text != "") GetPlayer(isOnScreen).effects.Add(effect);
            }
        }
    }

    private static Texture2D GetPicture(EffectData data, ItemInfo item)
    {
        if (string.IsNullOrEmpty(data.picture)) return null;
        return data.picture == "{item}" ? item?.Picture : GamePictures.Get("Effects/" + data.picture);
    }

    private static GameAnimations GetPlayer(bool isOnScreen)
    {
        GameAnimations player = isOnScreen ? screenEffects : worldEffects;
        if (player != null) return player;          // Unity makes it null when the scene changes
        player = new GameObject(isOnScreen ? "Screen effects" : "World effects").AddComponent<GameAnimations>();
        if (isOnScreen) screenEffects = player;
        else worldEffects = player;
        return player;
    }

    void Update()
    {
        float seconds = Time.deltaTime * AnimationData.Current.speed;
        flashLeft -= seconds;
        foreach (Effect effect in effects)
        {
            effect.age += seconds;
            if (effect.source != null) effect.from = effect.source.position + effect.offset;
            if (effect.target != null) effect.to = effect.target.position + Vector3.up * effect.data.height;
            else if (effect.source != null) effect.to = effect.from;
        }
        effects.RemoveAll(e => e.age >= e.Seconds);
    }

    void OnGUI()
    {
        GUI.depth = this == screenEffects ? -50 : 50;       // the pause menu has -100, the other screens 0
        if (Event.current.type != EventType.Repaint) return;        // after the depth, Unity needs it in every event
        foreach (Effect effect in effects)
        {
            if (effect.age >= 0) Draw(effect);
        }
        if (flashLeft <= 0) return;
        Color flash = flashColor;
        flash.a = FlashAlpha * flashLeft / FlashSeconds;
        PackUI.DrawShade(flash);
    }

    private static void Draw(Effect effect)
    {
        Vector3 position = Vector3.Lerp(effect.from, effect.to, Mathf.SmoothStep(0, 1, effect.age / effect.Seconds));
        Vector2 place = effect.isOnScreen ? (Vector2)position : PackUI.PlaceOf(position);
        float size = effect.data.Size;
        MotionPose pose = effect.motion == null ? MotionPose.Still : effect.motion.PoseAt(effect.age);
        PackUI.DrawMoved(pose, place, () =>
        {
            if (effect.picture != null) PackUI.DrawPicture(new Rect(place.x - size / 2, place.y - size / 2, size, size), effect.picture);
            if (effect.text == "") return;
            if (effect.data.isStamp) PackUI.DrawStamp(StampRect(place, size, effect.text), effect.text, effect.color, Mathf.RoundToInt(size));
            else PackUI.DrawFloatingText(place, effect.text, Mathf.RoundToInt(size), effect.color);
        });
    }

    private static Rect StampRect(Vector2 center, float size, string text)
    {
        float width = size * (text.Length * 0.8f + 1.5f);
        return new Rect(center.x - width / 2, center.y - size, width, size * 2);
    }
}
