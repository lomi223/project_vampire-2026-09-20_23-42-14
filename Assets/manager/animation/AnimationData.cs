using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// How something looks at one moment of a motion. Everything is a difference from standing still,
// so a value that is left out in the JSON changes nothing.
[Serializable]
public class MotionKey
{
    public float at;                    // seconds after the start
    public float x;                     // to the right. 1 = one floor tile in the shop, 100 pixels on a 1280 x 720 screen
    public float y;                     // up
    public float stretchX;              // 0.2 = 20% wider, -1 = no width left
    public float stretchY;              // 0.2 = 20% higher
    public float turn;                  // degrees, to the left
    public float fade;                  // 0 = visible, 1 = invisible
}

// The result of a motion, ready to use
public struct MotionPose
{
    public static readonly MotionPose Still = new MotionPose { scale = Vector2.one, alpha = 1 };

    public Vector2 move;
    public Vector2 scale;
    public float turn;
    public float alpha;

    public bool IsStill => move == Vector2.zero && scale == Vector2.one && turn == 0 && alpha == 1;

    // home = the localPosition while standing still
    public void ApplyTo(Transform target, Vector3 home)
    {
        target.localPosition = home + (Vector3)move;
        target.localRotation = Quaternion.Euler(0, 0, turn);
        target.localScale = new Vector3(scale.x, scale.y, 1);
    }
}

// A movement that can be used by many moments, e.g. "hop"
[Serializable]
public class MotionData
{
    public string name;
    public bool loops;                  // starts again after the last key
    public List<MotionKey> keys = new List<MotionKey>();    // from early to late

    public float Seconds => keys.Count == 0 ? 0 : keys[keys.Count - 1].at;

    // Before the first key and after the last key it looks like that key
    public MotionPose PoseAt(float seconds)
    {
        if (keys.Count == 0) return MotionPose.Still;
        if (loops && Seconds > 0) seconds = Mathf.Repeat(seconds, Seconds);
        int next = keys.FindIndex(k => k.at > seconds);
        MotionKey a = keys[next == -1 ? keys.Count - 1 : Mathf.Max(0, next - 1)];
        MotionKey b = keys[next == -1 ? keys.Count - 1 : next];
        float part = b.at > a.at ? Mathf.SmoothStep(0, 1, (seconds - a.at) / (b.at - a.at)) : 0;
        float Between(float from, float to) => from + (to - from) * part;
        return new MotionPose
        {
            move = new Vector2(Between(a.x, b.x), Between(a.y, b.y)),
            scale = new Vector2(1 + Between(a.stretchX, b.stretchX), 1 + Between(a.stretchY, b.stretchY)),
            turn = Between(a.turn, b.turn),
            alpha = 1 - Between(a.fade, b.fade)
        };
    }
}

// Pictures or words that fly up from someone or something, e.g. a coin
[Serializable]
public class EffectData
{
    public string picture;              // file in StreamingAssets/Effects, or "{item}" for the picture of the item
    public string text;                 // {value} is filled in by the game, e.g. the price
    public string color;                // of the text, "#RRGGBB"
    public bool isStamp;                // text with a frame, like a rubber stamp
    public float size;                  // height in pixels on a 1280 x 720 screen, 0 = 32 for a picture and 22 for text
    public float height;                // starts this far above the feet, 1 = one floor tile
    public string motion;               // also decides how long the effect is there
    public int count;                   // how many, 0 = one
    public float spread;                // each one starts up to this far to the side, 1 = one floor tile
    public float delay;                 // seconds before the first one, and between two of them
    public bool fliesToTarget;          // e.g. from the shelf to the customer

    public float Size => size > 0 ? size : string.IsNullOrEmpty(picture) ? 22 : 32;
}

// Something that happens in the game, and everything that can be seen of it
[Serializable]
public class MomentData
{
    public string name;                 // the code asks for this name
    public string motion;               // of the person or thing itself, empty = it does not move
    public string flashColor;           // "#RRGGBB" over the whole screen for a short time, empty = no flash
    public List<EffectData> effects = new List<EffectData>();
}

// All animations of the game, read from StreamingAssets/Json/animations.json.
// To play them, see GameAnimations.
[Serializable]
public class AnimationData
{
    public static AnimationData Current { get; private set; } = new AnimationData();

    public float speed;                 // 1 = normal, 2 = twice as fast, 0 = no animations
    public float lettersPerSecond;      // of conversations, 0 = the whole text at once
    public List<MotionData> motions = new List<MotionData>();
    public List<MomentData> moments = new List<MomentData>();

    private static readonly HashSet<string> reported = new HashSet<string>();

    // null = nothing to play
    public MotionData GetMotion(string name) => string.IsNullOrEmpty(name) ? null : motions.Find(m => m.name == name);

    public bool HasMoment(string name) => moments.Exists(m => m.name == name);

    // null = nothing to play. To switch one moment off, leave its entry in the file without motion and effects.
    public MomentData GetMoment(string name)
    {
        if (speed <= 0) return null;
        MomentData moment = moments.Find(m => m.name == name);
        if (moment == null && reported.Add(name)) Debug.LogWarning($"There is no moment '{name}' in animations.json");
        return moment;
    }

    // ---- loading ----

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Load()
    {
        reported.Clear();
        Current = new AnimationData();      // without the file the game works, but nothing moves
        string path = Path.Combine(Application.streamingAssetsPath, "Json", "animations.json");
        if (!File.Exists(path))
        {
            Debug.LogError("Could not find animations file at: " + path);
            return;
        }
        try
        {
            AnimationData loaded = JsonUtility.FromJson<AnimationData>(File.ReadAllText(path));
            if (loaded == null) throw new Exception("file is empty");
            Current = loaded;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Error] Could not load {path}: {e.Message}");
            return;
        }
        List<string> errors = new List<string>();
        Current.Validate(errors);
        foreach (string error in errors) Debug.LogError($"[Error] {error} in: {path}");
    }

    private void Validate(List<string> errors)
    {
        if (speed < 0) errors.Add("speed can not be below 0");
        if (lettersPerSecond < 0) errors.Add("lettersPerSecond can not be below 0");
        foreach (var same in motions.GroupBy(m => m.name).Where(g => g.Count() > 1)) errors.Add($"motion '{same.Key}' is there more than once");
        foreach (var same in moments.GroupBy(m => m.name).Where(g => g.Count() > 1)) errors.Add($"moment '{same.Key}' is there more than once");
        foreach (MotionData motion in motions)
        {
            if (motion.keys.Count == 0) errors.Add($"motion '{motion.name}' has no keys");
            for (int i = 1; i < motion.keys.Count; i++)
            {
                if (motion.keys[i].at <= motion.keys[i - 1].at) errors.Add($"motion '{motion.name}': 'at' must grow from key to key");
            }
        }
        foreach (MomentData moment in moments)
        {
            CheckMotion(moment.motion, moment.name, errors);
            CheckColor(moment.flashColor, moment.name, errors);
            foreach (EffectData effect in moment.effects)
            {
                if (string.IsNullOrEmpty(effect.picture) && string.IsNullOrEmpty(effect.text)) errors.Add($"moment '{moment.name}': an effect needs a picture or a text");
                CheckMotion(effect.motion, moment.name, errors);
                CheckColor(effect.color, moment.name, errors);
            }
        }
    }

    private void CheckMotion(string motion, string moment, List<string> errors)
    {
        if (!string.IsNullOrEmpty(motion) && GetMotion(motion) == null) errors.Add($"moment '{moment}': there is no motion '{motion}'");
    }

    private static void CheckColor(string color, string moment, List<string> errors)
    {
        if (!string.IsNullOrEmpty(color) && !ColorUtility.TryParseHtmlString(color, out _))
            errors.Add($"moment '{moment}': a color is '{color}', but it should look like \"#FFCC00\"");
    }
}
