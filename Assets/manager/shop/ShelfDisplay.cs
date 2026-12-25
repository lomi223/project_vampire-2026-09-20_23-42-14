using UnityEngine;
using UnityEngine.Rendering;

// Shows the goods standing on a shelf: a full shelf has all places taken. ShopLayout adds it to every shelf.
[RequireComponent(typeof(Shelf), typeof(SpriteRenderer))]
public class ShelfDisplay : MonoBehaviour
{
    // On top of the shelf picture, in Unity units from the middle of the cell. The ones in front come last.
    private static readonly Vector2[] Places =
    {
        new Vector2(0, 0.62f), new Vector2(-0.22f, 0.51f), new Vector2(0.22f, 0.51f), new Vector2(0, 0.40f)
    };
    private const float ItemSize = 0.36f;

    private Shelf shelf;
    private SpriteRenderer[] items;
    private string shownItem;
    private int shownPlaces;
    private int shownCount;
    private float[] placedAt;                       // when each item was put there
    private float takenAt = float.NegativeInfinity;

    void Start()
    {
        shelf = GetComponent<Shelf>();
        // the shelf and its goods are sorted as one thing, so people in front of the shelf cover both
        if (GetComponent<SortingGroup>() == null) gameObject.AddComponent<SortingGroup>();
        items = new SpriteRenderer[Places.Length];
        placedAt = new float[Places.Length];
        for (int i = 0; i < Places.Length; i++)
        {
            items[i] = new GameObject("Goods " + (i + 1)).AddComponent<SpriteRenderer>();
            items[i].transform.SetParent(transform, false);
            items[i].transform.localPosition = Places[i];
            items[i].sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
            items[i].sortingOrder = i + 1;
            items[i].enabled = false;
            placedAt[i] = float.NegativeInfinity;
        }
        ShowStock(false);       // what was on it before stands there without an animation
    }

    void Update()
    {
        ShowStock(true);
        for (int i = 0; i < shownPlaces; i++)
        {
            // the last item moves when a customer takes one, the others when they are put on the shelf
            bool isTaken = i == shownPlaces - 1 && takenAt > placedAt[i];
            MotionPose pose = isTaken ? GameAnimations.GetPose("goods_taken", Time.time - takenAt)
                : GameAnimations.GetPose("goods_placed", Time.time - placedAt[i]);
            pose.ApplyTo(items[i].transform, Places[i]);
        }
    }

    private void ShowStock(bool animate)
    {
        const float delay = 0.07f;          // one item after the other
        ShelfStock stock = shelf.Stock;
        if (animate && stock.itemId == shownItem && stock.count < shownCount) takenAt = Time.time;
        shownCount = stock.count;
        int places = Mathf.Min(Places.Length, Mathf.CeilToInt((float)stock.count * Places.Length / shelf.Capacity));
        if (places == shownPlaces && stock.itemId == shownItem) return;
        for (int i = stock.itemId == shownItem ? shownPlaces : 0; animate && i < places; i++) placedAt[i] = Time.time + delay * i;
        shownPlaces = places;
        shownItem = stock.itemId;

        Texture2D picture = places > 0 ? ItemDatabase.Get(stock.itemId)?.Picture : null;
        for (int i = 0; i < items.Length; i++)
        {
            items[i].enabled = picture != null && i < places;
            if (picture == null) continue;
            if (items[i].sprite != null) Destroy(items[i].sprite);
            items[i].sprite = Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height), new Vector2(0.5f, 0),
                Mathf.Max(picture.width, picture.height) / ItemSize);
        }
    }
}
