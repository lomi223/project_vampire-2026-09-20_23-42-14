using UnityEngine;
using UnityEngine.Rendering;

// Moves the picture of a person or a piece of furniture. The object itself stays where it is,
// so an animation never changes where somebody walks or stands.
// GameAnimations.Play adds it by itself.
[RequireComponent(typeof(SpriteRenderer))]
public class MotionPlayer : MonoBehaviour
{
    private const float StillSeconds = 0.1f;        // stands for this long = does not walk anymore

    private SpriteRenderer original;                // not drawn anymore, but still says which picture to show
    private SpriteRenderer picture;
    private MotionData motion;                      // plays once, null = nothing
    private float motionTime;
    private bool isPerson;
    private WalkPicture walkPicture;                // null = always the same picture
    private Vector3 lastPosition;
    private float stillTime;
    private float loopTime;

    public static MotionPlayer For(GameObject target)
    {
        MotionPlayer player = target.GetComponent<MotionPlayer>();
        return player != null ? player : target.AddComponent<MotionPlayer>();
    }

    // Moves while walking and while standing, see the moments "person_walks", "person_walks_drawn" and "person_stands".
    // The pictures come from the character's JSON, see WalkPicture. Without a character the picture stays as it is.
    public static void AddPerson(GameObject target, CharacterInfo character, float pixelsPerUnit)
    {
        MotionPlayer player = For(target);
        player.isPerson = true;
        player.walkPicture = character == null ? null : new WalkPicture(character, pixelsPerUnit);
    }

    public void Play(MotionData newMotion)
    {
        if (newMotion == null) return;
        motion = newMotion;
        motionTime = 0;
    }

    void Awake()
    {
        original = GetComponent<SpriteRenderer>();
        original.forceRenderingOff = true;
        // sorted by the feet of the object, or a hop would bring somebody behind a shelf
        if (GetComponent<SortingGroup>() == null)
        {
            SortingGroup group = gameObject.AddComponent<SortingGroup>();
            group.sortingLayerID = original.sortingLayerID;
            group.sortingOrder = original.sortingOrder;
        }
        picture = new GameObject("Picture").AddComponent<SpriteRenderer>();
        picture.transform.SetParent(transform, false);
        lastPosition = transform.position;
        loopTime = Random.value * 2;                // so people do not move in step
        Show(MotionPose.Still);
    }

    void LateUpdate()
    {
        float seconds = Time.deltaTime * AnimationData.Current.speed;
        MotionPose pose = isPerson ? GetPersonPose(seconds) : MotionPose.Still;
        if (motion != null)
        {
            motionTime += seconds;
            if (motionTime < motion.Seconds) pose = motion.PoseAt(motionTime);
            else motion = null;
        }
        Show(pose);
    }

    private MotionPose GetPersonPose(float seconds)
    {
        stillTime = transform.position == lastPosition ? stillTime + Time.deltaTime : 0;
        Vector2 step = transform.position - lastPosition;
        lastPosition = transform.position;
        loopTime += seconds;
        bool isWalking = stillTime < StillSeconds;
        if (walkPicture != null)
        {
            Sprite sprite = walkPicture.Next(isWalking, step, Time.deltaTime);
            if (sprite != null) original.sprite = sprite;
            original.flipX = walkPicture.IsMirrored;
        }
        string walks = walkPicture != null && walkPicture.IsDrawnWalk ? "person_walks_drawn" : "person_walks";
        MomentData moment = AnimationData.Current.GetMoment(isWalking ? walks : "person_stands");
        return AnimationData.Current.GetMotion(moment?.motion)?.PoseAt(loopTime) ?? MotionPose.Still;
    }

    // Other scripts still change the original, e.g. its sprite or whether it is visible
    private void Show(MotionPose pose)
    {
        picture.sprite = original.sprite;
        picture.sharedMaterial = original.sharedMaterial;
        picture.flipX = original.flipX;
        picture.enabled = original.enabled;
        Color color = original.color;
        color.a *= pose.alpha;
        picture.color = color;
        pose.ApplyTo(picture.transform, Vector3.zero);
    }
}
