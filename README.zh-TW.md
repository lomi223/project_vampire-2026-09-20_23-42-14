# project_vampire

[English](README.md) | **繁體中文**

白天經營商店，晚上扮成推銷員拜訪附近的居民，找出誰是吸血鬼。接著由你決定：把他們交給組織，或是簽下他們當員工。

使用 Unity 6（`6000.6.2f1`）製作。角色、物品和事件是 JSON 檔，對話是 CSV 檔，所以玩家可以寫自己的故事。

> 欄位名稱、檔名、id 和指令在程式裡都是英文，請照原樣輸入，不要翻譯。遊戲畫面目前也是英文，所以按鈕名稱保留英文。

## 試玩

在 Unity 開啟 `Assets/Scenes/Title.unity`，按下 Play。

| 按鍵 | 作用 |
| --- | --- |
| WASD 或方向鍵 | 在商店裡走動 |
| E | 使用旁邊的東西 |
| T | 管理商店員工 |
| 1 到 9 | 選擇該編號的按鈕 |
| 滑鼠點擊、空白鍵、Enter | 繼續對話 |
| Esc | 暫停，或返回 |
| P | 更換介面外觀 |

## 快速查找

| 我想要…… | 前往 |
| --- | --- |
| 知道哪些部分已經完成 | [1. 目前完成的部分](#1-目前完成的部分) |
| 了解遊戲規則 | [2. 遊戲怎麼玩](#2-遊戲怎麼玩) |
| 開始製作模組：資料夾、JSON 規則、哪些要寫程式 | [3. 模組基礎](#3-模組基礎) |
| 新增顧客、居民、吸血鬼或劇情角色 | [4. 新增角色](#4-新增角色json) |
| 撰寫對話 | [5. 撰寫對話](#5-撰寫對話csv) |
| 新增商品、藥劑、升級、夜間工具或家具 | [6. 新增物品](#6-新增物品json) |
| 修改數值、價格、商店大小、特殊事件或員工 | [7. 修改規則](#7-修改規則json) |
| 修改圖片、顏色、動畫或選單文字 | [8. 修改外觀](#8-修改外觀) |
| 修改程式 | [9. 程式架構](#9-程式架構) |
| 查看未決定的問題和想法 | [10. 尚未決定](#10-尚未決定) |
| 閱讀專案初期的筆記 | [11. 開發筆記](#11-開發筆記) |

---

## 1. 目前完成的部分

**可以使用**

| 部分 | 詳細說明 |
| --- | --- |
| 標題畫面、存檔與讀檔、暫停選單、設定、案件簿、標題卡 | [存檔與讀檔](#存檔與讀檔)、[選單](#選單與標題卡) |
| 從商店進入夜晚，再回到商店 | [白天與夜晚](#白天與夜晚) |
| 商店：庫存、顧客、排隊、櫃檯、租金、貸款、購買商店等級 | [商店階段](#商店階段25d等角視角)、[商店大小](#商店大小) |
| 訂貨電腦、貨架視窗、玩家自訂價格、物品圖片 | [訂貨與價格](#訂貨與價格) |
| 可購買的家具：冷凍櫃、冰淇淋機、小費罐、收音機、貓、傳單、燈、棺材、咖啡機、蛋糕櫃、水族箱、霓虹燈、算命機 | [家具](#家具) |
| 特殊顧客：好的和壞的、小偷、店內對話 | [特殊顧客](#特殊顧客) |
| 吸血鬼員工：增加顧客、停止時間、補貨、結帳。員工視窗、需求、店內服裝 | [員工](#員工)、[員工需求](#員工需求)、[店內服裝](#店內服裝) |
| 尋找吸血鬼員工的稽查員 | [稽查員](#稽查員) |
| 夜晚：檔案、物品、拜訪、舉報、簽約、死亡 | [夜晚階段](#夜晚階段2d類似-galgame)、[夜晚如何運作](#夜晚如何運作) |
| 從 CSV 檔讀取對話，並檢查錯誤 | [撰寫對話](#5-撰寫對話csv) |
| 在每一戶門口都能用的夜間工具，例如鏡子或大蒜 | [夜間工具](#夜間工具) |
| 特殊事件：慶典、停電、血月，另外還有 11 個 | [特殊事件](#特殊事件) |
| UI 包：新增一個資料夾就能更換外觀 | [UI 包](#ui-包) |
| 動畫，以及逐格繪製的走路圖片 | [動畫](#動畫)、[圖片](#圖片) |
| 種子：相同的種子會產生相同的顧客、檔案、事件和稽查 | [主要原則](#主要原則) |

**尚未完成**

| 部分 | 狀態 |
| --- | --- |
| 僱用人類 | 計畫中 |
| 結局場景 | 計畫中。目前只會偵測結局，並顯示一行文字 |
| 暫定結局 1、2、4，以及主線劇情 | 計畫中，見[尚未決定](#10-尚未決定) |
| 音效 | 還沒有。音量設定已經做好了 |
| 圖片和許多數值 | 暫時使用的內容 |
| `Movements.cs` 裡的預設動作（進場、滑動、跳躍、淡入淡出） | 已寫好，但更換圖片時只會在 Console 顯示訊息 |
| 舊的測試生成器（`SpawnCh`） | 每 2 秒產生同一個物件。商店沒有使用它 |

---

## 2. 遊戲怎麼玩

這一節描述的是完成後的遊戲。僱用人類、劇情和大部分結局都還沒做好。

### 故事（暫定）

人類和吸血鬼一直在交戰，直到 2000 年，政府和吸血鬼之王達成協議。政府仍然害怕強大的吸血鬼，所以成立了一個地下組織來收容或消滅他們。玩家是組織的探員。

### 一天的流程

```
商店：準備 -> 營業 -> 結算
夜晚：準備 -> 調查 -> 結算
      然後進入下一天
```

### 商店階段（2.5D，等角視角）

**準備**
- 在電腦訂購物品，一次一個或一次多個。
- 和貨架互動，選擇要放什麼商品和售價。價格高時，購買的顧客會變少。
- 在電腦購買更高的商店等級。商店會變大，顧客也會變多，但租金同樣會增加，而且從當天開始計算。
- 和入口互動，開始營業。

**營業**
- 顧客會在店裡走動。他們會買東西並走到櫃檯，或是什麼都不買就離開。
- 有顧客在櫃檯時和櫃檯互動，就能掃描商品並賺錢。
- 玩家仍然可以訂貨、補貨和改價格。
- 顧客會顯示他們在找什麼，太貴或賣完時會抱怨。
- 商店等級限制店內能容納多少顧客。商店等級和販售的商品會影響顧客上門的頻率。
- 預設 3 分鐘後，或玩家和入口互動時，就不再有新顧客進來。店內的顧客都結束後，這個階段才會結束。再互動一次會請所有人離開。
- 排隊太久的顧客會不付錢就離開，商品會回到倉庫。
- 特殊顧客偶爾會出現。好的會給小費、送禮物或吸引其他人，壞的會嚇跑其他人或偷東西。玩家可以和他們說話，也可以在小偷到門口之前攔住他。
- 有時稽查員會來。玩家必須和吸血鬼員工互動，把他們藏起來。吸血鬼第一次被看到要付罰款，第二次遊戲就會結束。

**結算**
- 顯示收入、成本和淨收入。
- 商店有租金，會隨等級增加。

**升級與員工**
- 錢可以買更大的商店、更多貨架，以及冷凍櫃、冰淇淋機或貓等家具，見[家具](#家具)。
- 僱用的人類會補貨或顧收銀台，但動作很慢。
- 吸血鬼員工的能力更好，或是有特殊能力，例如增加顧客或延長營業時間。
- 吸血鬼員工有需求。滿足需求不是必要的，但會提高好感度。

**貸款**
- 銀行總共最多借 100k，預設每天 3% 利息（以借款金額的 3% 計算，不是複利）。
- 每筆貸款必須在 7 天內還清。租金和到期的貸款在一天結束時支付。

### 夜晚階段（2D，類似 galgame）

玩家永遠扮演推銷員。

**準備**
- 收到居民的檔案。升級可以得到更多檔案和更多資訊。
- 檔案也會描述這位居民當顧客時的行為，所以玩家不需要記住每一位顧客。
- 特殊居民的檔案會隨著劇情推進而出現。
- 向組織購買物品，例如可以呼叫支援的緊急按鈕。
- 黑市解鎖後，可以在那裡購買特殊物品，例如古老契約。

**調查**
- 敲門並選擇要說什麼。選項會改變居民對玩家的好感度。
- 舉止奇怪要付出代價：居民可能不再回答、用力關門或報警。
- 使用物品得到更多資訊，並決定要不要通知組織。
- 拜訪完所有居民，或玩家被強大吸血鬼擊敗時，這個階段就會結束。

**結算**
- 顯示舉報了多少吸血鬼和多少人類。
- 每舉報一個人類都要付高額罰款。
- 玩家會收到固定薪水，當晚每舉報一個吸血鬼還有獎金。
- 漏掉吸血鬼不會受罰。

### 吸血鬼

- **找出他們：** 吸血鬼說的話或展現的樣子和檔案不符。
- **簽下他們：** 需要高好感度和古老契約。簽約後的吸血鬼會成為員工。
- **強大吸血鬼：** 預設有 5 個。只有玩家表現出敵意時他們才會攻擊，就像「Helltaker」的死亡選項。如果沒有能保命的物品，玩家就會死亡。
- **特殊居民：** 有些可以拜訪很多次。強大吸血鬼可能需要從別處得到情報，才能解鎖特殊對話。

### 劇情如何推進

```
黑市 -> 強大吸血鬼 1 -> 2 -> 3 -> 4 -> 5 -> 遊戲在隔天結束
```

如果玩家不拜訪特殊居民，遊戲可以永遠進行下去。第五個強大吸血鬼被舉報或簽約後，遊戲會在隔天結束。

### 結局

| 結局 | 原因 |
| --- | --- |
| 破產 | 玩家付不出租金或貸款 |
| 死亡 | 強大吸血鬼殺死玩家 |
| 開除 | 玩家舉報了太多人類 |
| 被抓 | 稽查員兩次看到吸血鬼員工。這是結局 3 的早期版本 |
| 1（暫定） | 舉報了許多吸血鬼，卻沒有得到獎勵或加薪 |
| 2（暫定） | 舉報了所有吸血鬼。吸血鬼滅絕，組織解散，所有知情者都被殺害 |
| 3（暫定） | 簽下許多吸血鬼，但被另一名探員發現。員工被收容，玩家被抓 |
| 4（暫定） | 簽下所有強大吸血鬼並推翻政府，人類和吸血鬼一起生活 |

---

## 3. 模組基礎

### 主要原則

1. **內容放在檔案裡，不寫在程式裡。** 新角色就是一個新資料夾，裡面有 JSON 檔和圖片。
2. **載入檔案時會檢查。** 有錯誤的角色會被略過，並在 Console 顯示錯誤，其他角色仍會載入。
3. **遊戲可以使用種子。** 相同的種子會產生相同的顧客、檔案、事件和稽查。玩家的行動仍然會改變結果。

### 資料夾

```
Assets/
  Scenes/                        標題、商店和夜晚場景
  manager/                       程式
    shop/                        商店階段的程式
    dialogue/                    讀取並播放 CSV 檔
    night/                       夜晚階段的程式
    events/                      特殊事件
    animation/                   播放動作和特效
    ui/                          UI 包、標題畫面、暫停選單、標題卡
  StreamingAssets/
    Ch/<folderName>/             每個角色一個資料夾
      <folderName>.json
      default.png
    Items/<id>.json              每個物品一個檔案
    Items/Pictures/<id>.png      物品的圖片
    Shop/                        家具的圖片
    Events/<id>.json             每個特殊事件一個檔案
    Events/Pictures/             事件的圖片
    Json/households.json         附近的住家
    Json/gameDefaults.json       起始數值和等級加成
    Json/shopLayout.json         每個商店等級的地板和家具
    Json/menu.json               標題畫面、暫停選單、預設設定、操作說明頁、標題卡
    Json/animations.json         東西如何移動，以及事情發生時飛出什麼
    Effects/                     特效圖片，例如硬幣
    Dialogue/<dialogueId>.csv    每段對話一個檔案
    UiPacks/<pack>/              介面的圖片和顏色
```

### JSON 檔的規則

- 不能使用註解（`//`），最後一個項目後面也不能有逗號。
- 欄位名稱必須完全相同，包括大小寫。拼錯的欄位會被忽略，而且不會顯示錯誤。
- 修改後，停止並重新按下 Play，然後查看 Console 有沒有 `[Error]`。

### 哪些需要寫程式

| 不用寫程式 | 需要寫程式 |
| --- | --- |
| 角色、玩家、他們的圖片和走路動畫、住家 | 新的 `CharacterType` |
| 物品、物品圖片、價格、藥劑、升級 | 新的 `ItemType` 或能力值 |
| 特殊顧客：何時出現、想要什麼、說什麼、造成什麼影響 | 新的反應時機 |
| 價格的影響有多大、顧客對價格說什麼 | 其他決定買或不買的理由 |
| 商店大小、貨架的數量和位置 | 沒有 |
| 可購買的家具，以及它的價格、產物和加成 | 新的家具 `kind`，或新的加成類型 |
| 動畫、特效、文字出現的速度 | 替還沒有時機的事情加上動畫 |
| 起始數值和等級加成 | 新的數值 |
| 特殊事件、事件選項、連續事件、光線和天氣 | 新的效果類型 |
| 對話、選項、死亡、解鎖，以及劇情角色何時出現 | 新的條件或效果 |
| 夜間工具、工具的作用、個別角色對工具的反應 | 能在對話以外使用的工具 |
| 吸血鬼有哪些商店效果、效果多強 | 新的商店效果 |
| 吸血鬼會要什麼、誰是稽查員 | 新的需求種類，例如休息 |

---

## 4. 新增角色（JSON）

### 步驟

1. 建立資料夾：`Assets/StreamingAssets/Ch/<folderName>/`。最簡單的方法是複製一個 `sample_*` 資料夾。
2. 把圖片放進去。
3. 撰寫 `<folderName>.json`。檔案裡的 `folderName` 必須和資料夾名稱相同，而且不能和其他角色重複。
4. 如果是居民，而且他的住家是新的，就把住家加到 `Json/households.json`。
5. 檢查 [JSON 檔的規則](#json-檔的規則)。
6. 按下 Play，查看 Console 有沒有 `[Error]`。場景裡需要一個帶有 `CharacterManager` 的 GameObject。載入的角色會出現在它的 `characters` 清單裡。

### 範例：吸血鬼居民

`Assets/StreamingAssets/Ch/example_mina/example_mina.json`，同一個資料夾裡有一張 128 x 256 的 `default.png`：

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

她的住家，加在 `Assets/StreamingAssets/Json/households.json`：

```json
{
    "households": [
        { "id": "house_01", "address": "1 Sample Street" },
        { "id": "house_03", "address": "12 River Road" }
    ]
}
```

如果是**人類**，就不要寫 `isVampire`、`shopEffects` 和 `clues`。

更多範例：`Assets/StreamingAssets/Ch/sample_customer`、`sample_resident`、`sample_vampire` 和 `sample_npc`。

### 所有角色的欄位

| 欄位 | 必填 | 意義 |
| --- | --- | --- |
| `folderName` | 是 | 角色資料夾的名稱 |
| `name` | 是 | 遊戲中顯示的名字 |
| `CharacterType` | 是 | `player`、`customer`、`resident` 或 `npc` |
| `isVampire` | 否 | `true` 或 `false`。任何類型都可以是吸血鬼 |
| `shopEffects` | 否 | 吸血鬼當員工時的作用。不能幫忙的話就不要寫，見[下方](#商店效果) |
| `needs` | 否 | 有工作的吸血鬼可能會要的物品 id，例如 `["milk", "blood_bag"]`。空的表示永遠不會要 |
| `Images` | 否 | 圖片，見[下方](#圖片) |

#### 商店效果

商店效果的寫法：`{ "type": "more_customers", "value": 1.5, "durationInSeconds": 60 }`。一個角色可以有好幾個。

| `type` | `value` | `durationInSeconds` |
| --- | --- | --- |
| `more_customers` | 1.5 = 顧客增加 50% | 開店後持續多久，0 = 整天 |
| `stop_time` | 不使用 | 時鐘停止多久，讓商店營業更久 |
| `restock` | 1.5 = 走路和工作比 `gameDefaults.json` 裡的 `staff` 快 50% | 不使用 |
| `cashier` | 和 `restock` 相同 | 不使用 |

如果角色有未知的 `type`，或缺少必要的 `value` 或時間，就不會載入，Console 會說明原因。

### 顧客的額外欄位

| 欄位 | 必填 | 意義 |
| --- | --- | --- |
| `SpawnWeight` | 一般顧客 | 大於 0 的整數。數字越大，越常出現 |
| `itemIds` | 一般顧客 | 可能會買的物品，例如 `["bread", "milk"]` |
| `itemsWanted` | 否 | 永遠想要這麼多物品。不寫的話，由 `gameDefaults.json` 的 `buyChance` 和 `maxItems` 決定 |
| `speed` | 否 | 1.5 = 走路快 50%。不寫的話是 1 |
| `patience` | 否 | 2 = 排隊時願意等兩倍的時間。不寫的話是 1 |
| `priceImpact` | 否 | 0.5 = 對高價的在意程度只有一半，0 = 完全不在意。不寫的話是 1 |
| `tip` | 否 | 0.2 = 比售價多付 20% |
| `steals` | 否 | `true` = 拿了物品就跑向門口 |
| `reactions` | 否 | 他們說什麼、造成什麼影響，見[反應](#反應) |
| `isSpecial` | 否 | `true` 表示[特殊顧客](#特殊顧客) |

#### 特殊顧客

特殊顧客一天最多來一次，不佔用一般顧客的名額。他們不使用 `SpawnWeight`。上面的欄位他們都可以用，另外還有：

| 欄位 | 必填 | 意義 |
| --- | --- | --- |
| `chancePerDay` | 是 | 0.3 = 在 30% 的日子出現，1 = 每天。設為 1 的人會優先被選中 |
| `appearCondition` | 否 | 什麼時候可以出現，寫法和[條件](#條件)相同，例如 `day>=3;!flag:finn_gave_up`。空的表示隨時可以 |
| `dialogueId` | 這個或 `itemIds` | 他們的[對話](#5-撰寫對話csv)。玩家按 E 開始，每次來訪一次。對話時時間會停止 |
| `leavesAfterTalk` | 否 | `true` = 對話結束後立刻走向門口 |

`gameDefaults.json` 的 `specialCustomers` 限制一天來幾位。相同的種子一定會有相同的來訪。

可以對話的人，名字會顯示在頭上。在商店裡，`visits` 計算他們來過幾次，玩家沒有和他們說話也算。`report`、`sign` 和 `die` 在商店裡沒有作用，也不能在商店使用工具。

以下範例都可以直接複製：

| 資料夾 | 會發生什麼 |
| --- | --- |
| `sample_plum` | 好的：動作慢又有耐心，會給小費，從第三次來訪開始會帶大蒜 |
| `sample_bell` | 有好有壞：評論家。買到想要的東西會帶來更多顧客，沒買到則會減少。從第 3 天開始 |
| `sample_finn` | 壞的：小偷。在他到門口之前按 E 抓住他。第三次之後他就會放棄。從第 2 天開始 |
| `sample_grumble` | 一開始是壞的：他在店裡時顧客會少一半。和他說話，只要玩家一直很友善，他就會變成朋友 |
| `sample_corvin` | 暫時的劇情：這位常客可能是吸血鬼之王或強大吸血鬼。從第 2 天開始。他的對話最後會得到 `flag:corvin_trusts_you`，目前還沒有任何地方使用 |

#### 反應

反應是顧客在某個時機說的話或造成的影響：

```json
"reactions": [
    { "when": "caught", "condition": "like>=20", "lines": ["Three times! I give up."], "effect": "money+30;flag:finn_gave_up" },
    { "when": "caught", "lines": ["Ow! Fine, take it back!"], "effect": "money+30;like+10" },
    { "when": "paid", "lines": ["Five stars!"], "customerRate": 1.8, "rateSeconds": 60 }
]
```

| 欄位 | 意義 |
| --- | --- |
| `when` | 時機：`enter`、`soldOut`、`tooExpensive`、`paid`、`tiredOfWaiting`、`steal`、`caught`、`escape` 或 `leave` |
| `condition` | 和[對話](#條件)相同。空的表示永遠成立。同一個時機只會發生第一個符合的反應 |
| `lines` | 會說出其中一句。`soldOut` 和 `tooExpensive` 可以使用 `{item}` 和 `{price}` |
| `effect` | 和[對話](#效果)相同 |
| `customerRate` | 1.5 = 顧客增加 50%，0.5 = 只有一半 |
| `rateSeconds` | `customerRate` 持續多久。不寫的話，持續到這位顧客離開 |

### 居民的額外欄位

| 欄位 | 必填 | 意義 |
| --- | --- | --- |
| `householdId` | 是 | 住家在 `Json/households.json` 裡的 `id` |
| `age` | 是 | 大於 0 的整數 |
| `appearance` | 否 | 外貌清單 |
| `hobbies` | 否 | 嗜好清單 |
| `clues` | 吸血鬼 | 和檔案不符的地方 |
| `dialogueId` | 是 | 他們的對話。許多居民可以共用一個，例如 `sample_neighbor` |
| `startLikeability` | 否 | 第一次拜訪前的好感度，0 到 100。魅力藥劑會再增加 |
| `shopNotes` | 否 | 當顧客時的行為，寫成句子清單。玩家買了升級後才會顯示 |
| `isSpecial` | 否 | `true` 表示劇情角色，會在一般檔案之外額外出現 |
| `isStrongVampire` | 否 | `true` 表示強大吸血鬼之一。也需要 `isVampire` 和 `isSpecial` |
| `toolReactions` | 否 | 這位居民對工具的專屬反應，見[夜間工具](#夜間工具) |
| `appearCondition` | 否 | 他們的檔案什麼時候可以出現，寫法和[條件](#條件)相同，例如 `day>=3;flag:black_market_open`。空的表示隨時可以 |

這些欄位是**玩家的檔案**上寫的內容。線索則是居民**實際**說的話或展現的樣子：

```json
{ "field": "age", "shownValue": "52" }
```

- `field` 可以是 `name`、`age`、`appearance`、`hobbies` 或 `householdSize`。
- `shownValue` 一定是文字，所以數字也要加引號。
- `householdSize` 不是你要寫的欄位。遊戲會計算有多少居民使用同一個 `householdId`，所以在一個住家新增人就會改變它。請確認那裡的 `householdSize` 線索仍然和實際人數不同。

### NPC 的額外欄位

| 欄位 | 必填 | 意義 |
| --- | --- | --- |
| `dialogueId` | 是 | 他們的對話 |

### 圖片

`Images` 裡的每一項是一個 `state`，例如 `default` 或 `smile`。同一個角色不能有兩個相同的 state。

| 欄位 | 意義 |
| --- | --- |
| `state` | 圖片狀態的名稱。對話用它選擇要顯示的圖片 |
| `isAnimation` | `true` 表示逐格動畫 |
| `spriteSheetFileName` | 角色資料夾裡的圖片 |
| `frames` | 要顯示圖片的哪些部分。靜止圖片一個，動畫好幾個 |

每個 frame 有 `x` 和 `y`（左下角）、`width` 和 `height`（大於 0），以及 `durationInSeconds`（動畫要大於 0，靜止圖片是 0）。除了時間以外，單位都是像素。`x` 和 `y` 從圖片的左下角開始算：`x` 向右，`y` 向上。

動畫播完最後一格後會重新開始。`Json/animations.json` 的 `speed` 可以讓所有動畫變快或變慢。

每個角色都需要 `default` 狀態。在商店裡，160 像素等於一格地板的寬度，frame 底邊的中點會站在地板上。

#### 走路

玩家、顧客、吸血鬼員工和稽查員在商店裡會使用這些狀態，全部都可以不寫。

| 狀態 | 什麼時候顯示 |
| --- | --- |
| `walk` | 走向任何沒有專屬狀態的方向 |
| `walk_right`、`walk_left` | 走向該側，斜走也算。如果只有其中一個，另一側會使用鏡像 |
| `walk_up`、`walk_down` | 在畫面上直直往上或往下走。實際上只有玩家會這樣走，其他人都沿著格子走 |

如果這些都沒有，`default` 圖片會一跳一跳地前進。整張圖片怎麼移動由 `animations.json` 的時機 `person_walks` 決定。有走路圖片的人改用 `person_walks_drawn`，它沒有動作，因為腳已經在動了。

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

範例：`sample_customer` 有 `walk`，`sample_vera` 只有 `walk_right`，`player` 有三個方向。

#### 店內服裝

有 `InShop` 狀態的角色在商店裡和夜晚的樣子不同，讓員工容易辨認。在門口和對話中仍然使用 `default` 和其他狀態。

| 狀態 | 用來取代 |
| --- | --- |
| `InShop` | `default` |
| `InShop_walk`、`InShop_walk_right`、`InShop_walk_left`、`InShop_walk_up`、`InShop_walk_down` | 去掉 `InShop_` 後的同名狀態。全部都可以不寫 |

有 `InShop` 的人在商店裡不會使用一般的走路狀態，所以走路時衣服不會改變。如果沒有任何 `InShop_walk` 狀態，`InShop` 圖片會一跳一跳地前進。如果沒有 `InShop`，就沒有任何改變。

範例：`sample_vera` 和 `sample_nora` 在 `in_shop.png` 裡有 `InShop` 和 `InShop_walk_right`。商店的視窗也會使用這些圖片。

#### 玩家

玩家是資料夾 `Ch/player`，設定為 `"CharacterType": "player"`。替換 `player.png` 或修改 `player.json` 裡的 frame，就能改變玩家的樣子。這個類型的角色必須剛好有一個。如果沒有或有錯誤，Console 會提示，玩家則會使用場景裡的舊圖片 `Assets/Obj/shop/player.png`。

玩家走路的速度是 `Json/gameDefaults.json` 的 `player.speed`。

---

## 5. 撰寫對話（CSV）

一段對話是一個檔案：`Assets/StreamingAssets/Dialogue/<dialogueId>.csv`。角色的 JSON 裡有相同的 `dialogueId`，就會使用這段對話。

居民在夜晚使用這些檔案，特殊顧客則在商店裡使用。有錯誤的檔案會被略過，Console 會指出哪一行有錯。

### 對話如何進行

一個檔案分成好幾個**區塊**。第一個區塊是開頭，`next` 會移動到另一個區塊。在區塊裡，每一列由上到下執行。條件不成立的列會被略過。

### 範例：Mina 的對話

`Assets/StreamingAssets/Dialogue/example_mina.csv`：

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

會發生什麼：
- 她一開始的好感度是 30。免費的麵包讓好感度升到 50，每個問題在一次拜訪中只會出現一次。
- 問她的年齡會找到線索，但會降低好感度。問興趣則會提高好感度。
- 契約選項只有在好感度 70 以上，而且玩家擁有該物品時才會出現。拜訪一次不夠，所以玩家必須再來。

### 欄

| 欄 | 意義 |
| --- | --- |
| `block` | 區塊名稱。只在第一列填寫。空的儲存格屬於上面的區塊 |
| `type` | `line`：有人說話。`choice`：給玩家的按鈕。`jump`：不顯示任何東西，只移動到 `next` |
| `speaker` | `self` 表示這段對話的主人，其他角色寫 `folderName`，也可以寫 `player`，空的表示旁白 |
| `state` | 要顯示哪張圖片，也就是 `Images` 裡的 `state`。空的表示維持目前的圖片。如果這一列沒有角色，它就是要播放的[時機](#動畫)，例如 `door_opens` 或 `door_closes` |
| `text` | 顯示的文字 |
| `condition` | 什麼時候使用這一列。空的表示永遠使用 |
| `effect` | 點過這句話或選了這個選項後會發生什麼 |
| `next` | 要前往的區塊。`end` 會結束對話。空的表示繼續下一列 |

多個條件或效果用 `;` 分開。所有條件都必須成立。如果要表達「或」，就寫兩列。

### 條件

| 寫法 | 什麼時候成立 |
| --- | --- |
| `like>=50` | 好感度在 50 以上（0 到 100） |
| `visits>=2` | 這至少是第二次拜訪，包含這一次 |
| `day>=10` | 第 10 天或之後 |
| `clue:age` | 玩家聽過這位居民的 `age` 線索，而且檔案有顯示年齡可以比對 |
| `flag:heard_war_story` | 這段或任何其他對話設定過這個旗標 |
| `item:ancient_contract` | 玩家擁有這個物品 |
| `tool:hand_mirror` | 玩家對這位居民用過這個[工具](#夜間工具)，這次或之前的拜訪都算 |
| `serums>=3` | 玩家喝過 3 瓶以上的藥劑 |
| `staff>=1` | 至少有一個吸血鬼為玩家工作 |
| `money>=100` | 玩家有 100 以上的錢 |
| `vampire` | 這位居民是吸血鬼。只用在人類和吸血鬼共用的檔案 |
| `once` | 這次拜訪還沒選過這個選項 |

數字可以使用 `>=`、`<=`、`>`、`<` 或 `=`。在 `clue`、`flag`、`item`、`tool` 或 `vampire` 前面加上 `!` 表示「沒有」或「不是」，例如 `!item:ancient_contract`。

### 效果

| 寫法 | 作用 |
| --- | --- |
| `like+10`、`like-10` | 改變這位居民的好感度 |
| `money+50`、`money-50` | 給錢或拿走錢。請先檢查 `money>=50`。商店的結算會列在「Tips and deals」，夜晚的結算不會顯示 |
| `clue:age` | 把居民說的年齡寫進他們的檔案。對人類也有效 |
| `flag:name`、`!flag:name` | 設定或清除旗標。整個故事共用旗標，所以請取清楚的名稱 |
| `give:item`、`take:item` | 增加或移除一個物品 |
| `report` | 通知組織帶走這位居民 |
| `sign` | 吸血鬼成為員工 |
| `die` | 玩家被殺死 |

### 文字裡的變數

| 寫法 | 顯示 |
| --- | --- |
| `{age}` | 檔案上寫的內容，如果玩家還沒解鎖就是 `?` |
| `{shown:age}` | 居民說的內容：線索的 `shownValue`，沒有這個線索時則是檔案上的內容 |

可以使用 `name`、`age`、`appearance`、`hobbies` 和 `householdSize`。人類沒有線索，所以許多一般居民可以共用一個 CSV 檔。

### 常用寫法

- **再次拜訪時有不同的開頭：** 第一列放一個條件是 `visits>=2` 的 `jump`。
- **問題選單：** 回答用 `next` 回到選單區塊，每個問題都加上 `once`。
- **從其他角色得到的秘密：** 他們的對話設定 `flag:heard_war_story`，這段對話則有一個需要它的選項。
- **死亡選項：** 在有 `die` 的列上方放一個條件是 `item:emergency_button` 的 `jump`，這樣會先檢查保命物品。

### CSV 檔的規則

- 選項要放在區塊的最後。至少要有一個沒有條件，否則玩家可能會卡住。
- 沒有選項的區塊，最後必須是一個有 `next` 而且沒有條件的 `line`。
- `choice` 和 `jump` 一定要有 `next`。
- 不要排序。每一列的順序很重要。
- 含有逗號的文字需要引號：`"All right, go on."`。Excel 會自動處理。
- `block` 以 `#` 開頭的列是筆記，會被忽略。
- 在 Excel 請存成「CSV UTF-8」，否則中文會變成亂碼。如果存錯格式，Console 會提示。
- 檔案在遊戲開始時讀取。修改後請存檔、停止，再按一次 Play。檔案可以繼續在 Excel 裡開著。
- 你可以用任何新名稱新增自己的筆記欄。它會被忽略，欄的順序也沒有影響。

---

## 6. 新增物品（JSON）

每個物品是 `Assets/StreamingAssets/Items/` 裡的一個 JSON 檔。最簡單的方法是複製現有的檔案。

### 物品種類

`ItemType` 決定物品是什麼：

| `ItemType` | 是什麼 |
| --- | --- |
| `goods` | 賣給顧客的商品。需要 `sellPrice`，可以有 `priceImpact` |
| `tool` | 在夜晚使用或送給員工，例如手鏡、緊急按鈕或血袋。見[夜間工具](#夜間工具) |
| `serum` | 喝下後提高一項能力值 |
| `upgrade` | 買了就立刻生效 |
| `ingredient` | 由商店裡的機器消耗 |
| `furniture` | 買了之後放在商店裡。見[家具](#家具) |

每個物品都可以有 `id`、`name`、`description`、`seller`、`price`、`priceIncrease`、`maxCount` 和 `picture`。

### 物品欄位

- `seller` 是 `supplier`（供應商）、`organization`（組織）或 `black_market`（黑市）。`machine` 表示沒有人賣，因為它是由商店裡的機器製作的。
- 有 `storedIn` 的商品需要該家具，例如 `"storedIn": "freezer"`。玩家擁有它之後，顧客才會想要這些商品。
- `onlyIfOnShelf` 設為 `true` 表示只有商品在貨架上時顧客才會想要。在那之前沒有人會問，也不會抱怨缺貨。除了基本食物以外都應該使用，否則顧客想要的東西太多，會什麼都找不到。
- 玩家每擁有或用過一個，價格就會加上 `priceIncrease`。`maxCount` 為 0 表示沒有上限。
- `picture` 是 `Items/Pictures/` 裡的檔案。不寫的話是 `<id>.png`。那裡的圖片是 128 x 128 像素。
- `priceImpact` 是顧客對這項商品價格的在意程度：1 是正常，2 是兩倍，0 是完全不在意。不寫的話是 1。
- 藥劑需要 `stat`。升級需要 `stat`、`unlockFileFields`（居民檔案會顯示什麼），或兩者都有。
- `stat` 可以是 `speed`（速度）、`charm`（第一次拜訪居民時好感度更高）、`filesPerNight`（每晚的檔案數）、`bargain`（供應商的價格更低）或 `bonus`（每舉報一個吸血鬼得到更多錢），`levels` 是增加幾級。
- 顧客的 `itemIds` 必須是商品的 id。
- 有 `results` 的工具可以在夜晚的任何一戶門口使用，見[夜間工具](#夜間工具)。

### 夜間工具

工具是在每一戶門口都能使用的物品，不需要修改任何 CSV。有人站在門口，而且玩家擁有工具時，選項裡會出現「(Open your bag.)」。

**製作工具：** 在 `Assets/StreamingAssets/Items/` 新增一個檔案，例如 `silver_coin.json`：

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

| 欄位 | 意義 |
| --- | --- |
| `useText` | 按鈕文字。不寫的話是「Use」加上名稱 |
| `usedUp` | `true`：使用一次會消耗一個。不寫的話，玩家會保留工具 |
| `results` | 可能發生的結果。會發生第一個條件成立的結果 |

每個結果有：

| 欄位 | 意義 |
| --- | --- |
| `condition` | 和對話相同的[條件](#條件)，但不能用 `once`。空的表示永遠成立 |
| `lines` | 至少一句。`speaker`、`state` 和 `text` 的用法和 CSV 的[欄](#欄)相同 |
| `effect` | 和對話相同的[效果](#效果)。在最後一句之後發生。`report`、`sign` 和 `die` 會結束拜訪 |
| `note` | 寫進居民的檔案，之後的夜晚也會保留。空的表示不寫 |

- `lines` 和 `note` 可以使用[變數](#文字裡的變數)，例如 `{shown:name}`。
- 每個工具每次拜訪只能用一次。使用後會回到同樣的選項，除非選項上方的 `jump` 現在成立。所以如果工具扣了太多好感度，居民就會用力關門。
- 最後一個結果請不要加條件。如果沒有符合的結果，工具就不會出現，這可能會洩漏答案。
- 只有選項前的最後一句是由角色說的，才能打開包包。如果是旁白，例如獨自站在街上，就沒有可以使用工具的對象。
- `seller` 為 `supplier` 的工具白天在商店販售，`organization` 和 `black_market` 的工具在夜晚販售。

**某位居民有不同反應：** 在他們的角色 JSON 加上 `toolReactions`。它是一份結果清單，每項要寫上對應的 `tool`，而且會優先於工具本身的結果。Owen 是人類，但對大蒜過敏，所以他的筆記看起來像吸血鬼：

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

**目前遊戲裡的工具**（價格和數字都是暫定的）：

| 工具 | 賣家 | 作用 |
| --- | --- | --- |
| `hand_mirror` | organization | 顯示對方有沒有倒影，但對方要夠喜歡玩家才行。吸血鬼會很不高興 |
| `garlic_sample` | supplier | 便宜，但有些人類也受不了大蒜 |
| `survey_form` | organization | 一次得到年齡、同住人數和嗜好 |
| `blood_bag` | supplier | 吸血鬼會更喜歡玩家很多。人類會嚇壞 |
| `cookie_box` | supplier | 大家都喜歡。大部分吸血鬼不吃，但 Nora 會吃 |
| `thermometer` | organization | 吸血鬼的體溫很低。需要一些好感度，而且剛從花園回來的人類體溫也很低 |
| `uv_lamp` | organization | 對所有人都有效，但會扣很多好感度 |
| `holy_water` | organization | 便宜又準確，用了就消耗掉，而且幾乎會毀掉關係。對 Vera 這樣的強大吸血鬼使用會致命 |
| `photo_album` | black_market | 吸血鬼認得 1890 年的人。大家都喜歡看 |
| `vintage_wine` | black_market | 增加很多好感度，例如在使用古老契約之前 |

### 家具

每件家具都是 `StreamingAssets/Items/` 裡設為 `"ItemType": "furniture"` 的物品。玩家在開店前，從電腦的 Furniture 分頁購買，每件只能買一次。之後它會放在 [shopLayout.json](#商店大小) 指定的位置。要新增家具，請加上物品、圖片 `Shop/<id>.png`，以及從第一個可用等級開始每一級的位置。不需要寫程式。

`kind` 決定它的作用：

| `kind` | 按 E 的作用 | 欄位 |
| --- | --- | --- |
| `storage` | 放置有 `storedIn` 的商品的貨架 | `capacity`（隨商店等級增加） |
| `machine` | 把一個原料變成商品，顧客會自己拿 | `makes`、`from`、`amount`、`seconds`、`capacity` |
| `boost` | 暫時啟動它的 `effects` | `effects`、`seconds`、`restSeconds`、`usesPerDay`、`costPerUse`、`useText`、`stopText`、`activePicture`、`animation` |
| `tips` | 取出小費 | `chance`（0.25 = 25% 的物品）、`part`（售價的比例）、`room`（最多能放多少錢） |
| `hiding_place` | 一次把好幾個吸血鬼藏起來，不讓稽查員看到 | `room`、`useText` |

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

- `effects` 的類型有 `more_customers`、`patience`（排隊時間）、`buy_chance`（接受價格）和 `staff_speed`。全部都會乘以 `value`，所以 1.3 是增加 30%，0.85 是減少 15%。
- `seconds` 為 0 表示會一直開著，直到玩家再使用一次，例如燈。`usesPerDay` 為 0 表示沒有上限。
- `moreCustomersPerMinute` 每種家具都能用，整天有效，不需要按 E。
- `animation` 是 `Json/animations.json` 裡的時機。
- 加成只在營業時有效。留在罐子裡的小費會在一天結束時取出。機器會完成已經開始的工作。
- 冷凍櫃或機器裡的商品會和貨架上的商品一樣存檔。負責補貨的吸血鬼會補冷凍櫃，但不會啟動機器。

---

## 7. 修改規則（JSON）

### 預設值與等級

`Assets/StreamingAssets/Json/gameDefaults.json` 存放遊戲的起始數值。會隨等級增加的數值有兩個數字：

```json
"speed": { "defaultValue": 5, "coefficient": 0.2 }
```

```
數值 = defaultValue + coefficient * 等級
```

等級從 0 開始，所以新遊戲會剛好使用 `defaultValue`。不會改變的數值，請把 `coefficient` 設為 0。

| 欄位 | 預設值 | 每級增加 | 使用的等級 |
| --- | --- | --- | --- |
| `player.startMoney`（起始金錢） | 1000 * | | |
| `player.speed`（每秒幾個 Unity 單位） | 5 * | +0.2 * | 喝過的速度藥劑 |
| `player.charm`（第一次拜訪時的額外好感度） | 0 * | +5 * | 喝過的魅力藥劑 |
| `player.bargain`（0.1 = 供應商的所有東西便宜 10%） | 0 * | +0.1 * | 喝過的議價藥劑 |
| `shop.startLevel`（起始等級） | 0 * | | |
| `shop.maxLevel`（0 = 沒有上限） | 5 * | | |
| `shop.upgradePrice`（下一級的價格） | 300 * | +300 * | 商店 |
| `shop.openPhaseSeconds`（營業秒數） | 180 | 0 * | 商店 |
| `shop.customerLimit`（店內同時最多幾人） | 5 * | +2 * | 商店 |
| `shop.customersPerMinute`（每分鐘顧客數） | 10 * | +2 * | 商店 |
| `shop.rentPerDay`（每天租金） | 30 * | +10 * | 商店 |
| `shop.shelfCapacity`（一個貨架放幾個物品） | 10 * | +5 * | 商店 |
| `shop.orderSellers`（電腦販售哪些賣家的物品） | supplier * | | |
| `pricing.highestPrice`（3 = 最高可設為正常價格的 3 倍） | 3 * | | |
| `pricing.chances`（見[訂貨與價格](#訂貨與價格)） | 6 個點 * | | |
| `customer.speed`（每秒幾個 Unity 單位） | 2 * | | |
| `customer.buyChance`（0.8 = 80% 的人是來買東西的） | 0.8 * | | |
| `customer.maxItems`（一個人最多想要幾個物品） | 3 * | | |
| `customer.lookSeconds`（在每個貨架前停留的時間） | 1.5 * | | |
| `customer.patienceSeconds`（排隊最多等多久） | 30 * | | |
| `customer.emptyShelfRate`（0.5 = 貨架上沒有他們想要的東西時，只有一半的人會來） | 0.5 * | | |
| `specialCustomers.mostPerDay`（0 = 沒有） | 2 * | | |
| `specialCustomers.talkSeconds`（有對話的人離開前會等這麼久） | 15 * | | |
| `specialCustomers.thiefSpeed`（小偷跑向門口的速度，1 = 和走路一樣快） | 0.8 * | | |
| `staff.speed`（每秒幾個 Unity 單位） | 2 * | | |
| `staff.restockSeconds`（補滿一個貨架的時間） | 2 * | | |
| `staff.scanSeconds`（掃描一個物品的時間） | 1.5 * | | |
| `staff.needChance`（0.6 = 在 60% 的日子提出需求，0 = 永遠不會） | 0.6 * | | |
| `staff.needLikeability`（滿足需求時增加的好感度） | 5 * | | |
| `staff.likeabilitySpeedBonus`（0.5 = 好感度 100 時快 50%，0 = 沒有影響） | 0.5 * | | |
| `inspector.character`（某個 npc 的 `folderName`） | sample_inspector * | | |
| `inspector.firstDay`（這天之前不會來） | 3 * | | |
| `inspector.chancePerDay`（0.3 = 在 30% 的日子出現，0 = 永遠不會） | 0.3 * | | |
| `inspector.warningSeconds`（把所有人藏起來的時間） | 15 * | | |
| `inspector.speed`（每秒幾個 Unity 單位） | 2 * | | |
| `inspector.lookSeconds`（在每個貨架和櫃檯停留的時間） | 2 * | | |
| `inspector.sightCells`（能看到幾格以內的吸血鬼） | 3 * | | |
| `inspector.finePerVisit`（看到吸血鬼時的罰款） | 500 * | | |
| `inspector.timesUntilCaught`（整場遊戲累計，0 = 永遠不會被抓） | 2 * | | |
| `loan.maxTotal`（貸款總額上限） | 100000 | | |
| `loan.dailyInterestRate`（0.03 = 3%） | 0.03 | | |
| `loan.daysToPay`（還款天數） | 7 | | |
| `night.startFileFields`（檔案一開始顯示什麼） | age, appearance, householdSize * | | |
| `night.filesPerNight`（每晚的檔案數） | 3 * | +1 * | 買過的升級 |
| `night.salaryPerNight`（每晚薪水） | 500 * | | |
| `night.bonusPerVampire`（當晚每舉報一個的獎金） | 300 * | | |
| `night.bonusIncrease`（能力值 `bonus` 每一級增加的獎金） | 100 * | | |
| `night.finePerHuman`（每舉報一個人類的罰款） | 1000 * | | |
| `night.humansUntilFired`（整場遊戲累計，0 = 永遠不會被開除） | 3 * | | |
| `night.strongVampiresToEnd`（0 = 故事永遠不會結束） | 5 | | |
| `night.canRetryAfterDeath`（死亡後能否重試） | false | | |
| `events.shopChance`（0.4 = 在 40% 的日子有特殊事件，0 = 只有設了 `days` 或 `mustHappen` 的事件） | 0.4 * | | |
| `events.nightChance`（夜晚的機率，規則相同） | 0.35 * | | |
| `events.firstDay`（這天之前不會隨機發生事件） | 2 * | | |
| `save.slots`、`save.endingDeletesAutosave` | 3, true | | |

\* 暫定數值，尚未決定。兩個 `save` 數值的說明在[存檔與讀檔](#存檔與讀檔)。

### 訂貨與價格

- 電腦販售 `shop.orderSellers` 裡所有賣家的物品。每個 `ItemType` 有一個分頁，所以新的類型會自動有自己的分頁。
- `gameDefaults.json` 的 `pricing.chances` 決定顧客對價格的看法。`price` 為 1 是正常價格（`sellPrice`），1.5 是貴 50%。`chance` 為 0.9 表示想要這個物品的顧客有 90% 會拿。兩個點之間的機率會平均變化：

```json
"chances": [
    { "price": 0.5, "chance": 1 },
    { "price": 1, "chance": 0.9 },
    { "price": 2, "chance": 0.1 }
]
```

- 物品的 `priceImpact` 會讓價格的影響變大或變小。
- 顧客說的話在 `customer.tooExpensiveLines` 和 `customer.soldOutLines`。`{item}` 和 `{price}` 會自動填入。
- 顧客支付的是他們拿起物品時的價格。

### 商店大小

`Assets/StreamingAssets/Json/shopLayout.json` 裡每個商店等級有一項，從等級 0 開始：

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

- (0, 0) 是最前面的角落。`x` 往右後方增加，`y` 往左後方增加。
- `"type": "furniture"` 是放置可購買家具的位置。`id` 是物品的 id。第一個有它位置的等級，就是可以購買它的等級，之後的每一級也都需要有它的位置。
- 場景裡沒有的貨架 `id` 會產生新的貨架。商品以這個 `id` 存檔，所以請在所有等級使用相同的 id。
- `picture` 是 `StreamingAssets/Shop/` 裡的檔案：寬 128 像素，地板格的中心在底邊上方 32 像素。
- 櫃檯前面和每個貨架旁邊都要留一個空格。
- 場景裡有、但檔案裡沒有的家具會留在原位。
- 如果沒有這個檔案，商店會維持場景裡的樣子。

### 特殊事件

有些日子和夜晚很特別：慶典讓商店擠滿人、停電，或是月亮變成紅色。**一個事件就是 `StreamingAssets/Events/` 裡的一個 JSON 檔**，所以新增事件不需要寫程式。最簡單的方法是複製現有的檔案。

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

**想立刻試試某個事件，** 請加上 `"days": [1]` 並開始新遊戲。

**什麼時候發生。** 由種子和日期決定，每個白天最多一個事件，每個夜晚最多一個。

| 欄位 | 意義 |
| --- | --- |
| `scene` | `Shop` 或 `Night` |
| `weight` | 和其他事件相比，被選中的頻率。不寫的話是 10。0 = 永遠不會隨機發生 |
| `firstDay`、`lastDay` | 不會在這天之前或之後發生。0 = 沒有限制 |
| `days` | 只在這些日子發生 |
| `mustHappen` | `true` = 其他條件都符合時就立刻發生，不靠運氣。用於劇情事件 |
| `once` | `true` = 一場遊戲只發生一次 |
| `waitDays` | 再次發生前要隔幾天。不寫的話是 3 |
| `condition` | 和[對話](#條件)相同，例如 `flag:kept_crate` 或 `staff>=1` |

**有什麼作用。**

| 欄位 | 意義 |
| --- | --- |
| `effect` | 立刻發生，和[對話](#效果)相同：`money+200; give:bread; flag:name` |
| `effects` | 改變這個白天或夜晚的規則，見下一個表格 |
| `choices` | 最多 4 個回答。每個都有 `text`，也可以有 `condition`、`effect`、`effects`、`result`（之後顯示的文字）和 `stopsEvent`（`true` = 事件本身不會發生）。其中一個選項不能有條件 |
| `from`、`to` | 只在營業時間的一部分發生：0 是開始，1 是結束。不寫的話是整天。只用於商店 |
| `startText`、`endText` | 該部分開始和結束時顯示的文字 |

需要對象的條件和效果，例如 `like`、`clue` 或 `sign`，在這裡沒有作用。選項可以設定旗標，讓之後的事件檢查：`grey_coat` 和 `crate_opens` 就是這樣做的。

| `effects` 裡的 `type` | `value` | 場景 |
| --- | --- | --- |
| `customers`、`customer_limit`、`customer_speed`、`patience` | 相乘：1.5 = 增加 50% | 商店 |
| `max_items` | 加到一位顧客最多想要的物品數 | 商店 |
| `crave` | 0.5 = 有一半的需求會是這個 `item` | 商店 |
| `pay_more` | 相乘：1.5 = 貴 50% 也覺得是正常價格。有寫 `item` 時只對該物品有效 | 商店 |
| `buy_price` | 相乘：0.6 = 訂貨便宜 40%。有寫 `item` 時只對該物品有效 | 兩者 |
| `open_time` | 增加的秒數。小於 0 = 縮短 | 商店 |
| `rent`、`staff_speed`、`player_speed` | 相乘 | 商店 |
| `inspector_chance` | 0 = 今天沒有稽查員，1 = 一定會來。不會早於 `inspector.firstDay` | 商店 |
| `files`、`vampires` | 相加：更多檔案，或更多屬於吸血鬼的檔案 | 夜晚 |
| `visit_limit` | 今晚最多拜訪幾戶 | 夜晚 |
| `like` | 加到每一戶的好感度 | 夜晚 |
| `salary`、`bonus`、`fine` | 相乘 | 夜晚 |
| `show_field` | 沒有數值，而是用 `field` 指定今晚所有檔案都會顯示的內容，例如 `hobbies` | 夜晚 |

**看起來如何。**

| 欄位 | 意義 |
| --- | --- |
| `picture` | `Events/Pictures/` 裡的檔案，480 x 300 像素 |
| `light` | 蓋在商店或夜晚背景上的顏色 |
| `lamp` | 玩家周圍燈光的半徑，用於黑暗的商店 |
| `weather` | 在商店後方落下的東西：`colors`、`count`、`speed`（小於 0 = 往上升）、`sway`、`size`、`length`（1 = 正方形，18 = 雨）、`soft`（`true` = 柔和的邊緣，用於霧） |
| `moment` | 開始時的動畫，也就是 `Json/animations.json` 的 `moments` 裡的名稱 |

事件發生的頻率在 `gameDefaults.json` 的 `events`。存檔是在事件之前建立的，所以讀檔後會出現同一個事件，玩家可以做不同的選擇。

### 員工

簽約的吸血鬼會用他們的 `shopEffects` 幫忙，見[清單](#商店效果)。

- `more_customers` 和 `stop_time` 不需要做任何事就有效。多個 `stop_time` 的時間會相加，多個 `more_customers` 會相乘。
- `restock` 和 `cashier` 是工作。只有有工作的吸血鬼會在商店裡走動。同時有兩個工作的會優先服務顧客。
- 負責補貨的吸血鬼會從倉庫補滿貨架，開店前也會。商品仍然由玩家購買，每個貨架放什麼也由玩家決定。
- 員工目前不用付薪水。

**員工視窗：** 按 T，或點右側員工清單的 Manage。它會顯示每個人在做什麼、有多喜歡你，以及想要什麼。

- 吸血鬼的每個工作都可以隨時開啟或關閉。他們會先完成手上的事。
- 這些選擇存在 `CharacterState`（`stoppedJobs`），所以會跟著遊戲存檔。

### 員工需求

有些日子，有工作的吸血鬼會想要自己 JSON 裡 `needs` 的某樣東西。需求會顯示在他們頭上。

- 倉庫裡有該物品時，站在他們旁邊按 E。他們的好感度就會提高。供應商有賣血袋。
- 忽略需求不會有任何損失，隔天就會消失。
- 每個吸血鬼一天最多提出一次。只有在商店裡走動的吸血鬼會提出。
- 吸血鬼越喜歡玩家，走路和工作就越快：好感度 100 時最多快 50%（`staff.likeabilitySpeedBonus`）。

### 稽查員

從第 3 天開始，稽查員會在某些日子的營業時間出現。時間由種子和日期決定。

1. 畫面上方的警告會倒數稽查員進來前的秒數。
2. 站在每個吸血鬼旁邊按 E，把他們藏起來。藏起來的吸血鬼不會工作。`more_customers` 和 `stop_time` 的效果會繼續。
3. 稽查員會走過每個貨架和櫃檯，能看到 3 格以內的吸血鬼。
4. 稽查員離開後，吸血鬼會自己回來。

- 第一次有吸血鬼被看到時要付罰款。第二次遊戲就會結束。次數在整場遊戲中累計。
- 出現警告後才關店，稽查員還是會來。如果在警告之前就關店，就不會有人來。
- 沒有工作的吸血鬼不在店裡，所以不會被看到。
- 稽查員是普通的 `npc` 角色。修改 `gameDefaults.json` 的 `inspector.character` 就能換成別人。

### 夜晚如何運作

- 一般居民的檔案由種子和日期選出。只有檔案能顯示線索時，才會選中吸血鬼。特殊居民會額外出現，只要他們的 `appearCondition` 成立。
- 檔案會顯示紀錄上的內容，以及玩家在門口聽到或看到的內容，人類也一樣，所以玩家必須自己比對。
- 每個人每晚可以拜訪一次，玩家隨時可以回家。
- 被舉報或簽約的吸血鬼不會再出現。被舉報的人類會獲釋，好感度變成 0。
- 死亡會結束遊戲。把 `night.canRetryAfterDeath` 設為 true，就能讓玩家重新開始那次拜訪。
- 對話設定 `flag:black_market_open` 後，黑市就會開放。
- 罰款可能讓金錢低於 0，隔天就必須靠銀行幫忙。

**試試看：** `sample_dealer` 從第 2 天開始出現，並會開啟黑市。之後強大吸血鬼 `sample_vera` 就會出現。

### 存檔與讀檔

存檔一定是某個白天或夜晚的開始。玩家在那之後做的事不會存進去，所以讀檔會重新開始那個白天或夜晚，顧客和檔案都相同。

- **自動存檔：** 每個白天和夜晚開始時，第一天早上除外。標題畫面的「Continue」會讀取最新的存檔，不論是自動存檔還是欄位。
- **存檔欄位：** Menu > Save game。玩家可以從選單或標題畫面讀取。
- **較舊的自動存檔：** 當另一場遊戲，或同一場遊戲較早的日子要覆蓋自動存檔時，舊的會保留在這裡。只會保留最後一個。
- **結局之後** 遊戲不能再存檔，自動存檔也會刪除，所以死亡是有代價的。欄位裡的存檔會保留。

在 `gameDefaults.json`：

| 欄位 | 意義 |
| --- | --- |
| `save.slots` | 玩家有幾個存檔欄位，0 到 6 |
| `save.endingDeletesAutosave` | `false` = 結局之後，「Continue」會回到最後那個白天或夜晚的開始 |

存檔是可以打開和修改的 JSON 檔。在 Windows 上位於 `%USERPROFILE%\AppData\LocalLow\DefaultCompany\project_vampire\Saves`。`DefaultCompany` 和 `project_vampire` 是 Edit > Project Settings > Player 裡的 Company Name 和 Product Name。改變其中一個會移動資料夾，舊的存檔就會找不到。

- `scene` 是 `Shop` 或 `Night`。`state` 是整個遊戲：日期、金錢、物品、貨架、貸款、角色和旗標。
- 角色的 `fate` 是數字：0 自由，1 已舉報，2 已簽約。
- 無法讀取的檔案會顯示「can not be read」，Console 會說明原因。`Items/` 裡已經不存在的物品會被略過。

---

## 8. 修改外觀

### UI 包

UI 包是一個裝有圖片的資料夾，就像 Minecraft 的資源包。它會改變商店和夜晚的按鈕、方框、背景、顏色和字型。

**使用 UI 包：** 把資料夾放進 `Assets/StreamingAssets/UiPacks/`（建置完成的遊戲則是 `<game>_Data/StreamingAssets/UiPacks/`）。在遊戲中按 P，或開啟 Menu > Settings 並點 Look。遊戲會記住你的選擇。

**製作 UI 包**

1. 在 `UiPacks/` 建立新資料夾，例如 `UiPacks/my_pack/`。
2. 只放入你想改變的圖片。其他圖片會使用 `default` 包。
3. 在遊戲中按 P，直到顯示你的 UI 包。改了圖片後，再按 P 直到輪回它。不需要重新啟動。

| 圖片（.png） | 用途 | 如果你的 UI 包沒有 |
| --- | --- | --- |
| `button` | 所有按鈕 | `default` |
| `buttonHover` | 滑鼠底下的按鈕 | 你的 `button`，再來是 `default` |
| `panel` | 結算、物品、員工 | `default` |
| `dialogue` | 人物說的話 | 你的 `panel`，再來是 `default` |
| `file` | 居民的文件 | 你的 `panel`，再來是 `default` |
| `bar` | 上方的狀態、下方的提示 | 你的 `panel`，再來是 `default` |
| `shopBackground` | 商店的背景 | `default` |
| `nightBackground` | 夜晚的背景 | `default` |

背景會填滿畫面，比例不同時會裁掉兩側。1920 x 1080 最適合。

**pack.json** 可以不寫，也可以只寫你想改變的部分：

```json
{
    "name": "My pack",
    "pixelArt": true,
    "titleFonts": ["Palatino Linotype", "Times New Roman"],
    "textFonts": ["Segoe UI", "Arial"],
    "button": { "scale": 3, "border": 3, "padding": 12, "textColor": "#3B2415", "titleColor": "#A83E2E" }
}
```

| 欄位 | 意義 |
| --- | --- |
| `name` | 顯示在設定裡的名稱。不寫的話是資料夾名稱 |
| `pixelArt` | `true` 會在放大小圖時保留清楚的像素 |
| `titleFonts`、`textFonts` | 電腦上安裝的字型。會使用第一個找到的 |
| `scale` | 在 1280 x 720 的畫面上，圖片一個像素的大小。0.5 會用一半的大小繪製，在大螢幕上仍然清晰 |
| `border` | 每一側有幾個圖片像素是角落和邊緣。角落不會被拉伸，中間會 |
| `padding` | 邊緣和文字之間的距離 |
| `textColor`、`titleColor` | `#RRGGBB`。`titleColor` 也是按鈕上數字的顏色 |

`scale` 到 `titleColor` 可以分別設定給 `panel`、`dialogue`、`file`、`bar`、`button` 和 `buttonHover`。當 `dialogue`、`file` 或 `bar` 借用你的 `panel` 圖片時，也會使用 `panel` 的設定，`buttonHover` 和 `button` 之間也一樣。

`UiPacks/pixel/` 是使用 16 x 16 圖片的小範例。你可以複製它來開始製作。

### 動畫

`StreamingAssets/Json/animations.json` 包含所有會動的東西。動畫只是視覺效果，不會改變遊戲裡發生的事，在暫停選單中也會停止。

| 欄位 | 意義 |
| --- | --- |
| `speed` | 1 = 正常，2 = 兩倍快，0 = 完全沒有動畫 |
| `lettersPerSecond` | 對話文字出現的速度，0 = 一次全部顯示。點一下會顯示剩下的文字 |
| `motions` | 有名稱的動作，例如 `hop` 或 `shake` |
| `moments` | 遊戲中發生的事，例如 `item_sold`，以及當時要顯示什麼 |

**動作**是一份 `keys` 清單。每個 key 說明圖片在第 `at` 秒的樣子，中間的部分由遊戲補上。所有數值都是和靜止時的差距，所以不變的部分不用寫。`"loops": true` 會讓它不斷重複。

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

| Key 的欄位 | 意義 |
| --- | --- |
| `x`、`y` | 向右和向上。在商店裡 1 是一格地板，在視窗裡是 100 像素 |
| `stretchX`、`stretchY` | 0.2 = 大 20%，-0.5 = 一半大 |
| `turn` | 向左轉的角度 |
| `fade` | 0 = 看得見，1 = 看不見 |

**時機**有人物或東西本身的 `motion`、整個畫面的 `flashColor`，以及從那裡飛出的 `effects`。三個都可以不寫。要關閉某個時機，只留下它的 `name` 就好。

```json
{
    "name": "customer_paid",
    "motion": "hop",
    "effects": [
        { "picture": "heart.png", "motion": "float_up", "size": 24, "height": 1.3 }
    ]
}
```

| 特效的欄位 | 意義 |
| --- | --- |
| `picture` | `StreamingAssets/Effects` 裡的檔案，或用 `{item}` 表示該物品的圖片 |
| `text`、`color` | 用文字代替圖片。`{value}` 由遊戲填入，例如價格 |
| `isStamp` | `true` = 文字有像橡皮圖章的外框 |
| `motion` | 也決定特效顯示多久 |
| `size`、`height` | 高度（像素），以及從腳上方多高開始（1 = 一格地板） |
| `count`、`spread`、`delay` | 有幾個、往兩側散開多遠，以及第一個之前和每個之間的秒數 |
| `fliesToTarget` | `true` = 飛向另一個人或東西，例如從貨架飛向顧客 |

在夜晚的對話 CSV 裡，沒有角色的列可以播放時機：把名稱寫在 `state` 欄。`door_opens` 和 `door_closes` 也會移動門。有人說話時門會自己打開。

### 選單與標題卡

按 Esc 或右上角的 Menu 按鈕可以暫停商店或夜晚。`Assets/StreamingAssets/Json/menu.json` 裡的所有內容都可以修改，不需要寫程式：

| 欄位 | 意義 |
| --- | --- |
| `title`、`subtitle` | 標題畫面的文字 |
| `titleButtons` | 標題畫面的按鈕，依照這個順序。不寫就會隱藏。可以用：`continue`、`newgame`、`load`、`settings`、`controls`、`quit` |
| `buttons` | 暫停選單的按鈕，用法相同。可以用：`continue`、`save`、`load`、`casebook`、`settings`、`controls`、`newgame`、`title`、`quit` |
| `settings.volume` | 0 到 100，在玩家改變之前使用。遊戲目前沒有聲音 |
| `settings.pauseInBackground` | `true` = 玩家切換到其他視窗時暫停，在玩家改變之前使用 |
| `controls` | 操作說明頁的內容。只會改變文字，不會改變按鍵 |
| `titleCardSeconds` | 標題卡淡出前停留多久。點擊或按鍵可以略過。0 = 沒有標題卡 |
| `titleCards` | `scene` 是 `Shop` 或 `Night`。有 `day` 的卡片在那天使用。`day` 為 0 的卡片在其他日子輪流使用。`{day}` 會變成天數 |

- **案件簿**列出玩家拜訪過的所有人、他們在門口說了什麼或展現了什麼、有多喜歡玩家，以及是否被舉報或簽約。它不會說哪裡有問題，玩家必須自己發現。
- 玩家的設定存在電腦上（`PlayerPrefs`），不在 JSON 裡。「Default settings」會恢復 JSON 的數值。

---

## 9. 程式架構

### 角色類別

每個角色都是 `CharacterInfo`。JSON 裡的 `CharacterType` 決定它會成為哪個類別。

```
CharacterInfo        folderName, name, isVampire, shopEffects, Images
  PlayerInfo         "player"     商店裡的玩家
  CustomerInfo       "customer"   商店階段
  ResidentInfo       "resident"   夜晚階段
  NpcInfo            "npc"        只用於劇情
```

要在程式裡取得角色，請使用 `CharacterManager` 的 `GetCharacters<ResidentInfo>()`。

### 物品類別

每個物品是 `StreamingAssets/Items/` 裡的一個 JSON 檔。`ItemType` 決定它會成為哪個類別。

```
ItemInfo             id, name, description, seller, price, priceIncrease, maxCount, picture
  GoodsInfo          "goods"      賣給顧客，需要 sellPrice，可以有 priceImpact
  ToolInfo           "tool"       在夜晚使用或送給員工，例如手鏡、緊急按鈕或血袋
  SerumInfo          "serum"      喝下後提高一項能力值
  UpgradeInfo        "upgrade"    買了就立刻生效
  IngredientInfo     "ingredient" 由商店裡的機器消耗
  FurnitureInfo      "furniture"  買了之後放在商店裡
```

### 白天與夜晚

`GameFlow` 負責切換場景：`Title`，然後 `Shop`，然後 `Night`，隔天再回到 `Shop`。

- 切換場景時 `GameState.Current` 會保留。它存放金錢、物品、貨架庫存、貸款、好感度、員工、旗標和日期。
- 玩家晚上回到家時，日期會加一。第 1 天的貸款在第 8 天商店結束時到期。
- 付清帳單後，玩家才能出門。
- 結局之後，New game 會從第 1 天的商店重新開始。
- 簽約的吸血鬼從隔天開始在商店工作，見[員工](#員工)。
- 三個場景都必須在建置清單裡。如果缺少，Console 會提示：請使用選單 Tools > Vampire > Add scenes to the build list。它會把 Title 放在第一個，所以建置完成的遊戲會從那裡開始。
- 直接在 `Shop.unity` 或 `Night.unity` 按 Play 也可以。會略過標題畫面，從第 1 天開始新遊戲。

### 商店程式

位於 `manager/` 和 `manager/shop/`，只有 `WalkPicture` 在 `manager/animation/`。

| 程式 | 工作 |
| --- | --- |
| `GameFlow` | 從商店到夜晚、到隔天，或開始新遊戲 |
| `GameState`、`PlayerState` | 會保留到夜晚和隔天的內容：種子、日期、商店等級、金錢、物品、貨架、貸款 |
| `ShopDay` | 規則：階段、計時、誰會來、銷售、租金和帳單。不會接觸場景 |
| `ShopManager` | 連接規則和場景，並產生顧客 |
| `ShopObject` | `Shelf`、`Counter`、`ShopComputer` 和 `Entrance` 的主類別 |
| `ShopScreen` | 視窗的主類別：`ComputerScreen`、`ShelfScreen` 和 `StaffScreen` |
| `ShopLayout`、`ShopCamera` | 各商店等級的地板和家具，以及能拍到全部的攝影機 |
| `ShelfDisplay` | 放在貨架上的商品 |
| `GamePictures` | 載入物品和家具的圖片 |
| `ShopCustomer`、`ShopPlayer` | 移動和行動 |
| `SpecialVisit`、`CustomerReaction` | 今天有哪些特殊顧客，以及顧客說什麼或造成什麼影響 |
| `TalkView` | 畫面上和顧客的對話 |
| `ShopMap`、`GridPath` | 哪裡可以走，以及最短的路 |
| `CharacterSprites` | 把角色圖片的 frame 變成 sprite |
| `WalkPicture` | 選擇走路或站立時的圖片 |
| `ShopTestUI` | 畫面。點擊按鈕或按它的數字 |

**家具**

| 程式 | 工作 |
| --- | --- |
| `FurnitureClass.cs` | 家具種類和檢查 |
| `FurnitureDay` | 規則：加成、機器和小費。是 `ShopDay` 的一部分 |
| `BoostFurniture`、`ShopMachine`、`TipJar`、`HidingPlace` | 按 E 的作用。冷凍櫃是普通的 `Shelf` |
| `MachineScreen` | 機器的視窗 |

**員工**

| 程式 | 工作 |
| --- | --- |
| `CharacterClass.cs` 裡的 `ShopEffect` | 效果種類和檢查 |
| `ShopDay` | 使用 `more_customers` 和 `stop_time` |
| `StaffScreen` | 員工視窗 |
| `ShopStaff` | 兩種工作。`ShopManager` 會替每個有工作的吸血鬼建立一個 |
| `ShopWalker` | `ShopStaff`、`ShopCustomer` 和 `ShopInspector` 的主類別 |
| `StaffNeed` | 今天誰想要什麼 |
| `IShopInteractable` | 玩家按 E 可以使用的對象：家具和員工 |

**稽查員**

| 程式 | 工作 |
| --- | --- |
| `Inspection` | 規則：稽查員何時來，以及誰被看到。不會接觸場景 |
| `ShopInspector` | 在商店裡走動並查看 |

### 夜晚程式

位於 `manager/dialogue/` 和 `manager/night/`。

| 程式 | 工作 |
| --- | --- |
| `CsvReader` | 把 CSV 文字分成儲存格，規則和 Excel 相同 |
| `DialogueFile`、`DialogueDatabase` | 載入並檢查 `Dialogue/` 裡的所有檔案。會自動載入 |
| `DialogueTerm` | 一個條件或效果。**新的種類只要在這裡加一行**，見[修改格式](#修改格式) |
| `ToolResult` | 在門口使用工具時會發生什麼，從物品和角色 JSON 讀取 |
| `Conversation` | 播放一個檔案：台詞、選項、圖片，以及如何結束 |
| `NightShift` | 規則：今晚的檔案、購買、拜訪、舉報、簽約、死亡、薪水、結局。不會接觸場景 |
| `NightManager` | 連接規則和場景 |
| `NightTestUI` | 畫面。點擊按鈕或按它的數字，按空白鍵或點擊會繼續 |

### 事件程式

位於 `manager/events/`。

| 程式 | 工作 |
| --- | --- |
| `DayEvent` | 事件的欄位和檢查。`EventEffect.Kinds` 列出所有類型 |
| `GameEvents` | 載入檔案、選擇事件，並把數字交給規則 |
| `EventView`、`EventLook` | 視窗和選項、光線和天氣 |

### 選單、外觀與存檔程式

位於 `manager/ui/`，只有 `SaveGames` 在 `manager/`。

| 程式 | 工作 |
| --- | --- |
| `GameMenu` | 標題畫面、暫停選單和標題卡。會自己建立，所以不在任何場景裡。`Title.unity` 只有一台攝影機 |
| `CaseBook` | 案件簿頁面 |
| `GameSettings` | 儲存並套用設定 |
| `MenuData` | 載入並檢查 `menu.json` |
| `UiPack`、`PackUI`、`PackBackground` | 載入 UI 包、用它繪製，以及顯示背景 |
| `SaveGames` | 存檔、讀檔，並保留較舊的自動存檔 |

### 在程式裡新增內容

- **角色類型：** 在 `CharacterClass.cs` 建立繼承 `CharacterInfo` 的類別，覆寫 `Validate`，並在 `CharacterManager.Parse` 加一個 `case`。
- **預設值：** 加到 JSON，並在 `GameDefaults.cs` 加上同名的欄位。
- **新家具的視窗：** 建立繼承 `ShopScreen` 的類別，在 `Build` 描述內容，並在 `Interact` 呼叫 `shop.ShowScreen(this, new MyScreen(shop))`。
- **事件效果的類型：** 在 `EventEffect.Kinds` 加一行，並在遊戲使用該數值的地方加一個 `GameEvents.Factor("type")`、`Sum` 或 `Get`。
- **員工的工作：** 加到 `ShopEffect.Types` 和 `ShopEffect.Jobs`，並在 `ShopStaff` 寫工作內容。視窗會自動出現它的按鈕。
- **畫面：** 在 `Update` 開頭寫 `if (GameMenu.UsesInput()) return;`，並在 `OnGUI` 呼叫 `GameMenu.DrawButton()`。如果畫面自己會用到 Esc，請在那一幀呼叫 `GameMenu.EscapeIsUsed()`。暫停會把 `Time.timeScale` 設為 0，所以使用 `Time.deltaTime` 或 `WaitForSeconds` 的東西都會自動停止。
- **要存檔的資料：** 在 `GameState` 或 `PlayerState` 加上簡單類型的公開欄位，就會自動存檔。舊的存檔會使用它的預設值。如果舊的存檔不能再使用，請提高 `SaveGames` 裡的 `Version`。
- **用 UI 包的外觀繪製畫面：** 在 `OnGUI` 呼叫 `PackUI.DrawButton`、`DrawPanel` 和 `DrawBar`，在 `Update` 呼叫 `PackUI.IsClicked`。新的方框種類需要在 `UiPack.cs` 加上 `UiStyle` 欄位和一行 `LoadPicture`，並在 `default` 放一張圖片。
- **動畫時機：** 一行 `GameAnimations.Play("cat_petted", cat);`，並在檔案裡加上同名的項目。更多範例在 `GameAnimations.cs` 的開頭。

#### 讀取預設值

```csharp
float playerSpeed = GameState.Current.player.Speed;                                 // speed serums included
int rent = GameDefaults.Current.shop.rentPerDay.CountAtLevel(GameState.Current.shopLevel);   // whole number, rounded down
```

#### 修改格式

| 要改變 | 修改 |
| --- | --- |
| 文字、選項、好感度、順序 | 只要改 CSV |
| 你自己的筆記 | 加上任何新名稱的欄，或以 `#` 開頭的列。兩者都會被忽略 |
| 欄的順序 | 只要改 CSV。程式用名稱尋找欄 |
| 新的條件或效果 | 在 `DialogueTerm.cs` 開頭的表格加一行 |
| 會結束拜訪的效果，例如 `sign` | `DialogueTerm.cs` 的 `EndEffects`、`Conversation.ApplyEffects` 的一個 case，以及 `NightShift` 如何處理結果 |
| 新的欄或新的 `type` | 由 `DialogueFile.ReadRow` 讀取，由 `Conversation` 使用 |

例如，`money>=100` 和 `money+50` 只需要這兩行：

```csharp
{ "money",  (state, character) => state.player.money },                     // in NumberConditions
{ "money", (state, character, number) => state.player.money += number },    // in NumberEffects
```

要重新命名條件或效果，請修改那裡的名稱，以及所有使用它的 CSV。Console 會列出每一行仍在使用舊名稱的內容。

### 設定場景

選單 Tools > Vampire 可以重新建立測試場景：先刪除舊場景，再使用 Build shop test scene 或 Build night test scene。在 Play 模式中儲存程式會讓執行中的遊戲壞掉，請停止後再按一次 Play。

**手動設定商店**

1. 建立場景 `Shop`，裡面有一台攝影機和一個 Global Light 2D。
2. 在 `Assets/Settings/Renderer2D`，Transparency Sort Mode 必須是 Custom Axis (0, 1, 0)。這已經設定好了。
3. 建立 Isometric Tilemap 並畫出地板。沒有 tile 的格子就是牆。
4. 建立帶有 `ShopMap` 程式的物件 `ShopMap`，並指定地板的 tilemap。
5. 在它底下加入帶有 `Shelf`、`Counter` 和 `Entrance` 程式的 sprite。每個貨架都需要自己的 `shelfId`。入口要放在地板格上，櫃檯的 `lineDirection` 要指向空的地板。
6. 建立顧客 prefab，帶有 Sprite Renderer 和 `ShopCustomer`。
7. 在地板格上建立玩家，帶有 Sprite Renderer 和 `ShopPlayer`。
8. 建立帶有 `CharacterManager`、`ShopManager` 和 `ShopTestUI` 的物件，並填好參照。
9. 把每個角色和家具的 Sprite Renderer 的 Sprite Sort Point 設為 Pivot。

**手動設定夜晚**

一台攝影機，以及一個帶有 `CharacterManager`、`NightManager` 和 `NightTestUI` 的物件，並填好參照。

---

## 10. 尚未決定

**待解決的問題**
- 主線劇情應該怎麼發展？
- 混合的情況會是哪個結局，例如簽下 3 個強大吸血鬼、舉報 2 個？
- 普通吸血鬼也可以簽約，還是只有強大吸血鬼可以？目前兩者都可以。
- 居民是手寫、隨機，還是混合？
- `gameDefaults.json` 裡的暫定數值，正式的數字應該是多少？

**想法，尚未決定**
- 某位常客其實是吸血鬼之王或第一個強大吸血鬼。`sample_corvin` 是為此準備的暫時角色。
- 知道秘密的前探員會說出一部分劇情。
- 有些物品會在一段時間內賣得更好或更差。

**Claude 的建議，尚未採用**
- 每個故事有自己的資料夾，讓玩家可以切換故事。
- 販售的物品決定會記錄哪些顧客行為。
- 故事中途，玩家發現組織需要敵人才能繼續存在。

---

## 11. 開發筆記

專案初期的筆記。有些部分後來用了其他方式製作。

### 商店內

1. chmgr：產生物件
2. obj：決定要產生哪個角色
	- 根據權重決定使用哪個角色（由種子控制）
	- 把圖片轉成 sprite 的函式 void ImgToSprite(CharacterInfo Ch, string state)
	- 決定如何移動（用 JSON 自訂移動？）
	- 角色出現在畫面後更換圖片的方法（如何觸發）
	- 角色如何消失（移出畫面？淡出？）
3. 角色類別設計：
	- 新增 List movement 類別
	- movement 類別包含：
		- 速度
		- 函式（x = ... , y = ...）
		- 移動時的圖片（state）
	- 這比我想的還難，改用 PrimeTween。
4. 事件：
	- 顯示對話
	- 選擇對話
	- 掃描物品
	- 購買物品
	- 補貨
5. 流程控制：
	- 每隔 `x` 時間把角色加入隊伍（隊伍最多幾個角色？）
	- 如果來的是一般顧客 -> 觸發掃描事件
	- 如果來的是特殊顧客 -> 觸發對話（可以是最後一位顧客）
	- 顧客購買的物品應該減少庫存（隨機？指定？）

### 備註
- 角色存放位置：`Assets/StreamingAssets/Ch`
- 角色資料（圖片、名字）：`Ch/<folderName>/*.json`
- 文本：`csv`（暫時）
