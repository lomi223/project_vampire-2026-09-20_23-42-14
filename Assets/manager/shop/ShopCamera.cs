using UnityEngine;

// Keeps the whole floor in view when the shop grows. The camera of the scene is set up for level 0.
public class ShopCamera : MonoBehaviour
{
    private const float Speed = 3;      // higher = faster zoom

    private Camera view;
    private Vector3 startPosition;
    private float startSize;
    private Vector3 position;
    private float size;

    public static void Show(ShopMap map, ShopLevelLayout layout, ShopLevelLayout first, bool animate)
    {
        ShopCamera shopCamera = Camera.main.GetComponent<ShopCamera>();
        if (shopCamera == null)
        {
            shopCamera = Camera.main.gameObject.AddComponent<ShopCamera>();
            shopCamera.view = Camera.main;
            shopCamera.startPosition = shopCamera.transform.position;
            shopCamera.startSize = Camera.main.orthographicSize;
        }
        // on the isometric floor width + height is how wide and how high it is on the screen
        shopCamera.size = shopCamera.startSize * (layout.width + layout.height) / (first.width + first.height);
        shopCamera.position = shopCamera.startPosition + MiddleOf(map, layout) - MiddleOf(map, first);
        if (!animate) shopCamera.Move(1);
    }

    private static Vector3 MiddleOf(ShopMap map, ShopLevelLayout layout)
    {
        return (map.CenterOf(Vector2Int.zero) + map.CenterOf(new Vector2Int(layout.width - 1, layout.height - 1))) / 2;
    }

    void Update()
    {
        Move(1 - Mathf.Exp(-Speed * Time.deltaTime));
    }

    // part = how much of the way, 1 = all of it
    private void Move(float part)
    {
        transform.position = Vector3.Lerp(transform.position, position, part);
        view.orthographicSize = Mathf.Lerp(view.orthographicSize, size, part);
    }
}
