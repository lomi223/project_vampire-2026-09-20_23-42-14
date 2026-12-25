# project_vampire

Run a shop by day. At night, visit the neighborhood as a salesman and find out who is a vampire. Then decide: turn them in, or sign them as staff.

Made with Unity 6 (`6000.6.2f1`). Characters are JSON files and dialogue is CSV files, so players can write their own stories.

**Contents**
1. [What works now](#1-what-works-now)
2. [How the game works](#2-how-the-game-works)
3. [How the game is designed](#3-how-the-game-is-designed)
4. [Add a character (JSON)](#4-add-a-character-json)
5. [Write dialogue (CSV)](#5-write-dialogue-csv)
6. [Change the look (UI packs)](#6-change-the-look-ui-packs)
7. [Still to decide](#7-still-to-decide)
8. [Development notes](#8-development-notes)

---

## 1. What works now

| Part | Status |
| --- | --- |
| Character JSON: loading and error checks | Written, `CharacterManager` is in the Shop and Night test scenes |
| Homes in `households.json` | Written, loaded by `CharacterManager` |
| Default values in `gameDefaults.json` | Written, loads by itself |
| Items, serums and upgrades in `Items/*.json` | Written, loads by itself. Goods are used in the shop, the rest at night |
| Shop phase: stock, customers, line, counter, rent, loans | Works in `Assets/Scenes/Shop.unity`, a test scene with placeholder pictures, see [shop scripts](#shop-scripts) |
| Buying shop levels | Works. The shop gets more floor and shelves, see [the size of the shop](#the-size-of-the-shop) |
| Order computer, shelf window, prices set by the player, item pictures | Works, see [ordering and prices](#ordering-and-prices) |
| Movement presets (enter, slide, hop, fade) | Written, but changing the picture only writes to the Console |
| Old test spawner (`SpawnCh`) | Creates the same object every 2 seconds. The shop does not use it |
| Dialogue CSV | Written: reader, error checks and conversations. See [changing the format](#change-the-format) |
| Night phase: files, items, visits, turning in, signing, death | Written, tested in `Assets/Scenes/Night.unity`. See [night scripts](#night-scripts) |
| Night tools that work at every door, such as a mirror or garlic | Written as JSON, see [night tools](#night-tools-json) |
| Going from the shop to the night and back | Works. Play `Assets/Scenes/Title.unity`, see [day and night](#day-and-night) |
| Vampire staff in the shop: more customers, stopped time, refilling, scanning | Works, see [staff](#staff) |
| Inspector who looks for vampire staff | Works, see [inspector](#inspector) |
| Staff needs: vampires ask for something | Works, see [staff needs](#staff-needs) |
| Special customers, hired humans, new machines | Planned |
| UI packs: change the look by adding a folder | Works, see [UI packs](#6-change-the-look-ui-packs) |
| Pause menu, settings, case book, day and night title cards | Works, see [menu](#menu-and-title-cards) |
| Saving, loading, title screen | Works, see [save and load](#save-and-load) |
| Ending scenes | Planned. The endings are only detected and shown as one line of text |

Section 2 describes the finished game, not what is playable today.

---

## 2. How the game works

### Story (temporary)

Humans and vampires were at war until 2000, when the government made a deal with the vampire king. The government still fears strong vampires, so it created an underground organization to contain or eliminate them. The player is one of its agents.

### One day

```
Shop:   prepare -> open -> result
Night:  prepare -> investigate -> result
        then the next day
```

### Shop phase (2.5D, isometric)

**Prepare**
- Order items at the computer, one or many at once.
- Interact with a shelf to choose what goes on it, and what it costs. Fewer customers buy when the price is high.
- Buy a higher shop level at the computer. The shop gets larger and more customers come, but the rent also grows, starting the same day.
- Interact with the entrance to open the shop.

**Open**
- Customers walk around. They buy something and go to the counter, or leave with nothing.
- Interact with the counter while a customer is there to scan their items and earn money.
- The player can still buy, restock and change prices.
- Customers show what they look for, and complain when it is too expensive or sold out.
- The store level limits how many customers fit inside. The level and the items on sale affect how often customers come.
- After 3 minutes by default, or when the player interacts with the entrance, nobody new comes in. The phase ends when the customers inside are done. Interacting again sends everyone out.
- A customer who waits in line too long leaves without paying, and the items go back to storage.
- Sometimes an inspector comes. The player must hide the vampire staff by interacting with them. A vampire who is seen costs a fine the first time, and ends the game the second time.

**Result**
- Shows income, cost and net income.
- The shop has a rent, which grows with its level.

**Upgrades and staff**
- Money buys a larger store, more shelves, and things like freezers or an ice cream machine.
- Hired humans restock or work at the register, but they are slow.
- Vampire staff have better stats or a special ability, such as more customers or a longer open phase.
- Vampire staff have needs. Meeting them is optional and raises their likeability.

**Loan**
- The bank lends up to 100k in total, with 3% interest per day by default (3% of the borrowed amount, not interest on interest).
- Each loan has to be paid back within 7 days. Rent and loans that are due are paid at the end of the day.

### Night phase (2D, like a gal game)

The player always plays a salesman.

**Prepare**
- Receive files about residents. Upgrades give more files and more information.
- A file also describes how the resident behaves as a customer, so the player does not have to remember every customer.
- Files of special residents arrive as the story moves on.
- Buy items from the organization, such as an emergency button that calls for backup.
- Once the black market is unlocked, buy special items there, such as the ancient contract.

**Investigate**
- Knock on a door and choose what to say. Choices change how much the resident likes the player (likeability).
- Acting strangely has a cost: the resident may stop answering, slam the door or call the police.
- Use items to learn more, and choose whether to call the organization.
- The phase ends when every resident is visited, or when a strong vampire defeats the player.

**Result**
- Shows how many vampires and how many humans were turned in.
- Each human turned in means a heavy fine.
- The player receives a fixed salary, and a bonus for each vampire turned in that night.
- Missing a vampire is not punished.

### Vampires

- **Finding them:** what a vampire says or shows does not match their file.
- **Signing them:** needs high likeability and the ancient contract. A signed vampire becomes staff.
- **Strong vampires:** there are 5 by default. They attack only if the player acts hostile, like the death choices in "Helltaker". Without an item to save them, the player dies.
- **Special residents:** some can be visited many times. Strong vampires may need information from elsewhere to unlock special dialogue.

### How the story moves

```
black market -> strong vampire 1 -> 2 -> 3 -> 4 -> 5 -> the game ends the next day
```

The game can go on forever if the player does not visit special residents. It ends the day after the fifth strong vampire is turned in or signed.

### Endings

| Ending | Cause |
| --- | --- |
| Broke | The player can not pay the rent or the loan |
| Death | A strong vampire kills the player |
| Fired | The player turned in too many humans |
| Caught | The inspector saw vampire staff twice. An early version of ending 3 |
| 1 (temporary) | Turned in many vampires, but gets no award or raise |
| 2 (temporary) | Turned in all vampires. They go extinct, the organization is disbanded and every insider is killed |
| 3 (temporary) | Signed many vampires, but another agent finds out. The staff are contained and the player is caught |
| 4 (temporary) | Signed all strong vampires, overthrew the government, and humans and vampires live together |

---

## 3. How the game is designed

### Main rules

1. **Content goes in files, not in code.** A new character is a new folder with a JSON file and pictures.
2. **Files are checked when they load.** A broken character is skipped with an error in the Console, and the others still load.
3. **The game can be seeded.** The same seed should give the same result (planned).

### Folders

```
Assets/
  manager/                       scripts
    shop/                        shop phase scripts
    dialogue/                    reads and plays the CSV files
    night/                       night phase scripts
    ui/                          UI packs, title screen, pause menu, title cards
  StreamingAssets/
    Ch/<folderName>/             one folder per character
      <folderName>.json
      default.png
    Items/<id>.json              one file per item
    Items/Pictures/<id>.png      its picture
    Shop/                        pictures of furniture
    Json/households.json         homes in the neighborhood
    Json/gameDefaults.json       starting values and level bonuses
    Json/shopLayout.json         floor and furniture of each shop level
    Json/menu.json               title screen, pause menu, default settings, controls page, title cards
    Dialogue/<dialogueId>.csv    one file per conversation
    UiPacks/<pack>/              pictures and colors of the UI
```

### Character classes

Every character is a `CharacterInfo`. `CharacterType` in the JSON decides which class it becomes.

```
CharacterInfo        folderName, name, isVampire, shopEffects, Images
  CustomerInfo       "customer"   shop phase
  ResidentInfo       "resident"   night phase
  NpcInfo            "npc"        story only
```

To get characters in code, use `GetCharacters<ResidentInfo>()` from `CharacterManager`.

**To add a new type:** make a class that inherits from `CharacterInfo` in `CharacterClass.cs`, override `Validate`, and add a `case` in `CharacterManager.Parse`.

### Item classes

One JSON file per item in `StreamingAssets/Items/`. `ItemType` decides which class it becomes.

```
ItemInfo             id, name, description, seller, price, priceIncrease, maxCount, picture
  GoodsInfo          "goods"      sold to customers, needs sellPrice, can have priceImpact
  ToolInfo           "tool"       used at night or given to staff, such as a hand mirror, the emergency button or a blood bag
  SerumInfo          "serum"      raises a stat once taken
  UpgradeInfo        "upgrade"    works as soon as it is bought
```

- `seller` is `supplier`, `organization` or `black_market`.
- `priceIncrease` is added to the price for each one the player already has or used. `maxCount` 0 means no limit.
- `picture` is a file in `Items/Pictures/`. Left out, it is `<id>.png`. The pictures there are 128 x 128 pixels.
- `priceImpact` is how much customers care about the price of these goods: 1 is normal, 2 is twice as much, 0 is not at all. Left out, it is 1.
- A serum needs a `stat`. An upgrade needs a `stat`, `unlockFileFields` (what resident files show), or both.
- `stat` is `speed`, `charm` (more likeability at a resident's first visit) or `filesPerNight`, and `levels` is how many levels it adds.
- A customer's `itemIds` must be ids of goods.
- A tool with `results` can be used at any door at night, see [night tools](#night-tools-json).

### Day and night

`GameFlow` changes the scene: `Title`, then `Shop`, then `Night`, then `Shop` on the next day.

- `GameState.Current` stays while the scenes change. It holds money, items, shelf stock, loans, likeability, staff, flags and the day.
- The day goes up when the player comes home from the night. A loan of day 1 is due at the end of shop day 8.
- The player can only go out once the bills are paid.
- After an ending, New game starts again on day 1 in the shop.
- Signed vampires work in the shop from the next day on, see [staff](#staff).
- All three scenes have to be in the build list. If one is missing, the Console says so: use the menu Tools > Vampire > Add scenes to the build list. It puts Title first, so a finished build starts there.
- Starting Play in `Shop.unity` or `Night.unity` works too. It begins a new game on day 1 without the title screen.

### Menu and title cards

Esc or the Menu button at the top right pauses the shop or the night. Everything in `Assets/StreamingAssets/Json/menu.json` can be changed without code:

| Field | Meaning |
| --- | --- |
| `title`, `subtitle` | The texts on the title screen |
| `titleButtons` | The buttons of the title screen, in this order. Leave one out to hide it. Possible: `continue`, `newgame`, `load`, `settings`, `controls`, `quit` |
| `buttons` | The same for the pause menu. Possible: `continue`, `save`, `load`, `casebook`, `settings`, `controls`, `newgame`, `title`, `quit` |
| `settings.volume` | 0 to 100, until the player changes it. The game has no sounds yet |
| `settings.pauseInBackground` | `true` = pause when the player switches to another window, until the player changes it |
| `controls` | The lines on the controls page. This only changes the text, not the keys |
| `titleCardSeconds` | How long a title card stays before it fades out. A click or key skips it. 0 = no title cards |
| `titleCards` | `scene` is `Shop` or `Night`. A card with a `day` is used on that day. Cards with `day` 0 take turns on all other days. `{day}` becomes the number of the day |

- The **case book** lists everybody the player visited, what they said or showed at the door, how much they like the player, and whether they were turned in or signed. It does not say if something is wrong, the player has to notice it.
- What the player sets is saved on the computer (`PlayerPrefs`), not in the JSON. "Default settings" goes back to the JSON values.

| Script (in `manager/ui/`) | Job |
| --- | --- |
| `GameMenu` | The title screen, the pause menu and the title cards. Creates itself, so it is in no scene. `Title.unity` only has a camera |
| `CaseBook` | The case book page |
| `GameSettings` | Saves and applies the settings |
| `MenuData` | Loads and checks `menu.json` |

**A new screen** starts its `Update` with `if (GameMenu.UsesInput()) return;` and calls `GameMenu.DrawButton()` in `OnGUI`. If it uses Esc itself, it calls `GameMenu.EscapeIsUsed()` in that frame. The pause sets `Time.timeScale` to 0, so everything that uses `Time.deltaTime` or `WaitForSeconds` stops by itself.

### Save and load

A save is always the start of a day or a night. What the player did after that is not in it, so loading starts that day or night again, with the same customers and files.

- **Autosave:** at the start of every day and night, except on the first morning. "Continue" on the title screen loads the newest save, autosave or slot.
- **Slots:** Menu > Save game. The player can load them from the menu or the title screen.
- **Older autosave:** when another game, or an earlier day of the same game, would overwrite the autosave, the old one is kept here. Only the last one is kept.
- **After an ending** the game can not be saved anymore and its autosave is deleted, so a death counts. Saves in slots stay.

In `gameDefaults.json`:

| Field | Meaning |
| --- | --- |
| `save.slots` | How many slots the player has, 0 to 6 |
| `save.endingDeletesAutosave` | `false` = after an ending, "Continue" goes back to the start of that last day or night |

The saves are JSON files that can be opened and changed. On Windows they are in `%USERPROFILE%\AppData\LocalLow\DefaultCompany\project_vampire\Saves`. `DefaultCompany` and `project_vampire` are Company Name and Product Name in Edit > Project Settings > Player. Changing one of them moves the folder, so old saves are not found anymore.

- `scene` is `Shop` or `Night`. `state` is the whole game: day, money, items, shelves, loans, characters and flags.
- `fate` of a character is a number: 0 free, 1 turned in, 2 signed.
- A file that can not be read is shown as "can not be read", and the Console says why. Items that no longer exist in `Items/` are left out.

`SaveGames` (in `manager/`) does all of this. **New data** that has to be saved goes in `GameState` or `PlayerState` as a public field of a simple type, and is then saved by itself. Old saves get the default value for it. If old saves can not work anymore, raise `Version` in `SaveGames`.

### Shop scripts

| Script | Job |
| --- | --- |
| `GameFlow` | Goes from the shop to the night, to the next day, or to a new game |
| `GameState`, `PlayerState` | What survives into the night and the next day: seed, day, shop level, money, items, shelves, loans |
| `ShopDay` | The rules: phases, timer, who comes, sales, rent and bills. Does not touch the scene |
| `ShopManager` | Connects the rules to the scene and creates customers |
| `ShopObject` | Main class of `Shelf`, `Counter`, `ShopComputer` and `Entrance` |
| `ShopScreen` | Main class of the windows: `ComputerScreen` and `ShelfScreen` |
| `ShopLayout`, `ShopCamera` | Floor and furniture of the shop level, and a camera that shows all of it |
| `ShelfDisplay` | The goods standing on a shelf |
| `GamePictures` | Loads pictures of items and furniture |
| `ShopCustomer`, `ShopPlayer` | Movement and actions |
| `ShopMap`, `GridPath` | Where people can walk, and the shortest way |
| `CharacterSprites` | Turns a character's picture into a sprite |
| `ShopTestUI` | The screen. Click a button or press its number |

**Try it:** open `Assets/Scenes/Title.unity`, or go straight to the shop with `Assets/Scenes/Shop.unity`, and press Play. WASD moves, E interacts, a click chooses a button. Saving a script during Play mode breaks the running game, so stop and press Play again.

To build the test scene again, delete it and use the menu Tools > Vampire > Build shop test scene.

#### Ordering and prices

- The computer sells everything from the sellers in `shop.orderSellers`. There is one tab for each `ItemType`, so a new type gets its tab by itself.
- `pricing.chances` in `gameDefaults.json` decides what customers think of a price. `price` 1 is the normal price (`sellPrice`), 1.5 is 50% more. `chance` 0.9 means that 90% of the customers who want the item take it. Between two points the chance changes evenly:

```json
"chances": [
    { "price": 0.5, "chance": 1 },
    { "price": 1, "chance": 0.9 },
    { "price": 2, "chance": 0.1 }
]
```

- `priceImpact` of an item makes its price matter more or less.
- What customers say is in `customer.tooExpensiveLines` and `customer.soldOutLines`. `{item}` and `{price}` are filled in.
- A customer pays the price the item had when they took it.

**A window for new furniture:** make a class that inherits from `ShopScreen`, describe it in `Build`, and call `shop.ShowScreen(this, new MyScreen(shop))` in `Interact`.

#### The size of the shop

`Assets/StreamingAssets/Json/shopLayout.json` has one entry for each shop level, starting with level 0:

```json
{
    "width": 8,
    "height": 8,
    "furniture": [
        { "type": "shelf", "id": "shelf_1", "x": 2, "y": 7 },
        { "type": "counter", "x": 7, "y": 3 },
        { "type": "computer", "x": 7, "y": 1, "picture": "computer.png" },
        { "type": "entrance", "x": 0, "y": 0 }
    ]
}
```

- (0, 0) is the front corner. `x` grows to the back right and `y` to the back left.
- A shelf `id` that is not in the scene makes a new shelf. The goods are saved under this `id`, so keep it the same in all levels.
- `picture` is a file in `StreamingAssets/Shop/`: 128 pixels wide, with the middle of the floor tile 32 pixels above the bottom edge.
- Leave a free cell in front of the counter and beside every shelf.
- Furniture that is in the scene but not in the file stays where it is.
- Without the file, the shop stays as it is in the scene.

#### Staff

A signed vampire helps with their `shopEffects`, see [the list](#shop-effects).

- `more_customers` and `stop_time` work without doing anything. The time of several `stop_time` is added up, and several `more_customers` are multiplied.
- `restock` and `cashier` are jobs. Only vampires with a job walk around in the shop. One with both jobs serves customers first.
- A vampire who restocks refills shelves from the storage, also before opening. The player still buys the goods and chooses what each shelf holds.
- Staff costs nothing for now.

| Script | Job |
| --- | --- |
| `ShopEffect` in `CharacterClass.cs` | The kinds of effects and their checks |
| `ShopDay` | Uses `more_customers` and `stop_time` |
| `ShopStaff` | The two jobs. `ShopManager` creates one for each vampire with a job |
| `ShopWalker` | Main class of `ShopStaff`, `ShopCustomer` and `ShopInspector` |
| `StaffNeed` | Who asks for what today |
| `IShopInteractable` | What the player can use with E: furniture and staff |

#### Staff needs

On some days a vampire with a job asks for something from `needs` in their JSON. The wish is shown above their head.

- Stand next to them with the item in storage and press E. Their likeability goes up. The supplier sells blood bags.
- Ignoring a need costs nothing. It is gone the next day.
- Each vampire asks at most once a day. Only vampires who walk around in the shop ask.
- The more a vampire likes the player, the faster they walk and work: up to 50% faster at likeability 100 (`staff.likeabilitySpeedBonus`).

#### Inspector

From day 3 on, an inspector comes on some days while the shop is open. The seed and the day decide when.

1. A warning at the top counts down the seconds until the inspector comes in.
2. Stand next to each vampire and press E to hide them. A hidden vampire does not work. The effects `more_customers` and `stop_time` go on.
3. The inspector walks past every shelf and the counter, and sees vampires up to 3 cells away.
4. When the inspector is gone, the vampires come back by themselves.

- The first visit where a vampire is seen costs a fine. The second one ends the game. This count stays for the whole game.
- Closing the shop after the warning does not stop the visit. If the shop closes before the warning, nobody comes.
- Vampires without a job are not in the shop, so they can not be seen.
- The inspector is an ordinary `npc` character. Change `inspector.character` in `gameDefaults.json` to use another one.

| Script | Job |
| --- | --- |
| `Inspection` | The rules: when the inspector comes, and who was seen. Does not touch the scene |
| `ShopInspector` | Walks through the shop and looks around |

**Scene setup by hand**

1. Make a scene `Shop` with a camera and a Global Light 2D.
2. In `Assets/Settings/Renderer2D`, Transparency Sort Mode has to be Custom Axis (0, 1, 0). This is already set.
3. Create an Isometric Tilemap and paint the floor. A cell without a tile is a wall.
4. Make an object `ShopMap` with the `ShopMap` script and give it the floor tilemap.
5. Under it, add sprites with the `Shelf`, `Counter` and `Entrance` scripts. Each shelf needs its own `shelfId`. The entrance stands on a floor tile, and the counter's `lineDirection` points to free floor.
6. Make a customer prefab with a Sprite Renderer and `ShopCustomer`.
7. Make a player with a Sprite Renderer and `ShopPlayer`, on a floor tile.
8. Make an object with `CharacterManager`, `ShopManager` and `ShopTestUI`, and fill in the references.
9. Set Sprite Sort Point to Pivot on every Sprite Renderer of a character or piece of furniture.

### Night scripts

| Script | Job |
| --- | --- |
| `CsvReader` | Splits CSV text into cells, with the same rules as Excel |
| `DialogueFile`, `DialogueDatabase` | Load and check every file in `Dialogue/`. Load by themselves |
| `DialogueTerm` | One condition or effect. **A new kind is one line here**, see [changing the format](#change-the-format) |
| `ToolResult` | What happens when a tool is used at a door, read from the item and character JSON |
| `Conversation` | Plays one file: the line, the choices, the picture and how it ended |
| `NightShift` | The rules: tonight's files, buying, visits, turning in, signing, death, salary, endings. Does not touch the scene |
| `NightManager` | Connects the rules to the scene |
| `NightTestUI` | The screen. Click a button or press its number, Space or a click goes on |

**Scene setup:** use the menu Tools > Vampire > Build night test scene. By hand: a camera and one object with `CharacterManager`, `NightManager` and `NightTestUI`, with the references filled in.

**How a night works**
- Files of normal residents are chosen by the seed and the day. A vampire is only chosen if the files can show a clue. Special residents come on top, while their `appearCondition` is true.
- A file shows what the record says and what the player heard or saw at the door, for humans too, so the player has to compare.
- Everybody can be visited once per night, and the player can go home at any time.
- A vampire who is turned in or signed does not come back. A human who is turned in is released, with likeability 0.
- A death ends the game. Set `night.canRetryAfterDeath` to true to let the player start that visit again instead.
- The black market opens when dialogue sets `flag:black_market_open`.
- Fines can push the money below 0. The bank then has to help on the next day.

**Try it:** `sample_dealer` appears from day 2 and opens the black market. After that `sample_vera`, a strong vampire, appears.

### Default values and levels

`Assets/StreamingAssets/Json/gameDefaults.json` holds the starting values of a game. A value that grows with a level has two numbers:

```json
"speed": { "defaultValue": 5, "coefficient": 0.2 }
```

```
value = defaultValue + coefficient * level
```

Levels start at 0, so a new game uses exactly `defaultValue`. Set `coefficient` to 0 for a value that never changes.

| Field | Default | Per level | Level used |
| --- | --- | --- | --- |
| `player.startMoney` | 1000 * | | |
| `player.speed` (Unity units per second) | 5 * | +0.2 * | speed serums taken |
| `player.charm` (extra likeability at the first visit) | 0 * | +5 * | charm serums taken |
| `shop.startLevel` | 0 * | | |
| `shop.maxLevel` (0 = no limit) | 5 * | | |
| `shop.upgradePrice` (price of the next level) | 300 * | +300 * | shop |
| `shop.openPhaseSeconds` | 180 | 0 * | shop |
| `shop.customerLimit` (inside at once) | 5 * | +2 * | shop |
| `shop.customersPerMinute` | 10 * | +2 * | shop |
| `shop.rentPerDay` | 30 * | +10 * | shop |
| `shop.shelfCapacity` (items on one shelf) | 10 * | +5 * | shop |
| `shop.orderSellers` (whose items the computer sells) | supplier * | | |
| `pricing.highestPrice` (3 = up to 3 times the normal price) | 3 * | | |
| `pricing.chances` (see [ordering and prices](#ordering-and-prices)) | 6 points * | | |
| `customer.speed` (Unity units per second) | 2 * | | |
| `customer.buyChance` (0.8 = 80% come to buy) | 0.8 * | | |
| `customer.maxItems` (most items one wants) | 3 * | | |
| `customer.lookSeconds` (time at each shelf) | 1.5 * | | |
| `customer.patienceSeconds` (longest wait in line) | 30 * | | |
| `customer.emptyShelfRate` (0.5 = half as many come if the shelves have nothing they want) | 0.5 * | | |
| `staff.speed` (Unity units per second) | 2 * | | |
| `staff.restockSeconds` (time to refill one shelf) | 2 * | | |
| `staff.scanSeconds` (time to scan one item) | 1.5 * | | |
| `staff.needChance` (0.6 = asks on 60% of the days, 0 = never) | 0.6 * | | |
| `staff.needLikeability` (added when a need is met) | 5 * | | |
| `staff.likeabilitySpeedBonus` (0.5 = 50% faster at likeability 100, 0 = no effect) | 0.5 * | | |
| `inspector.character` (`folderName` of an npc) | sample_inspector * | | |
| `inspector.firstDay` (never comes before) | 3 * | | |
| `inspector.chancePerDay` (0.3 = comes on 30% of the days, 0 = never) | 0.3 * | | |
| `inspector.warningSeconds` (time to hide everyone) | 15 * | | |
| `inspector.speed` (Unity units per second) | 2 * | | |
| `inspector.lookSeconds` (time at each shelf and the counter) | 2 * | | |
| `inspector.sightCells` (sees vampires this many cells away) | 3 * | | |
| `inspector.finePerVisit` (when a vampire was seen) | 500 * | | |
| `inspector.timesUntilCaught` (in the whole game, 0 = never) | 2 * | | |
| `loan.maxTotal` | 100000 | | |
| `loan.dailyInterestRate` (0.03 = 3%) | 0.03 | | |
| `loan.daysToPay` | 7 | | |
| `night.startFileFields` (what files show at first) | age, appearance, householdSize * | | |
| `night.filesPerNight` | 3 * | +1 * | upgrades bought |
| `night.salaryPerNight` | 500 * | | |
| `night.bonusPerVampire` (for each one turned in that night) | 300 * | | |
| `night.finePerHuman` | 1000 * | | |
| `night.humansUntilFired` (in the whole game, 0 = never) | 3 * | | |
| `night.strongVampiresToEnd` (0 = the story never ends) | 5 | | |
| `night.canRetryAfterDeath` | false | | |

\* Placeholder, not decided yet.

In code:

```csharp
float playerSpeed = GameState.Current.player.Speed;                                 // speed serums included
int rent = GameDefaults.Current.shop.rentPerDay.CountAtLevel(GameState.Current.shopLevel);   // whole number, rounded down
```

**To add a new value:** add it to the JSON and add a field with the same name in `GameDefaults.cs`.

### What modders can change

| Without code | Needs code |
| --- | --- |
| Characters, pictures, homes | A new `CharacterType` |
| Items, their pictures, prices, serums, upgrades | A new `ItemType` or stat |
| How much prices matter, what customers say about them | Another reason to buy or not to buy |
| Size of the shop, number and place of shelves | New kinds of furniture |
| Starting values and level bonuses | A new value |
| Dialogue, choices, deaths, unlocks and when story characters appear | A new kind of condition or effect |
| Night tools, what they do, and how one character reacts to them | A tool that works outside a conversation |
| Which shop effects a vampire has, and how strong they are | A new kind of shop effect |
| What a vampire asks for, and who the inspector is | A new kind of need, such as rest |

---

## 4. Add a character (JSON)

### Steps

1. Make a folder: `Assets/StreamingAssets/Ch/<folderName>/`. The easiest way is to copy a `sample_*` folder.
2. Put the pictures in it.
3. Write `<folderName>.json`. `folderName` inside the file must be the same as the folder's name, and no other character can use it.
4. For a resident, add their home to `Json/households.json` if it is new.
5. Press Play and look for `[Error]` in the Console. This needs a GameObject with `CharacterManager` in the scene. Loaded characters appear in its `characters` list.

Notes for JSON:
- Comments (`//`) and a comma after the last item are not allowed.
- Field names must match exactly, including capital letters. A misspelled field is ignored without an error.

### Fields for every character

| Field | Required | Meaning |
| --- | --- | --- |
| `folderName` | yes | Name of the character's folder |
| `name` | yes | Name shown in the game |
| `CharacterType` | yes | `customer`, `resident` or `npc` |
| `isVampire` | no | `true` or `false`. Any type can be a vampire |
| `shopEffects` | no | What the vampire does as staff. Leave it out if they can not help, see [below](#shop-effects) |
| `needs` | no | Item ids a vampire with a job may ask for, such as `["milk", "blood_bag"]`. Empty means they never ask |
| `Images` | no | Pictures, see [below](#images) |

#### Shop effects

A shop effect looks like this: `{ "type": "more_customers", "value": 1.5, "durationInSeconds": 60 }`. A character can have several.

| `type` | `value` | `durationInSeconds` |
| --- | --- | --- |
| `more_customers` | 1.5 = 50% more customers come | How long after opening, 0 = all day |
| `stop_time` | Not used | How long the clock stands still, so the shop is open longer |
| `restock` | 1.5 = walks and works 50% faster than `staff` in `gameDefaults.json` | Not used |
| `cashier` | The same as `restock` | Not used |

A character with an unknown `type`, or without a `value` or time where one is needed, is not loaded and the Console says why.

### Extra fields for a customer

| Field | Required | Meaning |
| --- | --- | --- |
| `isSpecial` | no | `true`: starts dialogue. `false`: brings items to scan |
| `SpawnWeight` | normal customer | Whole number above 0. Higher means they come more often |
| `itemIds` | normal customer | Items they may buy, such as `["bread", "milk"]` |
| `dialogueId` | special customer | Their conversation |

### Extra fields for a resident

| Field | Required | Meaning |
| --- | --- | --- |
| `householdId` | yes | `id` of their home in `Json/households.json` |
| `age` | yes | Whole number above 0 |
| `appearance` | no | List of looks |
| `hobbies` | no | List of hobbies |
| `clues` | vampire | What does not match the file |
| `dialogueId` | yes | Their conversation. Many residents can share one, such as `sample_neighbor` |
| `startLikeability` | no | Likeability before the first visit, 0 to 100. Charm serums add to it |
| `shopNotes` | no | Behavior as a customer, a list of sentences. Shown once the player buys the upgrade |
| `isSpecial` | no | `true` for a story character, who comes on top of the normal files |
| `isStrongVampire` | no | `true` for one of the strong vampires. Needs `isVampire` and `isSpecial` too |
| `toolReactions` | no | This resident's own answers to tools, see [night tools](#night-tools-json) |
| `appearCondition` | no | When their file can come, written like a [condition](#conditions), such as `day>=3;flag:black_market_open`. Empty means always |

These fields are what the **player's file** says. A clue is what the resident says or shows **instead**:

```json
{ "field": "age", "shownValue": "52" }
```

- `field` can be `name`, `age`, `appearance`, `hobbies` or `householdSize`.
- `shownValue` is always text, so numbers need quotes too.
- `householdSize` is not a field you write. The game counts the residents who share a `householdId`, so adding someone to a home changes it. Check that a `householdSize` clue there is still different from the real number.

### Extra field for an npc

| Field | Required | Meaning |
| --- | --- | --- |
| `dialogueId` | yes | Their conversation |

### Images

Each entry in `Images` is one `state`, such as `default` or `smile`. A character can not have the same state twice.

| Field | Meaning |
| --- | --- |
| `state` | Name of the picture. Dialogue uses it to choose what to show |
| `isAnimation` | `true` for a frame by frame animation |
| `spriteSheetFileName` | Picture in the character's folder |
| `frames` | Parts of the picture to show. One for a still picture, several for an animation |

Each frame has `x` and `y` (its bottom left corner, in pixels), `width` and `height` (above 0), and `durationInSeconds` (above 0 for an animation, 0 for a still picture).

`x` and `y` count from the bottom left corner of the picture: `x` to the right, `y` to the top. For now only the first frame is shown, animation is not coded yet.

### Example: a vampire resident

`Assets/StreamingAssets/Ch/example_mina/example_mina.json`, with a 128 x 256 `default.png` in the same folder:

```json
{
    "folderName": "example_mina",
    "name": "Mina Hart",
    "CharacterType": "resident",
    "isVampire": true,
    "shopEffects": [
        { "type": "more_customers", "value": 1.5, "durationInSeconds": 60 }
    ],
    "householdId": "house_03",
    "age": 27,
    "appearance": ["red coat", "short black hair"],
    "hobbies": ["swimming"],
    "clues": [
        { "field": "age", "shownValue": "61" },
        { "field": "hobbies", "shownValue": "walking at night" }
    ],
    "dialogueId": "example_mina",
    "startLikeability": 30,
    "shopNotes": ["Never buys garlic bread."],
    "Images": [
        {
            "state": "default",
            "isAnimation": false,
            "spriteSheetFileName": "default.png",
            "frames": [
                { "x": 0, "y": 0, "width": 128, "height": 256, "durationInSeconds": 0 }
            ]
        }
    ]
}
```

Her home, added to `Assets/StreamingAssets/Json/households.json`:

```json
{
    "households": [
        { "id": "house_01", "address": "1 Sample Street" },
        { "id": "house_03", "address": "12 River Road" }
    ]
}
```

For a **human**, leave out `isVampire`, `shopEffects` and `clues`.

More examples: `Assets/StreamingAssets/Ch/sample_customer`, `sample_resident`, `sample_vampire` and `sample_npc`.

---

## 5. Write dialogue (CSV)

> The night phase uses these files. A file with an error is skipped, and the Console says which line is wrong.

One conversation is one file: `Assets/StreamingAssets/Dialogue/<dialogueId>.csv`. A character uses it by having the same `dialogueId` in their JSON.

### How it runs

A file is split into **blocks**. The first block is the start, and `next` moves to another block. Inside a block, rows run from top to bottom. A row is skipped if its condition is not met.

### Example: Mina's conversation

`Assets/StreamingAssets/Dialogue/example_mina.csv`:

```csv
block,type,speaker,state,text,condition,effect,next
start,line,example_mina,default,A salesman? At this hour?,,,
,choice,,,The first loaf is free.,,like+20,ask
,choice,,,Sorry. Good night.,,,end
ask,line,example_mina,default,"All right, what do you want to know?",,,
,choice,,,How old are you?,once,,age
,choice,,,What do you do for fun?,once,,fun
,choice,,,Would you work with me?,like>=70;item:ancient_contract,,sign
,choice,,,(Call the organization.),,report,end
,choice,,,Good night.,,,end
age,line,example_mina,default,I am {shown:age}.,,clue:age;like-10,
,line,,,Her file says {age}.,,,ask
fun,line,example_mina,default,Mostly {shown:hobbies}.,,clue:hobbies;like+10,ask
sign,line,example_mina,default,Nobody has ever asked me that.,,take:ancient_contract;sign,end
```

What happens:
- She starts at 30 likeability. The free loaf raises it to 50, and each question appears only once per visit.
- Asking her age finds a clue but lowers likeability. Asking about fun raises it.
- The contract choice appears only at 70 or more, and only if the player has the item. One visit is not enough, so the player has to come back.

### Columns

| Column | Meaning |
| --- | --- |
| `block` | Name of the block. Fill it in on the first row only. An empty cell belongs to the block above |
| `type` | `line`: someone speaks. `choice`: a button for the player. `jump`: shows nothing and only moves to `next` |
| `speaker` | `self` for whoever this conversation belongs to, a `folderName` for another character, `player`, or empty for narration |
| `state` | Which picture to show, a `state` from `Images`. Empty keeps the current one |
| `text` | What is shown |
| `condition` | When the row is used. Empty means always |
| `effect` | What happens after the line is clicked or the choice is picked |
| `next` | Block to go to. `end` finishes the conversation. Empty continues with the next row |

Separate several conditions or effects with `;`. All conditions must be true. For "or", write two rows.

### Conditions

| Write | True when |
| --- | --- |
| `like>=50` | Likeability is 50 or more (0 to 100) |
| `visits>=2` | This is at least the second visit, counting this one |
| `day>=10` | It is day 10 or later |
| `clue:age` | The player heard this resident's `age` clue, and the file shows the age to compare |
| `flag:heard_war_story` | A flag was set in this or any other conversation |
| `item:ancient_contract` | The player has the item |
| `tool:hand_mirror` | The player used this [tool](#night-tools-json) on this resident, now or on an earlier visit |
| `serums>=3` | The player took 3 or more serums |
| `vampire` | This resident is a vampire. Only for files that humans and vampires share |
| `once` | This choice was not picked yet during this visit |

Numbers can use `>=`, `<=`, `>`, `<` or `=`. Put `!` in front of `clue`, `flag`, `item`, `tool` or `vampire` for "not", such as `!item:ancient_contract`.

### Effects

| Write | What it does |
| --- | --- |
| `like+10`, `like-10` | Changes this resident's likeability |
| `clue:age` | Writes what the resident said about their age into their file. Works for humans too |
| `flag:name`, `!flag:name` | Sets or clears a flag. The whole story shares flags, so give them clear names |
| `give:item`, `take:item` | Adds or removes one item |
| `report` | Calls the organization to take this resident |
| `sign` | The vampire becomes staff |
| `die` | The player is killed |

### Values inside text

| Write | Shows |
| --- | --- |
| `{age}` | What the file says, or `?` if the player has not unlocked it |
| `{shown:age}` | What the resident says: the clue's `shownValue`, or the file's value if there is no such clue |

This works with `name`, `age`, `appearance`, `hobbies` and `householdSize`. Humans have no clues, so many ordinary residents can share one CSV file.

### Common patterns

- **Different start on a return visit:** a `jump` with `visits>=2` as the first row.
- **Question menu:** answers use `next` to return to the menu block, and each question has `once`.
- **Secret from another character:** their dialogue sets `flag:heard_war_story`, and this one has a choice that needs it.
- **Death choice:** put a `jump` with `item:emergency_button` above the row with `die`, so the saving item is checked first.

### Rules

- Choices come last in a block. At least one must have no condition, or the player can get stuck.
- A block without choices must finish with a `line` that has a `next` and no condition.
- `choice` and `jump` always need a `next`.
- Do not sort the rows. Their order matters.
- Text with a comma needs quotes: `"All right, go on."`. Excel does this by itself.
- A row whose `block` starts with `#` is a note and is ignored.
- In Excel, save as "CSV UTF-8", or Chinese text will break. The Console reports a file saved the wrong way.
- Files are read when the game starts. After a change, save, stop and press Play again. The file can stay open in Excel.

### Night tools (JSON)

A tool is an item that works at every door, without changing any CSV. While someone stands at the door and the player has a tool, the choices include "(Open your bag.)".

**Make a tool:** add one file to `Assets/StreamingAssets/Items/`, such as `silver_coin.json`:

```json
{
    "id": "silver_coin",
    "name": "Silver Coin",
    "description": "Ask them to hold it for a moment.",
    "ItemType": "tool",
    "seller": "organization",
    "price": 400,
    "maxCount": 1,
    "useText": "Hand them the coin.",
    "results": [
        {
            "condition": "vampire",
            "lines": [
                { "speaker": "self", "text": "Ow! That is hot." },
                { "text": "The coin falls to the floor." }
            ],
            "effect": "like-15",
            "note": "dropped it"
        },
        {
            "lines": [
                { "speaker": "self", "text": "Is this a trick?" }
            ],
            "note": "held it"
        }
    ]
}
```

| Field | Meaning |
| --- | --- |
| `useText` | The button. Without it, "Use" and the name |
| `usedUp` | `true`: using it costs one. Without it, the player keeps the tool |
| `results` | What can happen. The first one whose condition is true happens |

Each result has:

| Field | Meaning |
| --- | --- |
| `condition` | The same [conditions](#conditions) as in dialogue, except `once`. Empty means always |
| `lines` | At least one. `speaker`, `state` and `text` work like the [columns](#columns) of a CSV |
| `effect` | The same [effects](#effects) as in dialogue. Happens after the last line. `report`, `sign` and `die` end the visit |
| `note` | Written into the resident's file and kept for later nights. Empty means nothing |

- `lines` and `note` can use [values](#values-inside-text) such as `{shown:name}`.
- Each tool works once per visit. Afterwards the same choices come back, unless a `jump` above them is now true. So a tool that costs too much likeability gets the door slammed.
- Let the last result have no condition. If no result fits, the tool is not offered, and that can give the answer away.
- The bag is only there if the last line before the choices was spoken by a character. After narration, such as standing alone on the street, there is nobody to use a tool on.
- `seller` `supplier` sells the tool in the shop by day, `organization` and `black_market` at night.

**One resident who is different:** add `toolReactions` to their character JSON. It is a list of results with the `tool` they belong to, and it comes before the results of the tool itself. Owen is human, but allergic to garlic, so his note looks like a vampire's:

```json
"toolReactions": [
    {
        "tool": "garlic_sample",
        "lines": [
            { "speaker": "self", "text": "Keep that away from me! One bite and my whole face swells up." }
        ],
        "effect": "like-15",
        "note": "would not touch it"
    }
]
```

**Tools in the game now** (prices and numbers are placeholders):

| Tool | Seller | What it does |
| --- | --- | --- |
| `hand_mirror` | organization | Shows if someone has a reflection, but only if they like the player enough. Vampires take it badly |
| `garlic_sample` | supplier | Cheap, but some humans can not stand garlic either |
| `survey_form` | organization | Gives age, household size and hobbies at once |
| `blood_bag` | supplier | A vampire likes the player a lot more. A human is horrified |

### Change the format

| To change | Edit |
| --- | --- |
| Text, choices, likeability, order | Only the CSV |
| Your own notes | Add a column with any new name, or a row that starts with `#`. Both are ignored |
| Column order | Only the CSV. Columns are found by name |
| A new condition or effect | One line in a table at the top of `DialogueTerm.cs` |
| An effect that ends the visit, like `sign` | `EndEffects` in `DialogueTerm.cs`, a case in `Conversation.ApplyEffects`, and what `NightShift` does with the result |
| A new column or a new `type` | `DialogueFile.ReadRow` reads it, `Conversation` uses it |

For example, these two lines add `money>=100` and `money+50`:

```csharp
{ "money", (state, character) => state.player.money },                      // in NumberConditions
{ "money", (state, character, number) => state.player.money += number },    // in NumberEffects
```

To rename a condition or effect, change its name there and in every CSV that uses it. The Console lists each line that still has the old name.

---

## 6. Change the look (UI packs)

A UI pack is a folder with pictures, like a resource pack in Minecraft. It changes the buttons, boxes, backgrounds, colors and fonts of the shop and the night.

**Use a pack:** put its folder in `Assets/StreamingAssets/UiPacks/` (in a finished build: `<game>_Data/StreamingAssets/UiPacks/`). In the game, press P, or open Menu > Settings and click Look. The game remembers the choice.

**Make a pack**

1. Make a new folder in `UiPacks/`, such as `UiPacks/my_pack/`.
2. Put in only the pictures you want to change. Everything else comes from the `default` pack.
3. Press P in the game until your pack is shown. After changing a picture, press P until it comes around again. No restart needed.

| Picture (.png) | Used for | If your pack does not have it |
| --- | --- | --- |
| `button` | Every button | `default` |
| `buttonHover` | The button under the mouse | Your `button`, then `default` |
| `panel` | Results, items, staff | `default` |
| `dialogue` | What people say | Your `panel`, then `default` |
| `file` | Papers about a resident | Your `panel`, then `default` |
| `bar` | Status at the top, hints at the bottom | Your `panel`, then `default` |
| `shopBackground` | Behind the shop | `default` |
| `nightBackground` | Behind the night | `default` |

Backgrounds fill the screen and are cut at the sides if they have another shape. 1920 x 1080 fits best.

**pack.json** is optional. It can hold only the lines you want to change:

```json
{
    "name": "My pack",
    "pixelArt": true,
    "titleFonts": ["Palatino Linotype", "Times New Roman"],
    "textFonts": ["Segoe UI", "Arial"],
    "button": { "scale": 3, "border": 3, "padding": 12, "textColor": "#3B2415", "titleColor": "#A83E2E" }
}
```

| Field | Meaning |
| --- | --- |
| `name` | Shown in the settings. Without it, the folder name |
| `pixelArt` | `true` keeps hard pixels when a small picture is enlarged |
| `titleFonts`, `textFonts` | Fonts installed on the computer. The first one found is used |
| `scale` | Size of one picture pixel on a 1280 x 720 screen. 0.5 draws a picture at half size, so it stays sharp on large screens |
| `border` | How many picture pixels at each side are corner and edge. Corners are never stretched, the middle is |
| `padding` | Space between the edge and the text |
| `textColor`, `titleColor` | `#RRGGBB`. `titleColor` is also the number on a button |

`scale` to `titleColor` can be set for `panel`, `dialogue`, `file`, `bar`, `button` and `buttonHover`. When `dialogue`, `file` or `bar` borrows your `panel` picture, it uses the `panel` settings too, and `buttonHover` does the same with `button`.

`UiPacks/pixel/` is a small example with 16 x 16 pictures. Copy it to start your own.

**In code:** `UiPack` loads a pack, `PackUI` draws with it, and `PackBackground` shows the background. A new screen only calls `PackUI.DrawButton`, `DrawPanel` and `DrawBar` in `OnGUI`, and `PackUI.IsClicked` in `Update`. A new kind of box needs a `UiStyle` field and a `LoadPicture` line in `UiPack.cs`, and a picture in `default`.

---

## 7. Still to decide

**Open questions**
- How should the main story go?
- Which ending comes from a mix, such as 3 strong vampires signed and 2 turned in?
- Can ordinary vampires be signed too, or only strong ones? For now both.
- Are residents handwritten, random or mixed?
- What are the real numbers for the placeholders in `gameDefaults.json`?

**Ideas, not decided**
- A regular customer turns out to be the vampire king or the first strong vampire.
- A former agent who knows the secret tells part of the story.
- Special customers: good ones buy more or sell special items, bad ones steal or break things.
- Some items sell better or worse for a while.

**Suggestions from Claude, not accepted yet**
- Each story gets its own folder, so players can switch between stories.
- The items on sale decide what customer behavior gets recorded.
- Midway, the player learns that the organization needs an enemy to survive.

---

## 8. Development notes

### In store

1. chmgr: spawn obj
2. obj: decide which character to spawn
	- decide which character to be based on weight (seed control)
	- image to sprite function void ImgToSprite(CharacterInfo Ch, string state)
	- decide how to move (cuatom movement using json?)
	- a way to change image after character is on screen(how to trigger
	- how a character despawn(move out screen? fade?)
3. Character class design:
	- Add List movement class
	- The movement class contain:
		- speed
		- fuction(x = ... , y = ...)
		- image on move (the state)
	- this is harder than i thought, will use primetween instead.
4. events:
	- Show dialogue
	- Choose dialogue
	- scan item
	- buy item
	- restock item
5. Control flow:
	- every `x` time add character to queue (Max character in queue?) 
	- if incomming customer is normal -> trigger scan event
	- if incomming customer is special -> trigger dialogue (could be the last customer)
	- items bought by the customer should decrease the amount of item on stock(random? specific?)

### Note
- 腳色存放位置：`Assets/StreamingAssets/Ch`
- 角色資料（圖片, 名字）：`Ch/<folderName>/*.json`
- 文本：`csv` (暫時)
