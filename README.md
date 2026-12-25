# project_vampire

**English** | [繁體中文](README.zh-TW.md)

Run a shop by day. At night, visit the neighborhood as a salesman and find out who is a vampire. Then decide: turn them in, or sign them as staff.

Made with Unity 6 (`6000.6.2f1`). Characters, items and events are JSON files and dialogue is CSV files, so players can write their own stories.

## Try the game

Open `Assets/Scenes/Title.unity` in Unity and press Play.

| Key | What it does |
| --- | --- |
| WASD or arrows | Walk in the shop |
| E | Use what is next to you |
| T | Manage the staff in the shop |
| 1 to 9 | Choose the button with this number |
| Click, Space, Enter | Go on in a conversation |
| Esc | Pause, or go back |
| P | Change the look |

## Find what you need

| I want to... | Go to |
| --- | --- |
| Know what is finished | [1. What works now](#1-what-works-now) |
| Know the rules of the game | [2. How the game works](#2-how-the-game-works) |
| Start modding: folders, JSON rules, what needs code | [3. Modding basics](#3-modding-basics) |
| Add a customer, resident, vampire or story character | [4. Add a character](#4-add-a-character-json) |
| Write a conversation | [5. Write dialogue](#5-write-dialogue-csv) |
| Add goods, serums, upgrades, night tools or furniture | [6. Add items](#6-add-items-json) |
| Change numbers, prices, the size of the shop, special events or staff | [7. Change the rules](#7-change-the-rules-json) |
| Change pictures, colors, animations or menu texts | [8. Change the look](#8-change-the-look) |
| Work on the code | [9. How the code works](#9-how-the-code-works) |
| See open questions and ideas | [10. Still to decide](#10-still-to-decide) |
| Read the notes from the start of the project | [11. Development notes](#11-development-notes) |

---

## 1. What works now

**Works**

| Part | More |
| --- | --- |
| Title screen, saving and loading, pause menu, settings, case book, title cards | [Save and load](#save-and-load), [menu](#menu-and-title-cards) |
| Going from the shop to the night and back | [Day and night](#day-and-night) |
| Shop: stock, customers, line, counter, rent, loans, buying shop levels | [Shop phase](#shop-phase-25d-isometric), [the size of the shop](#the-size-of-the-shop) |
| Order computer, shelf window, prices set by the player, item pictures | [Ordering and prices](#ordering-and-prices) |
| Furniture to buy: freezer, ice cream machine, tip jar, radio, cat, flyers, lamp, coffin, coffee machine, cake display, aquarium, neon sign, fortune teller | [Furniture](#furniture) |
| Special customers: good and bad ones, thieves, conversations in the shop | [Special customers](#special-customers) |
| Vampire staff: more customers, stopped time, refilling, scanning. Staff window, needs, shop clothes | [Staff](#staff), [staff needs](#staff-needs), [clothes for the shop](#clothes-for-the-shop) |
| Inspector who looks for vampire staff | [Inspector](#inspector) |
| Night: files, items, visits, turning in, signing, death | [Night phase](#night-phase-2d-like-a-gal-game), [how a night works](#how-a-night-works) |
| Dialogue from CSV files, with error checks | [Write dialogue](#5-write-dialogue-csv) |
| Night tools that work at every door, such as a mirror or garlic | [Night tools](#night-tools) |
| Special events: a festival, a power cut, a blood moon and 11 more | [Special events](#special-events) |
| UI packs: change the look by adding a folder | [UI packs](#ui-packs) |
| Animations, and pictures drawn frame by frame for walking | [Animations](#animations), [images](#images) |
| Seed: the same seed gives the same customers, files, events and inspector visits | [Main rules](#main-rules) |

**Not finished**

| Part | Status |
| --- | --- |
| Hired humans | Planned |
| Ending scenes | Planned. The endings are only detected and shown as one line of text |
| Temporary endings 1, 2 and 4, and the main story | Planned, see [still to decide](#10-still-to-decide) |
| Sounds | None yet. The volume setting is already there |
| Pictures and many numbers | Placeholders |
| Movement presets in `Movements.cs` (enter, slide, hop, fade) | Written, but changing the picture only writes to the Console |
| Old test spawner (`SpawnCh`) | Creates the same object every 2 seconds. The shop does not use it |

---

## 2. How the game works

This section describes the finished game. Hired humans, the story and most endings are not built yet.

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
- Special customers come now and then. Good ones tip, bring presents or attract others. Bad ones scare others away or steal. The player can talk to them, and stop a thief before the door.
- Sometimes an inspector comes. The player must hide the vampire staff by interacting with them. A vampire who is seen costs a fine the first time, and ends the game the second time.

**Result**
- Shows income, cost and net income.
- The shop has a rent, which grows with its level.

**Upgrades and staff**
- Money buys a larger store, more shelves, and furniture such as a freezer, an ice cream machine or a cat, see [furniture](#furniture).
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

## 3. Modding basics

### Main rules

1. **Content goes in files, not in code.** A new character is a new folder with a JSON file and pictures.
2. **Files are checked when they load.** A broken character is skipped with an error in the Console, and the others still load.
3. **The game can be seeded.** The same seed gives the same customers, files, events and inspector visits. What the player does can still change the result.

### Folders

```
Assets/
  Scenes/                        Title, Shop and Night
  manager/                       scripts
    shop/                        shop phase scripts
    dialogue/                    reads and plays the CSV files
    night/                       night phase scripts
    events/                      special events
    animation/                   plays the motions and effects
    ui/                          UI packs, title screen, pause menu, title cards
  StreamingAssets/
    Ch/<folderName>/             one folder per character
      <folderName>.json
      default.png
    Items/<id>.json              one file per item
    Items/Pictures/<id>.png      its picture
    Shop/                        pictures of furniture
    Events/<id>.json             one file per special event
    Events/Pictures/             their pictures
    Json/households.json         homes in the neighborhood
    Json/gameDefaults.json       starting values and level bonuses
    Json/shopLayout.json         floor and furniture of each shop level
    Json/menu.json               title screen, pause menu, default settings, controls page, title cards
    Json/animations.json         how things move, and what flies up when something happens
    Effects/                     pictures for effects, such as the coin
    Dialogue/<dialogueId>.csv    one file per conversation
    UiPacks/<pack>/              pictures and colors of the UI
```

### Rules for JSON files

- Comments (`//`) and a comma after the last item are not allowed.
- Field names must match exactly, including capital letters. A misspelled field is ignored without an error.
- After a change, stop and press Play again, then look for `[Error]` in the Console.

### What needs code

| Without code | Needs code |
| --- | --- |
| Characters, the player, their pictures and walking animations, homes | A new `CharacterType` |
| Items, their pictures, prices, serums, upgrades | A new `ItemType` or stat |
| Special customers: when they come, what they want, say and cause | A new moment for a reaction |
| How much prices matter, what customers say about them | Another reason to buy or not to buy |
| Size of the shop, number and place of shelves | Nothing |
| Furniture to buy, what it costs, makes and boosts | A new `kind` of furniture, or a new type of boost |
| Animations, effects, and how fast text appears | An animation for something that has no moment yet |
| Starting values and level bonuses | A new value |
| Special events, their choices, chains of events, light and weather | A new type of effect |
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
5. Check the [rules for JSON files](#rules-for-json-files).
6. Press Play and look for `[Error]` in the Console. This needs a GameObject with `CharacterManager` in the scene. Loaded characters appear in its `characters` list.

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

### Fields for every character

| Field | Required | Meaning |
| --- | --- | --- |
| `folderName` | yes | Name of the character's folder |
| `name` | yes | Name shown in the game |
| `CharacterType` | yes | `player`, `customer`, `resident` or `npc` |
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
| `SpawnWeight` | normal customer | Whole number above 0. Higher means they come more often |
| `itemIds` | normal customer | Items they may buy, such as `["bread", "milk"]` |
| `itemsWanted` | no | Always wants this many items. Left out: `buyChance` and `maxItems` in `gameDefaults.json` decide |
| `speed` | no | 1.5 = walks 50% faster. Left out: 1 |
| `patience` | no | 2 = waits twice as long in line. Left out: 1 |
| `priceImpact` | no | 0.5 = cares half as much about high prices, 0 = not at all. Left out: 1 |
| `tip` | no | 0.2 = pays 20% more than the price |
| `steals` | no | `true` = takes the items and runs to the door |
| `reactions` | no | What they say and cause, see [reactions](#reactions) |
| `isSpecial` | no | `true` for a [special customer](#special-customers) |

#### Special customers

A special customer comes at most once a day, on top of the normal ones. They do not use `SpawnWeight`. They can use every field above, and these:

| Field | Required | Meaning |
| --- | --- | --- |
| `chancePerDay` | yes | 0.3 = comes on 30% of the days, 1 = every day. Someone with 1 is chosen first |
| `appearCondition` | no | When they can come, written like a [condition](#conditions), such as `day>=3;!flag:finn_gave_up`. Empty means always |
| `dialogueId` | this or `itemIds` | Their [conversation](#5-write-dialogue-csv). The player starts it with E, once per visit. Time stands still while they talk |
| `leavesAfterTalk` | no | `true` = goes to the door right after the conversation |

`specialCustomers` in `gameDefaults.json` limits how many come on one day. The same seed always gives the same visits.

The name of someone who can be talked to is above their head. In the shop, `visits` counts how often they came, also when the player did not talk to them. `report`, `sign` and `die` do not work in the shop, and tools can not be used there.

The samples, all ready to copy:

| Folder | What happens |
| --- | --- |
| `sample_plum` | Good: slow and patient, tips, brings garlic from the third visit on |
| `sample_bell` | Good or bad: a critic. More customers come if he gets what he wants, fewer if not. From day 3 |
| `sample_finn` | Bad: a thief. Catch him with E before he reaches the door. After the third time he gives up. From day 2 |
| `sample_grumble` | Bad at first: half as many customers come while he is inside. Talk to him, and he becomes a friend if the player stays nice |
| `sample_corvin` | Placeholder story: the regular who may be the vampire king or a strong vampire. From day 2. His talks end with `flag:corvin_trusts_you`, which nothing uses yet |

#### Reactions

A reaction is what a customer says or causes at one moment:

```json
"reactions": [
    { "when": "caught", "condition": "like>=20", "lines": ["Three times! I give up."], "effect": "money+30;flag:finn_gave_up" },
    { "when": "caught", "lines": ["Ow! Fine, take it back!"], "effect": "money+30;like+10" },
    { "when": "paid", "lines": ["Five stars!"], "customerRate": 1.8, "rateSeconds": 60 }
]
```

| Field | Meaning |
| --- | --- |
| `when` | The moment: `enter`, `soldOut`, `tooExpensive`, `paid`, `tiredOfWaiting`, `steal`, `caught`, `escape` or `leave` |
| `condition` | Same as in [dialogue](#conditions). Empty means always. Only the first reaction that fits the moment happens |
| `lines` | One of them is said. `soldOut` and `tooExpensive` can use `{item}` and `{price}` |
| `effect` | Same as in [dialogue](#effects) |
| `customerRate` | 1.5 = 50% more customers come, 0.5 = half as many |
| `rateSeconds` | How long `customerRate` works. Left out: until this customer has left |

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
| `toolReactions` | no | This resident's own answers to tools, see [night tools](#night-tools) |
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

Each frame has `x` and `y` (its bottom left corner), `width` and `height` (above 0), and `durationInSeconds` (above 0 for an animation, 0 for a still picture). Everything except the time is in pixels. `x` and `y` count from the bottom left corner of the picture: `x` to the right, `y` to the top.

An animation starts again after its last frame. `speed` in `Json/animations.json` makes all of them faster or slower.

Every character needs the state `default`. In the shop, 160 pixels are as wide as one floor tile, and the middle of the bottom edge of a frame stands on the floor.

#### Walking

The player, customers, vampire staff and the inspector use these states in the shop. All of them are optional.

| State | Shown while they walk |
| --- | --- |
| `walk` | In every direction that has no state of its own |
| `walk_right`, `walk_left` | To that side, also diagonally. If only one of them exists, the other side is its mirror image |
| `walk_up`, `walk_down` | Straight up or down the screen. In practice only the player does this, everybody else follows the tiles |

Without any of these, the `default` picture hops along. How the picture moves as a whole is the moment `person_walks` in `animations.json`. Someone with a walking picture uses `person_walks_drawn` instead, which has no motion, because their legs already move.

```json
{
    "state": "walk",
    "isAnimation": true,
    "spriteSheetFileName": "default.png",
    "frames": [
        { "x": 128, "y": 0, "width": 128, "height": 256, "durationInSeconds": 0.13 },
        { "x": 256, "y": 0, "width": 128, "height": 256, "durationInSeconds": 0.13 }
    ]
}
```

Examples: `sample_customer` has `walk`, `sample_vera` has only `walk_right`, and `player` has three directions.

#### Clothes for the shop

A character with the state `InShop` looks different in the shop than at night, so staff are easy to recognize. `default` and the other states are still used at the door and in conversations.

| State | Used instead of |
| --- | --- |
| `InShop` | `default` |
| `InShop_walk`, `InShop_walk_right`, `InShop_walk_left`, `InShop_walk_up`, `InShop_walk_down` | The same state without `InShop_`. All optional |

Someone with `InShop` never uses the normal walking states in the shop, so their clothes do not change while they walk. Without any `InShop_walk` state, the `InShop` picture hops along. Without `InShop`, nothing changes.

Examples: `sample_vera` and `sample_nora` have `InShop` and `InShop_walk_right` in `in_shop.png`. The windows of the shop use these pictures too.

#### The player

The player is the folder `Ch/player`, with `"CharacterType": "player"`. Replace `player.png` or change the frames in `player.json` to change how they look. There must be exactly one character of this type. If it is missing or broken, the Console says so and the player keeps the old picture from the scene, `Assets/Obj/shop/player.png`.

How fast the player walks is `player.speed` in `Json/gameDefaults.json`.

---

## 5. Write dialogue (CSV)

One conversation is one file: `Assets/StreamingAssets/Dialogue/<dialogueId>.csv`. A character uses it by having the same `dialogueId` in their JSON.

Residents use these files at night, and special customers use them in the shop. A file with an error is skipped, and the Console says which line is wrong.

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
| `state` | Which picture to show, a `state` from `Images`. Empty keeps the current one. For a line without a character it is a [moment](#animations) to play, such as `door_opens` or `door_closes` |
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
| `tool:hand_mirror` | The player used this [tool](#night-tools) on this resident, now or on an earlier visit |
| `serums>=3` | The player took 3 or more serums |
| `staff>=1` | At least one vampire works for the player |
| `money>=100` | The player has 100 or more |
| `vampire` | This resident is a vampire. Only for files that humans and vampires share |
| `once` | This choice was not picked yet during this visit |

Numbers can use `>=`, `<=`, `>`, `<` or `=`. Put `!` in front of `clue`, `flag`, `item`, `tool` or `vampire` for "not", such as `!item:ancient_contract`.

### Effects

| Write | What it does |
| --- | --- |
| `like+10`, `like-10` | Changes this resident's likeability |
| `money+50`, `money-50` | Gives or takes money. Check `money>=50` first. The shop's result shows it under "Tips and deals", the night's result does not show it |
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

### Rules for CSV files

- Choices come last in a block. At least one must have no condition, or the player can get stuck.
- A block without choices must finish with a `line` that has a `next` and no condition.
- `choice` and `jump` always need a `next`.
- Do not sort the rows. Their order matters.
- Text with a comma needs quotes: `"All right, go on."`. Excel does this by itself.
- A row whose `block` starts with `#` is a note and is ignored.
- In Excel, save as "CSV UTF-8", or Chinese text will break. The Console reports a file saved the wrong way.
- Files are read when the game starts. After a change, save, stop and press Play again. The file can stay open in Excel.
- You can add your own notes column with any new name. It is ignored, and the order of the columns does not matter.

---

## 6. Add items (JSON)

One JSON file per item in `Assets/StreamingAssets/Items/`. The easiest way is to copy a file that is already there.

### Kinds of items

`ItemType` decides what the item is:

| `ItemType` | What it is |
| --- | --- |
| `goods` | Sold to customers. Needs `sellPrice`, can have `priceImpact` |
| `tool` | Used at night or given to staff, such as a hand mirror, the emergency button or a blood bag. See [night tools](#night-tools) |
| `serum` | Raises a stat once taken |
| `upgrade` | Works as soon as it is bought |
| `ingredient` | Used up by a machine in the shop |
| `furniture` | Stands in the shop once it is bought. See [furniture](#furniture) |

Every item can have `id`, `name`, `description`, `seller`, `price`, `priceIncrease`, `maxCount` and `picture`.

### Item fields

- `seller` is `supplier`, `organization` or `black_market`. `machine` means that nobody sells it, because a machine in the shop makes it.
- Goods with `storedIn` need that furniture, e.g. `"storedIn": "freezer"`. Customers only ask for them once the player has it.
- `onlyIfOnShelf` `true` means that customers only want these goods while they are on a shelf. Nobody asks for them or misses them before that. Use it for everything that is not a basic food, or customers want so many things that they find nothing.
- `priceIncrease` is added to the price for each one the player already has or used. `maxCount` 0 means no limit.
- `picture` is a file in `Items/Pictures/`. Left out, it is `<id>.png`. The pictures there are 128 x 128 pixels.
- `priceImpact` is how much customers care about the price of these goods: 1 is normal, 2 is twice as much, 0 is not at all. Left out, it is 1.
- A serum needs a `stat`. An upgrade needs a `stat`, `unlockFileFields` (what resident files show), or both.
- `stat` is `speed`, `charm` (more likeability at a resident's first visit), `filesPerNight`, `bargain` (lower prices at the supplier) or `bonus` (more money for each vampire turned in), and `levels` is how many levels it adds.
- A customer's `itemIds` must be ids of goods.
- A tool with `results` can be used at any door at night, see [night tools](#night-tools).

### Night tools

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
| `cookie_box` | supplier | Everybody likes it. Most vampires do not eat them, but Nora does |
| `thermometer` | organization | Vampires are cold. Needs some likeability, and a human who comes from the garden is cold too |
| `uv_lamp` | organization | Works on everybody, but costs a lot of likeability |
| `holy_water` | organization | Cheap and sure, used up, and nearly ruins the friendship. Deadly with a strong vampire such as Vera |
| `photo_album` | black_market | Vampires know people from 1890. Everybody likes to look at it |
| `vintage_wine` | black_market | A lot of likeability, for example before the ancient contract |

### Furniture

Each piece of furniture is an item in `StreamingAssets/Items/` with `"ItemType": "furniture"`. The player buys it once, in the Furniture tab of the computer and before opening. It then stands at its place in [shopLayout.json](#the-size-of-the-shop). For a new one, add the item, a picture `Shop/<id>.png`, and a place in every level from the first one on. No code is needed.

`kind` decides what it does:

| `kind` | What E does | Fields |
| --- | --- | --- |
| `storage` | A shelf for goods with `storedIn` | `capacity` (grows with the shop level) |
| `machine` | Turns one ingredient into goods, which customers take by themselves | `makes`, `from`, `amount`, `seconds`, `capacity` |
| `boost` | Switches its `effects` on for a while | `effects`, `seconds`, `restSeconds`, `usesPerDay`, `costPerUse`, `useText`, `stopText`, `activePicture`, `animation` |
| `tips` | Takes out the tips | `chance` (0.25 = for 25% of the items), `part` (of the price), `room` (most money in it) |
| `hiding_place` | Hides several vampires from the inspector at once | `room`, `useText` |

```json
{
    "id": "radio",
    "name": "Radio",
    "description": "Music brings in 30% more customers for 45 seconds. Then it needs a break.",
    "ItemType": "furniture",
    "seller": "supplier",
    "price": 180,
    "kind": "boost",
    "useText": "Turn on the radio",
    "activePicture": "radio_on.png",
    "animation": "radio_starts",
    "effects": [
        { "type": "more_customers", "value": 1.3 }
    ],
    "seconds": 45,
    "restSeconds": 45
}
```

- `effects` types are `more_customers`, `patience` (time in line), `buy_chance` (accepting a price) and `staff_speed`. Everything is multiplied by `value`, so 1.3 is 30% more and 0.85 is 15% less.
- `seconds` 0 means that it stays on until the player uses it again, like the lamp. `usesPerDay` 0 means no limit.
- `moreCustomersPerMinute` works for every kind, all day and without pressing E.
- `animation` is a moment in `Json/animations.json`.
- Boosts only work while the shop is open. Tips left in the jar are taken out at the end of the day. A machine finishes what it started.
- Goods in a freezer or machine are saved like goods on a shelf. Vampires who restock refill a freezer, but do not start machines.

---

## 7. Change the rules (JSON)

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
| `player.bargain` (0.1 = everything from the supplier costs 10% less) | 0 * | +0.1 * | bargain serums taken |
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
| `specialCustomers.mostPerDay` (0 = none) | 2 * | | |
| `specialCustomers.talkSeconds` (someone with a conversation waits this long before leaving) | 15 * | | |
| `specialCustomers.thiefSpeed` (how fast a thief runs to the door, 1 = as fast as they walk) | 0.8 * | | |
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
| `night.bonusIncrease` (added to that bonus for each level of the stat `bonus`) | 100 * | | |
| `night.finePerHuman` | 1000 * | | |
| `night.humansUntilFired` (in the whole game, 0 = never) | 3 * | | |
| `night.strongVampiresToEnd` (0 = the story never ends) | 5 | | |
| `night.canRetryAfterDeath` | false | | |
| `events.shopChance` (0.4 = a special event on 40% of the days, 0 = only events with `days` or `mustHappen`) | 0.4 * | | |
| `events.nightChance` (the same for the nights) | 0.35 * | | |
| `events.firstDay` (no event by chance before) | 2 * | | |
| `save.slots`, `save.endingDeletesAutosave` | 3, true | | |

\* Placeholder, not decided yet. The two `save` values are explained in [save and load](#save-and-load).

### Ordering and prices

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

### The size of the shop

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
- `"type": "furniture"` is a place for something the player can buy. `id` is the id of the item. The first level with a place for it is the level at which it can be bought, and every later level needs a place too.
- A shelf `id` that is not in the scene makes a new shelf. The goods are saved under this `id`, so keep it the same in all levels.
- `picture` is a file in `StreamingAssets/Shop/`: 128 pixels wide, with the middle of the floor tile 32 pixels above the bottom edge.
- Leave a free cell in front of the counter and beside every shelf.
- Furniture that is in the scene but not in the file stays where it is.
- Without the file, the shop stays as it is in the scene.

### Special events

Some days and nights are special: a festival fills the shop, the power goes out, or the moon is red. **An event is one JSON file in `StreamingAssets/Events/`**, so a new one needs no code. The easiest way is to copy a file that is already there.

```json
{
    "id": "power_cut",
    "name": "Power Cut",
    "scene": "Shop",
    "picture": "power_cut.png",
    "text": "The lights will be off for a while around noon.",
    "from": 0.35,
    "to": 0.65,
    "startText": "The lights go out!",
    "effects": [
        { "type": "customers", "value": 0.7 }
    ],
    "choices": [
        { "text": "Rent a generator (150)", "condition": "money>=150", "effect": "money-150", "stopsEvent": true, "result": "It is loud, but the lights stay on." },
        { "text": "Light a candle and wait", "result": "It will be dark." }
    ],
    "light": "#2A3050",
    "lamp": 2.5
}
```

**To try an event at once,** give it `"days": [1]` and start a new game.

**When it happens.** The seed and the day decide, at most one event for each day and one for each night.

| Field | Meaning |
| --- | --- |
| `scene` | `Shop` or `Night` |
| `weight` | How often it is chosen, compared with the other events. Left out, it is 10. 0 = never by chance |
| `firstDay`, `lastDay` | Not before or after this day. 0 = no limit |
| `days` | Happens on exactly these days, and on no others |
| `mustHappen` | `true` = happens as soon as everything else fits, without luck. For story events |
| `once` | `true` = only one time in a game |
| `waitDays` | Days before it can come again. Left out, it is 3 |
| `condition` | The same as in [dialogue](#conditions), such as `flag:kept_crate` or `staff>=1` |

**What it does.**

| Field | Meaning |
| --- | --- |
| `effect` | Happens at once, the same as in [dialogue](#effects): `money+200; give:bread; flag:name` |
| `effects` | Changes the rules for this day or night, see the next table |
| `choices` | Up to 4 answers. Each has a `text` and can have `condition`, `effect`, `effects`, `result` (shown afterwards) and `stopsEvent` (`true` = the event itself does not happen). One choice must have no condition |
| `from`, `to` | Only a part of the opening time: 0 is the start, 1 the end. Left out, the whole day. Only in the shop |
| `startText`, `endText` | Shown when that part begins and ends |

Conditions and effects that need a person, such as `like`, `clue` or `sign`, do not work here. A choice can set a flag that a later event asks for: `grey_coat` and `crate_opens` do this.

| `type` in `effects` | `value` | Scene |
| --- | --- | --- |
| `customers`, `customer_limit`, `customer_speed`, `patience` | Multiplied: 1.5 = 50% more | Shop |
| `max_items` | Added to the most items one customer wants | Shop |
| `crave` | 0.5 = half of all wishes are this `item` | Shop |
| `pay_more` | Multiplied: 1.5 = 50% more feels like the normal price. With `item`, only for this item | Shop |
| `buy_price` | Multiplied: 0.6 = orders cost 40% less. With `item`, only for this item | Both |
| `open_time` | Seconds, added. Below 0 = shorter | Shop |
| `rent`, `staff_speed`, `player_speed` | Multiplied | Shop |
| `inspector_chance` | 0 = no inspector today, 1 = comes for sure. Never before `inspector.firstDay` | Shop |
| `files`, `vampires` | Added: more files, or more files that belong to a vampire | Night |
| `visit_limit` | The most doors tonight | Night |
| `like` | Added to the likeability at every door | Night |
| `salary`, `bonus`, `fine` | Multiplied | Night |
| `show_field` | No value, but a `field` that all files show tonight, such as `hobbies` | Night |

**How it looks.**

| Field | Meaning |
| --- | --- |
| `picture` | A file in `Events/Pictures/`, 480 x 300 pixels |
| `light` | A color over the shop, or over the night background |
| `lamp` | Radius of a lamp around the player, for a dark shop |
| `weather` | Things that fall behind the shop: `colors`, `count`, `speed` (below 0 = they rise), `sway`, `size`, `length` (1 = square, 18 = rain), `soft` (`true` = soft edges, for fog) |
| `moment` | An animation when it begins, a name from `moments` in `Json/animations.json` |

How often events come is in `events` in `gameDefaults.json`. A save is made before the event, so loading brings the same event again and the player can answer differently.

### Staff

A signed vampire helps with their `shopEffects`, see [the list](#shop-effects).

- `more_customers` and `stop_time` work without doing anything. The time of several `stop_time` is added up, and several `more_customers` are multiplied.
- `restock` and `cashier` are jobs. Only vampires with a job walk around in the shop. One with both jobs serves customers first.
- A vampire who restocks refills shelves from the storage, also before opening. The player still buys the goods and chooses what each shelf holds.
- Staff costs nothing for now.

**The staff window:** press T, or click Manage in the staff list on the right. It shows what everybody is doing, how much they like you and what they ask for.

- Each job of a vampire can be switched on and off at any time. What they are doing right now is finished first.
- The choices are kept in `CharacterState` (`stoppedJobs`), so they are saved with the game.

### Staff needs

On some days a vampire with a job asks for something from `needs` in their JSON. The wish is shown above their head.

- Stand next to them with the item in storage and press E. Their likeability goes up. The supplier sells blood bags.
- Ignoring a need costs nothing. It is gone the next day.
- Each vampire asks at most once a day. Only vampires who walk around in the shop ask.
- The more a vampire likes the player, the faster they walk and work: up to 50% faster at likeability 100 (`staff.likeabilitySpeedBonus`).

### Inspector

From day 3 on, an inspector comes on some days while the shop is open. The seed and the day decide when.

1. A warning at the top counts down the seconds until the inspector comes in.
2. Stand next to each vampire and press E to hide them. A hidden vampire does not work. The effects `more_customers` and `stop_time` go on.
3. The inspector walks past every shelf and the counter, and sees vampires up to 3 cells away.
4. When the inspector is gone, the vampires come back by themselves.

- The first visit where a vampire is seen costs a fine. The second one ends the game. This count stays for the whole game.
- Closing the shop after the warning does not stop the visit. If the shop closes before the warning, nobody comes.
- Vampires without a job are not in the shop, so they can not be seen.
- The inspector is an ordinary `npc` character. Change `inspector.character` in `gameDefaults.json` to use another one.

### How a night works

- Files of normal residents are chosen by the seed and the day. A vampire is only chosen if the files can show a clue. Special residents come on top, while their `appearCondition` is true.
- A file shows what the record says and what the player heard or saw at the door, for humans too, so the player has to compare.
- Everybody can be visited once per night, and the player can go home at any time.
- A vampire who is turned in or signed does not come back. A human who is turned in is released, with likeability 0.
- A death ends the game. Set `night.canRetryAfterDeath` to true to let the player start that visit again instead.
- The black market opens when dialogue sets `flag:black_market_open`.
- Fines can push the money below 0. The bank then has to help on the next day.

**Try it:** `sample_dealer` appears from day 2 and opens the black market. After that `sample_vera`, a strong vampire, appears.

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

---

## 8. Change the look

### UI packs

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

### Animations

`StreamingAssets/Json/animations.json` has everything that moves. Animations are only for the eyes. They never change what happens in the game, and they stand still in the pause menu.

| Field | Meaning |
| --- | --- |
| `speed` | 1 = normal, 2 = twice as fast, 0 = no animations at all |
| `lettersPerSecond` | How fast the text of a conversation appears, 0 = all at once. A click shows the rest |
| `motions` | Movements with a name, such as `hop` or `shake` |
| `moments` | Things that happen in the game, such as `item_sold`, and what is shown then |

**A motion** is a list of `keys`. Each key says how the picture looks `at` that many seconds, and the game fills in everything between them. All values are differences from standing still, so leave out what does not change. `"loops": true` starts it again and again.

```json
{
    "name": "hop",
    "keys": [
        { "at": 0 },
        { "at": 0.1, "y": 0.25, "stretchX": -0.08, "stretchY": 0.1 },
        { "at": 0.3 }
    ]
}
```

| Key field | Meaning |
| --- | --- |
| `x`, `y` | To the right and up. 1 is one floor tile in the shop, or 100 pixels in a window |
| `stretchX`, `stretchY` | 0.2 = 20% larger, -0.5 = half as large |
| `turn` | Degrees to the left |
| `fade` | 0 = visible, 1 = invisible |

**A moment** has the `motion` of the person or thing itself, a `flashColor` for the whole screen, and `effects` that fly up from there. All three can be left out. To switch a moment off, keep only its `name`.

```json
{
    "name": "customer_paid",
    "motion": "hop",
    "effects": [
        { "picture": "heart.png", "motion": "float_up", "size": 24, "height": 1.3 }
    ]
}
```

| Effect field | Meaning |
| --- | --- |
| `picture` | A file in `StreamingAssets/Effects`, or `{item}` for the picture of the item |
| `text`, `color` | Words instead of a picture. `{value}` is filled in by the game, such as the price |
| `isStamp` | `true` = the text gets a frame like a rubber stamp |
| `motion` | Also decides how long the effect is there |
| `size`, `height` | Height in pixels, and how far above the feet it starts (1 = one floor tile) |
| `count`, `spread`, `delay` | How many, how far to the sides, and seconds before the first one and between them |
| `fliesToTarget` | `true` = flies to the other person or thing, such as from the shelf to the customer |

In a dialogue CSV for the night, a line without a character can play a moment: write its name in the `state` column. `door_opens` and `door_closes` also move the door. It opens by itself when somebody speaks.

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

---

## 9. How the code works

### Character classes

Every character is a `CharacterInfo`. `CharacterType` in the JSON decides which class it becomes.

```
CharacterInfo        folderName, name, isVampire, shopEffects, Images
  PlayerInfo         "player"     the player in the shop
  CustomerInfo       "customer"   shop phase
  ResidentInfo       "resident"   night phase
  NpcInfo            "npc"        story only
```

To get characters in code, use `GetCharacters<ResidentInfo>()` from `CharacterManager`.

### Item classes

One JSON file per item in `StreamingAssets/Items/`. `ItemType` decides which class it becomes.

```
ItemInfo             id, name, description, seller, price, priceIncrease, maxCount, picture
  GoodsInfo          "goods"      sold to customers, needs sellPrice, can have priceImpact
  ToolInfo           "tool"       used at night or given to staff, such as a hand mirror, the emergency button or a blood bag
  SerumInfo          "serum"      raises a stat once taken
  UpgradeInfo        "upgrade"    works as soon as it is bought
  IngredientInfo     "ingredient" used up by a machine in the shop
  FurnitureInfo      "furniture"  stands in the shop once it is bought
```

### Day and night

`GameFlow` changes the scene: `Title`, then `Shop`, then `Night`, then `Shop` on the next day.

- `GameState.Current` stays while the scenes change. It holds money, items, shelf stock, loans, likeability, staff, flags and the day.
- The day goes up when the player comes home from the night. A loan of day 1 is due at the end of shop day 8.
- The player can only go out once the bills are paid.
- After an ending, New game starts again on day 1 in the shop.
- Signed vampires work in the shop from the next day on, see [staff](#staff).
- All three scenes have to be in the build list. If one is missing, the Console says so: use the menu Tools > Vampire > Add scenes to the build list. It puts Title first, so a finished build starts there.
- Starting Play in `Shop.unity` or `Night.unity` works too. It begins a new game on day 1 without the title screen.

### Shop scripts

In `manager/` and `manager/shop/`, except `WalkPicture`, which is in `manager/animation/`.

| Script | Job |
| --- | --- |
| `GameFlow` | Goes from the shop to the night, to the next day, or to a new game |
| `GameState`, `PlayerState` | What survives into the night and the next day: seed, day, shop level, money, items, shelves, loans |
| `ShopDay` | The rules: phases, timer, who comes, sales, rent and bills. Does not touch the scene |
| `ShopManager` | Connects the rules to the scene and creates customers |
| `ShopObject` | Main class of `Shelf`, `Counter`, `ShopComputer` and `Entrance` |
| `ShopScreen` | Main class of the windows: `ComputerScreen`, `ShelfScreen` and `StaffScreen` |
| `ShopLayout`, `ShopCamera` | Floor and furniture of the shop level, and a camera that shows all of it |
| `ShelfDisplay` | The goods standing on a shelf |
| `GamePictures` | Loads pictures of items and furniture |
| `ShopCustomer`, `ShopPlayer` | Movement and actions |
| `SpecialVisit`, `CustomerReaction` | Which special customers come today, and what a customer says or causes |
| `TalkView` | The conversation with a customer on the screen |
| `ShopMap`, `GridPath` | Where people can walk, and the shortest way |
| `CharacterSprites` | Turns the frames of a character's picture into sprites |
| `WalkPicture` | Chooses the picture of someone who walks or stands |
| `ShopTestUI` | The screen. Click a button or press its number |

**Furniture**

| Script | Job |
| --- | --- |
| `FurnitureClass.cs` | The kinds and their checks |
| `FurnitureDay` | The rules: boosts, machines and tips. Part of `ShopDay` |
| `BoostFurniture`, `ShopMachine`, `TipJar`, `HidingPlace` | What E does. A freezer is a normal `Shelf` |
| `MachineScreen` | The window of a machine |

**Staff**

| Script | Job |
| --- | --- |
| `ShopEffect` in `CharacterClass.cs` | The kinds of effects and their checks |
| `ShopDay` | Uses `more_customers` and `stop_time` |
| `StaffScreen` | The staff window |
| `ShopStaff` | The two jobs. `ShopManager` creates one for each vampire with a job |
| `ShopWalker` | Main class of `ShopStaff`, `ShopCustomer` and `ShopInspector` |
| `StaffNeed` | Who asks for what today |
| `IShopInteractable` | What the player can use with E: furniture and staff |

**Inspector**

| Script | Job |
| --- | --- |
| `Inspection` | The rules: when the inspector comes, and who was seen. Does not touch the scene |
| `ShopInspector` | Walks through the shop and looks around |

### Night scripts

In `manager/dialogue/` and `manager/night/`.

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

### Event scripts

In `manager/events/`.

| Script | Job |
| --- | --- |
| `DayEvent` | The fields above and their checks. `EventEffect.Kinds` lists the types |
| `GameEvents` | Loads the files, chooses the event and gives the rules their numbers |
| `EventView`, `EventLook` | The window and its choices, the light and the weather |

### Menu, look and save scripts

In `manager/ui/`, except `SaveGames`, which is in `manager/`.

| Script | Job |
| --- | --- |
| `GameMenu` | The title screen, the pause menu and the title cards. Creates itself, so it is in no scene. `Title.unity` only has a camera |
| `CaseBook` | The case book page |
| `GameSettings` | Saves and applies the settings |
| `MenuData` | Loads and checks `menu.json` |
| `UiPack`, `PackUI`, `PackBackground` | Loads a pack, draws with it, and shows the background |
| `SaveGames` | Saves, loads and keeps the older autosave |

### Add something new in code

- **A character type:** make a class that inherits from `CharacterInfo` in `CharacterClass.cs`, override `Validate`, and add a `case` in `CharacterManager.Parse`.
- **A default value:** add it to the JSON and add a field with the same name in `GameDefaults.cs`.
- **A window for new furniture:** make a class that inherits from `ShopScreen`, describe it in `Build`, and call `shop.ShowScreen(this, new MyScreen(shop))` in `Interact`.
- **A type of event effect:** one line in `EventEffect.Kinds`, and one `GameEvents.Factor("type")`, `Sum` or `Get` where the game uses the value.
- **A staff job:** add it to `ShopEffect.Types` and `ShopEffect.Jobs`, and write the work in `ShopStaff`. The window gets its button by itself.
- **A screen:** start its `Update` with `if (GameMenu.UsesInput()) return;` and call `GameMenu.DrawButton()` in `OnGUI`. If it uses Esc itself, call `GameMenu.EscapeIsUsed()` in that frame. The pause sets `Time.timeScale` to 0, so everything that uses `Time.deltaTime` or `WaitForSeconds` stops by itself.
- **Data to save:** put it in `GameState` or `PlayerState` as a public field of a simple type, and it is saved by itself. Old saves get the default value for it. If old saves can not work anymore, raise `Version` in `SaveGames`.
- **Drawing a screen in the look of the pack:** call `PackUI.DrawButton`, `DrawPanel` and `DrawBar` in `OnGUI`, and `PackUI.IsClicked` in `Update`. A new kind of box needs a `UiStyle` field and a `LoadPicture` line in `UiPack.cs`, and a picture in `default`.
- **An animation moment:** one line, `GameAnimations.Play("cat_petted", cat);`, and an entry with that name in the file. More examples are at the top of `GameAnimations.cs`.

#### Read a default value

```csharp
float playerSpeed = GameState.Current.player.Speed;                                 // speed serums included
int rent = GameDefaults.Current.shop.rentPerDay.CountAtLevel(GameState.Current.shopLevel);   // whole number, rounded down
```

#### Change the format

| To change | Edit |
| --- | --- |
| Text, choices, likeability, order | Only the CSV |
| Your own notes | Add a column with any new name, or a row that starts with `#`. Both are ignored |
| Column order | Only the CSV. Columns are found by name |
| A new condition or effect | One line in a table at the top of `DialogueTerm.cs` |
| An effect that ends the visit, like `sign` | `EndEffects` in `DialogueTerm.cs`, a case in `Conversation.ApplyEffects`, and what `NightShift` does with the result |
| A new column or a new `type` | `DialogueFile.ReadRow` reads it, `Conversation` uses it |

For example, these two lines are all that `money>=100` and `money+50` need:

```csharp
{ "money",  (state, character) => state.player.money },                     // in NumberConditions
{ "money", (state, character, number) => state.player.money += number },    // in NumberEffects
```

To rename a condition or effect, change its name there and in every CSV that uses it. The Console lists each line that still has the old name.

### Set up the scenes

The menu Tools > Vampire builds the test scenes again: delete the old scene first, then use Build shop test scene or Build night test scene. Saving a script during Play mode breaks the running game, so stop and press Play again.

**The shop by hand**

1. Make a scene `Shop` with a camera and a Global Light 2D.
2. In `Assets/Settings/Renderer2D`, Transparency Sort Mode has to be Custom Axis (0, 1, 0). This is already set.
3. Create an Isometric Tilemap and paint the floor. A cell without a tile is a wall.
4. Make an object `ShopMap` with the `ShopMap` script and give it the floor tilemap.
5. Under it, add sprites with the `Shelf`, `Counter` and `Entrance` scripts. Each shelf needs its own `shelfId`. The entrance stands on a floor tile, and the counter's `lineDirection` points to free floor.
6. Make a customer prefab with a Sprite Renderer and `ShopCustomer`.
7. Make a player with a Sprite Renderer and `ShopPlayer`, on a floor tile.
8. Make an object with `CharacterManager`, `ShopManager` and `ShopTestUI`, and fill in the references.
9. Set Sprite Sort Point to Pivot on every Sprite Renderer of a character or piece of furniture.

**The night by hand**

A camera and one object with `CharacterManager`, `NightManager` and `NightTestUI`, with the references filled in.

---

## 10. Still to decide

**Open questions**
- How should the main story go?
- Which ending comes from a mix, such as 3 strong vampires signed and 2 turned in?
- Can ordinary vampires be signed too, or only strong ones? For now both.
- Are residents handwritten, random or mixed?
- What are the real numbers for the placeholders in `gameDefaults.json`?

**Ideas, not decided**
- A regular customer turns out to be the vampire king or the first strong vampire. `sample_corvin` is a placeholder for this.
- A former agent who knows the secret tells part of the story.
- Some items sell better or worse for a while.

**Suggestions from Claude, not accepted yet**
- Each story gets its own folder, so players can switch between stories.
- The items on sale decide what customer behavior gets recorded.
- Midway, the player learns that the organization needs an enemy to survive.

---

## 11. Development notes

Early notes from the start of the project. Some of them are already built in another way.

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
