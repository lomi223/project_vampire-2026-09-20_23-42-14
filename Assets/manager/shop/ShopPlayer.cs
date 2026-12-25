using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Moves the player and interacts with the closest furniture or vampire.
// Uses the project's own "Move" and "Interact" actions (WASD/arrows and E by default).
public class ShopPlayer : MonoBehaviour
{
    public ShopManager shop;

    public IShopInteractable Nearby { get; private set; }      // the UI shows its prompt
    private InputAction move;
    private InputAction interact;

    void Start()
    {
        move = InputSystem.actions.FindAction("Player/Move", true);
        interact = InputSystem.actions.FindAction("Player/Interact", true);
    }

    void Update()
    {
        if (GameMenu.UsesInput()) return;
        if (shop.Day.Phase == ShopPhase.Result)
        {
            Nearby = null;
            shop.CloseScreen();
            return;
        }

        Move(move.ReadValue<Vector2>() * GameState.Current.player.Speed * Time.deltaTime);

        Vector2Int cell = shop.Map.CellAt(transform.position);
        if (!shop.Map.IsWalkable(cell))     // the shop grew and furniture stands here now
        {
            transform.position = shop.Map.CenterOf(shop.Entrance.Cells[0]);
            return;
        }
        if (shop.Screen != null && !shop.ScreenOwner.IsInReach(cell)) shop.CloseScreen();     // walked away
        Nearby = shop.Screen != null ? shop.ScreenOwner : FindNearby(cell);

        // "Interact" has a Hold in the project's settings. WasPressedThisFrame ignores it, so a short press is enough.
        if (Nearby == null || !interact.WasPressedThisFrame()) return;
        if (shop.Screen != null) shop.CloseScreen();
        else Nearby.Interact(shop);
    }

    private IShopInteractable FindNearby(Vector2Int cell)
    {
        return shop.Map.Objects.Concat<IShopInteractable>(shop.Staff).Where(o => o.IsInReach(cell))
            .OrderBy(o => o is ShopStaff ? 0 : 1)      // hiding someone at the door must not close the shop
            .ThenBy(o => (o.transform.position - transform.position).sqrMagnitude).FirstOrDefault();
    }

    // If the way is blocked, slide along the wall in one of the two directions of the grid.
    private void Move(Vector2 step)
    {
        if (step == Vector2.zero || TryMove(step)) return;
        Vector3 origin = shop.Map.CenterOf(Vector2Int.zero);
        Vector2 gridX = ((Vector2)(shop.Map.CenterOf(Vector2Int.right) - origin)).normalized;
        Vector2 gridY = ((Vector2)(shop.Map.CenterOf(Vector2Int.up) - origin)).normalized;
        if (!TryMove(gridX * Vector2.Dot(step, gridX))) TryMove(gridY * Vector2.Dot(step, gridY));
    }

    private bool TryMove(Vector2 step)
    {
        Vector3 target = transform.position + (Vector3)step;
        if (!shop.Map.IsWalkable(shop.Map.CellAt(target))) return false;
        transform.position = target;
        return true;
    }
}
