using System;
using UnityEngine;

// Fills the camera with a background picture of the current UiPack, behind everything else.
public class PackBackground : MonoBehaviour
{
    public static Color Tint = Color.white;     // changed by special events, see EventLook

    private Func<UiPack, Texture2D> choosePicture;
    private Camera view;
    private SpriteRenderer picture;

    // Example: PackBackground.Create(pack => pack.nightBackground);
    public static void Create(Func<UiPack, Texture2D> choosePicture)
    {
        PackBackground background = new GameObject("Background").AddComponent<PackBackground>();
        background.choosePicture = choosePicture;
        background.view = Camera.main;
        background.picture = background.gameObject.AddComponent<SpriteRenderer>();
        background.picture.sortingOrder = -1000;
    }

    void LateUpdate()
    {
        Texture2D texture = choosePicture(UiPack.Current);
        if (picture.sprite == null || picture.sprite.texture != texture) ChangePicture(texture);
        if (picture.sprite == null) return;
        picture.color = Tint;

        // as small as possible without leaving a gap, and always in the middle of the screen
        Vector2 size = picture.sprite.bounds.size;
        float height = view.orthographicSize * 2;
        transform.localScale = Vector3.one * Mathf.Max(height / size.y, height * view.aspect / size.x);
        transform.position = view.transform.position + Vector3.forward * 50;
    }

    private void ChangePicture(Texture2D texture)
    {
        if (picture.sprite != null) Destroy(picture.sprite);
        picture.sprite = texture == null ? null
            : Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
    }
}
