using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Main class of everyone who walks through the shop by themselves: customers, staff and the inspector.
[RequireComponent(typeof(SpriteRenderer))]
public abstract class ShopWalker : MonoBehaviour
{
    protected ShopManager shop;

    public CharacterInfo Character { get; protected set; }

    void Start()
    {
        MotionPlayer.AddPerson(gameObject, Character, shop.CharacterPixelsPerUnit);
    }

    protected IEnumerator Walk(List<Vector2Int> path, float speed)
    {
        if (path == null)
        {
            // blocked by furniture. Appear at the entrance instead of standing still forever.
            Debug.LogWarning($"{gameObject.name} can not find a way, check the furniture and floor tiles");
            transform.position = shop.Map.CenterOf(shop.Entrance.Cells[0]);
            yield return null;
            yield break;
        }
        foreach (Vector2Int cell in path)
        {
            Vector3 target = shop.Map.CenterOf(cell);
            while (transform.position != target)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
                yield return null;
            }
        }
    }
}
