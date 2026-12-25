using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Connects the rules (ShopDay) with the scene: map, furniture, customers.
[DefaultExecutionOrder(100)]        // Start runs after CharacterManager has loaded the characters
public class ShopManager : MonoBehaviour
{
    [SerializeField] private CharacterManager characterManager;
    [SerializeField] private ShopMap map;
    [SerializeField] private ShopCustomer customerPrefab;
    [SerializeField] private float characterPixelsPerUnit = 160;    // smaller number = bigger characters

    public ShopDay Day { get; private set; }
    public ShopMap Map => map;
    public Entrance Entrance { get; private set; }
    public Counter Counter { get; private set; }
    public List<Shelf> Shelves { get; private set; }
    public ShopScreen Screen { get; private set; }                  // the open window, null = none
    public ShopObject ScreenOwner { get; private set; }             // the furniture it belongs to
    public IReadOnlyList<ShopCustomer> Customers => customers;

    public List<ShopStaff> Staff { get; } = new List<ShopStaff>();  // the vampires who walk around in the shop

    private readonly List<ShopCustomer> customers = new List<ShopCustomer>();

    void Awake()
    {
        SaveGames.SceneStarted(GameFlow.ShopScene, GameState.Current);      // first, before anything changes the game
        ArrangeShop(false);
        CheckScene();
        Day = new ShopDay(GameState.Current);
        Day.PhaseChanged += phase =>
        {
            if (phase == ShopPhase.Result && (Day.IsBroke || Day.IsCaught)) SaveGames.GameEnded();
        };
    }

    // Floor and furniture of the current shop level, see ShopLayout
    private void ArrangeShop(bool animate)
    {
        ShopLayout.Apply(map, GameState.Current.shopLevel, animate);
        map.Refresh();
        Entrance = map.Objects.OfType<Entrance>().FirstOrDefault();
        Counter = map.Objects.OfType<Counter>().FirstOrDefault();
        Shelves = map.Objects.OfType<Shelf>().ToList();
    }

    public void UpgradeShop()
    {
        if (Day.UpgradeShop()) ArrangeShop(true);
    }

    public void ShowScreen(ShopObject owner, ShopScreen screen)
    {
        ScreenOwner = owner;
        Screen = screen;
    }

    public void CloseScreen()
    {
        ScreenOwner = null;
        Screen = null;
    }

    void Start()
    {
        CheckCharacters();
        foreach (CharacterInfo c in GetStaff().Where(c => c.HasShopJob)) SpawnStaff(c);
    }

    void Update()
    {
        Day.Tick(Time.deltaTime);
        ShopVisit visit = Day.TryLetIn();
        if (visit != null) Spawn(visit);
        if (Day.Inspection != null && Day.Inspection.TryEnter()) SpawnInspector();
    }

    public void OpenShop()
    {
        List<CustomerInfo> all = characterManager.GetCharacters<CustomerInfo>();
        if (!all.Any(c => !c.isSpecial)) Debug.LogError("[Error] There are no normal customers in StreamingAssets/Ch");
        foreach (CustomerInfo c in all)
        {
            foreach (string id in c.itemIds.Where(id => !(ItemDatabase.Get(id) is GoodsInfo)))
                Debug.LogError($"[Error] {c.folderName} wants '{id}', but there are no goods with this id");
        }
        Day.Open(all, GetStaff());
    }

    public void SendEveryoneOut()
    {
        foreach (ShopCustomer c in customers.ToList()) c.SendOut();
    }

    // Called by the customer
    public void RemoveCustomer(ShopCustomer customer)
    {
        customers.Remove(customer);
        Day.CustomerLeft();
    }

    // After the result. The bills have to be paid first.
    public void StartNight()
    {
        if (Day.Phase == ShopPhase.Result && Day.Report.billsPaid) GameFlow.StartNight();
    }

    // After an ending
    public void StartNewGame()
    {
        if (Day.IsBroke || Day.IsCaught) GameFlow.StartNewGame();
    }

    // Signed vampires. Their shopEffects decide what they do.
    public List<CharacterInfo> GetStaff()
    {
        return GameState.Current.characters.Where(c => c.fate == CharacterFate.Signed)
            .Select(c => characterManager.GetCharacter(c.id)).Where(c => c != null).ToList();
    }

    private void Spawn(ShopVisit visit)
    {
        ShopCustomer customer = Instantiate(customerPrefab, map.CenterOf(Entrance.Cells[0]), Quaternion.identity);
        customers.Add(customer);
        customer.Begin(this, visit, CharacterSprites.Get(visit.customer, "default", characterPixelsPerUnit));
    }

    private void SpawnStaff(CharacterInfo character)
    {
        ShopStaff staff = CreatePerson("Staff " + character.name, character).AddComponent<ShopStaff>();
        Staff.Add(staff);
        staff.Begin(this, character);
    }

    private void SpawnInspector()
    {
        CharacterInfo character = characterManager.GetCharacter(GameDefaults.Current.inspector.character);
        if (character == null) Day.InspectorLeft();     // CheckCharacters has reported it
        else CreatePerson("Inspector " + character.name, character).AddComponent<ShopInspector>().Begin(this);
    }

    // At the entrance
    private GameObject CreatePerson(string objectName, CharacterInfo character)
    {
        SpriteRenderer picture = new GameObject(objectName).AddComponent<SpriteRenderer>();
        picture.sprite = CharacterSprites.Get(character, "default", characterPixelsPerUnit);
        picture.sharedMaterial = customerPrefab.GetComponent<SpriteRenderer>().sharedMaterial;     // same light as the customers
        picture.spriteSortPoint = SpriteSortPoint.Pivot;
        picture.transform.position = map.CenterOf(Entrance.Cells[0]);
        return picture.gameObject;
    }

    private void CheckCharacters()
    {
        InspectorDefaults inspector = GameDefaults.Current.inspector;
        if (inspector.chancePerDay > 0 && characterManager.GetCharacter(inspector.character) == null)
            Debug.LogError($"[Error] inspector.character '{inspector.character}' in gameDefaults.json is not in StreamingAssets/Ch");
        foreach (CharacterInfo c in characterManager.characters)
        {
            foreach (string id in c.needs.Where(id => ItemDatabase.Get(id) == null))
                Debug.LogError($"[Error] {c.folderName} needs '{id}', but there is no item with this id");
        }
    }

    private void CheckScene()
    {
        if (Entrance == null) Debug.LogError("[Error] The shop has no Entrance below ShopMap");
        else if (!map.IsWalkable(Entrance.Cells[0])) Debug.LogError("[Error] The Entrance needs a floor tile under it");

        if (Counter == null) Debug.LogError("[Error] The shop has no Counter below ShopMap");
        else if (!map.IsWalkable(Counter.Cells[0] + Counter.lineDirection))
            Debug.LogError("[Error] The first place in line at the Counter is not free floor, change lineDirection");

        if (!map.Objects.OfType<ShopComputer>().Any())
            Debug.LogError("[Error] The shop has no computer, so nothing can be ordered. Add it in shopLayout.json");

        if (Shelves.Any(s => string.IsNullOrEmpty(s.shelfId)) || Shelves.Select(s => s.shelfId).Distinct().Count() != Shelves.Count)
            Debug.LogError("[Error] Every Shelf needs its own shelfId");
    }
}
