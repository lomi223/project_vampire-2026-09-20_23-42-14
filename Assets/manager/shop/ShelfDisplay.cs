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

    void Start()
    {
        shelf = GetComponent<Shelf>();
        // the shelf and its goods are sorted as one thing, so people in front of the shelf cover both
        if (GetComponent<SortingGroup>() == null) gameObject.AddComponent<SortingGroup>();
        items = new SpriteRenderer[Places.Length];
        for (int i = 0; i < Places.Length; i++)
        {
            items[i] = new GameObject("Goods " + (i + 1)).AddComponent<SpriteRenderer>();
            items[i].transform.SetParent(transform, false);
            items[i].transform.localPosition = Places[i];
            items[i].sharedMaterial = GetComponent<SpriteRenderer>().sharedMaterial;
            items[i].sortingOrder = i + 1;
            items[i].enabled = false;
        }
    }

    void Update()
    {
        ShelfStock stock = shelf.Stock;
        int places = Mathf.Min(Places.Length, Mathf.CeilToInt((float)stock.count * Places.Length / Shelf.Capacity));
        if (places == shownPlaces && stock.itemId == shownItem) return;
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
