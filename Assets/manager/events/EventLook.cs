using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The light and the weather of the special event. Fades in and out when the event begins or ends in the middle of the day.
public class EventLook : MonoBehaviour
{
    private class Piece
    {
        public Transform place;
        public float x, y, phase, speed;    // x and y in screen heights from the bottom left
    }

    private const float FadeSeconds = 1.2f;
    private const int Order = -999;         // in front of the background, behind the shop

    private readonly List<Piece> pieces = new List<Piece>();
    private Camera view;
    private Transform weather;
    private Texture2D softPicture;
    private Light2D sun, lamp;              // null in a scene without light, such as the night
    private Color sunColor, lightColor = Color.white;
    private ShopPlayer player;
    private float strength;                 // 0 = a normal day, 1 = the event's look

    private static DayEvent Today => GameEvents.Today;

    void Start()
    {
        view = Camera.main;
        if (!string.IsNullOrEmpty(Today.light)) ColorUtility.TryParseHtmlString(Today.light, out lightColor);
        sun = FindObjectsByType<Light2D>().FirstOrDefault(l => l.lightType == Light2D.LightType.Global);
        if (sun != null) sunColor = sun.color;
        player = FindAnyObjectByType<ShopPlayer>();
        if (Today.lamp > 0 && sun != null && player != null) CreateLamp();
        CreateWeather();
    }

    void OnDestroy()
    {
        PackBackground.Tint = Color.white;
        if (softPicture != null) Destroy(softPicture);
    }

    void LateUpdate()
    {
        strength = Mathf.MoveTowards(strength, GameEvents.IsHappening ? 1 : 0, Time.deltaTime / FadeSeconds);
        Color tint = Color.Lerp(Color.white, lightColor, strength);
        PackBackground.Tint = tint;
        if (sun != null) sun.color = sunColor * tint;
        if (lamp != null)
        {
            lamp.transform.position = player.transform.position + Vector3.up * 0.7f;
            // a candle is never quite still
            lamp.intensity = strength * (1 + 0.12f * (Mathf.PerlinNoise(Time.time * 4, 0) - 0.5f));
        }
        MoveWeather();
    }

    private void CreateLamp()
    {
        lamp = new GameObject("Lamp").AddComponent<Light2D>();
        lamp.transform.SetParent(transform, false);
        lamp.lightType = Light2D.LightType.Point;
        lamp.color = new Color(1, 0.8f, 0.5f);
        lamp.pointLightInnerRadius = Today.lamp * 0.2f;
        lamp.pointLightOuterRadius = Today.lamp;
        lamp.intensity = 0;
    }

    // ---- weather ----

    private void CreateWeather()
    {
        EventWeather w = Today.weather;
        if (w.count == 0) return;
        weather = new GameObject("Weather").transform;
        weather.SetParent(transform, false);
        // one unit large
        Texture2D texture = w.soft ? CreateSoftPicture() : Texture2D.whiteTexture;
        float pixels = w.soft ? texture.width : 1;
        Sprite dot = Sprite.Create(texture, new Rect(0, 0, pixels, pixels), new Vector2(0.5f, 0.5f), pixels);
        List<Color> colors = new List<Color>();
        foreach (string text in w.colors)
        {
            if (ColorUtility.TryParseHtmlString(text, out Color color)) colors.Add(color);
        }
        if (colors.Count == 0) colors.Add(Color.white);
        for (int i = 0; i < w.count; i++)
        {
            SpriteRenderer picture = new GameObject("Piece").AddComponent<SpriteRenderer>();
            picture.sprite = dot;
            picture.sortingOrder = Order;
            picture.color = colors[i % colors.Count];
            picture.transform.SetParent(weather, false);
            float distance = Random.Range(0.6f, 1.2f);      // the near ones are larger and faster
            picture.transform.localScale = new Vector3(w.size, w.size * w.length, 1) * (distance / PackUI.Height);
            pieces.Add(new Piece { place = picture.transform, x = Random.value * view.aspect, y = Random.value, phase = Random.value * 7, speed = w.speed * distance });
        }
    }

    // White in the middle, invisible at the edge
    private Texture2D CreateSoftPicture()
    {
        const int size = 64;
        softPicture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = new Vector2(x + 0.5f - size / 2f, y + 0.5f - size / 2f).magnitude / (size / 2f);
                softPicture.SetPixel(x, y, new Color(1, 1, 1, Mathf.SmoothStep(1, 0, distance)));
            }
        }
        softPicture.Apply();
        return softPicture;
    }

    // Moves in screen heights, so it looks the same at every camera size
    private void MoveWeather()
    {
        if (weather == null) return;
        weather.gameObject.SetActive(strength > 0);
        float height = view.orthographicSize * 2;
        weather.localScale = Vector3.one * height;
        weather.position = view.transform.position + new Vector3(-height * view.aspect / 2, -height / 2, 49);
        foreach (Piece p in pieces)
        {
            p.y = Mathf.Repeat(p.y - p.speed * Time.deltaTime, 1.1f);       // 1.1 = comes in from outside the screen
            float x = p.x + Mathf.Sin(Time.time * 1.5f + p.phase) * Today.weather.sway;
            p.place.localPosition = new Vector3(x, p.y - 0.05f, 0);
        }
    }
}
