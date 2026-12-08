# 蔬菜出貨分類單 / Vegetable Order Classifier

[中文](#中文) | [English](#english)

> ⚠️ **提案 / 原型階段**:本專案僅為介面與流程的概念展示,大部分功能尚未實作,不可用於實際出貨。
> ⚠️ **Proposal / prototype only**: this project demonstrates the UI and workflow concept. Most features are not implemented and it is not ready for real use.

![介面示意 / UI mockup](picture/demo.png)

📄 設計稿 / Design doc: [Design.pptx](Design.pptx)(流程與介面配置 / workflow & UI layout)

---

## 中文

### 專案目的

菜商每天透過 **LINE** 接收各客戶的訂菜訊息,再人工整理成出貨單,費時且容易出錯。
本專案提案一個 Windows 桌面工具,把 LINE 訂單整理成**依類別分頁的出貨菜量 PDF**,方便:

- 撿貨人員依「類別」(辛香料、豆干類、雜項…)一次備齊所有客戶的貨
- 老闆看「總數統計單」決定當天進貨量
- 每位客戶的明細可對帳

### 預期流程

```
LINE 訊息 ──► 貼到左側文字框 ──► 填入/核對客戶品項數量 ──► 儲存客戶訂單
                                                              │
                                           (重複每位客戶)    ▼
                                                    匯出分類訂單 PDF
```

PDF 預計內容:

1. **總數統計單**:所有客戶各品項加總
2. **各類別統計單**(辛香料 / 豆干類 / 雜項):該類別總量 + 每位客戶的該類別明細

### 目前狀態

| 介面元件 | 狀態 |
| --- | --- |
| 左側 LINE 訊息參考框 | 僅可貼上文字,**未做自動解析** |
| 客戶名稱輸入 + 品項表格 (DataGrid) | ✅ 可手動輸入數量 |
| 儲存本客戶訂單 | ✅ 存在記憶體中(關閉程式即消失) |
| 匯出分類訂單 | 🟡 可產生 `example.pdf`,但有已知錯誤 |
| 顯示 / 刪除客戶訂單、客戶下拉選單 | ❌ 未實作 |
| 清除暫存內容、匯出當前客戶訂單 | ❌ 未實作 |

### 已知問題

- 品項清單寫死在程式碼中(蒜頭、紅蘿蔔絲、高麗、白蘿蔔、豆干、海帶絲)
- 「豆干類」「雜項」頁的總表誤用了辛香料表格
- 重複按「匯出」時總數會不斷累加(未先歸零)
- 中文字型固定讀取 `C:\Windows\Fonts\kaiu.ttf`(標楷體),其他環境可能找不到
- 資料不會存檔

### 未來規劃

- [ ] 自動解析 LINE 訊息(品名 + 數量)
- [ ] 品項 / 類別改為設定檔或資料庫管理
- [ ] 訂單存檔(JSON / SQLite)
- [ ] 完成客戶訂單的顯示、修改、刪除
- [ ] 單一客戶出貨單匯出
- [ ] PDF 版面美化

### 技術

- C# / **WPF**,.NET 6 (`net6.0-windows`)
- [iTextSharp 5.5.13.3](https://www.nuget.org/packages/iTextSharp/):產生 PDF
- System.Text.Encoding.CodePages:中文編碼支援

### 建置與執行

需求:Windows + [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)(或 Visual Studio 2022)

```powershell
dotnet restore
dotnet run
```

或用 Visual Studio 開啟 `VegetableClassification.sln` 後按 F5。
匯出的 PDF 會產生在執行檔目錄(`bin/Debug/net6.0-windows/example.pdf`)。

### 授權注意

iTextSharp 5 採 **AGPL** 授權;若未來要商用或閉源發佈,需改用其他 PDF 套件(例如 QuestPDF、PdfSharp)或購買商業授權。

---

## English

### Purpose

Vegetable wholesalers receive daily orders from customers via **LINE** messages and then compile shipping lists by hand — slow and error-prone.
This project proposes a Windows desktop tool that turns LINE orders into a **shipping-quantity PDF grouped by category**, so that:

- Pickers can prepare all customers' goods one category at a time (spices, tofu products, miscellaneous…)
- The owner can read the **grand-total sheet** to decide the day's purchasing
- Each customer's breakdown is available for reconciliation

### Intended workflow

```
LINE message ──► paste into left text box ──► enter/check item quantities ──► Save customer order
                                                                                     │
                                                       (repeat for each customer)    ▼
                                                                       Export categorized PDF
```

Planned PDF content:

1. **Grand total sheet**: sum of every item across all customers
2. **Per-category sheets** (spices / tofu products / miscellaneous): category total + each customer's items in that category

### Current status

| UI element | Status |
| --- | --- |
| LINE message reference box (left) | Paste only — **no automatic parsing** |
| Customer name + item grid (DataGrid) | ✅ Quantities can be entered manually |
| Save customer order | ✅ Kept in memory only (lost on exit) |
| Export categorized order | 🟡 Produces `example.pdf`, with known bugs |
| Show / delete customer order, customer dropdown | ❌ Not implemented |
| Clear cache, export current customer | ❌ Not implemented |

### Known issues

- Item list is hard-coded (garlic, shredded carrot, cabbage, daikon, dried tofu, kelp strips)
- The "tofu products" and "miscellaneous" pages reuse the spice total table by mistake
- Totals keep accumulating on repeated exports (not reset)
- Chinese font is hard-coded to `C:\Windows\Fonts\kaiu.ttf` (DFKai-SB) and may be missing on other machines
- Orders are not persisted

### Roadmap

- [ ] Parse LINE messages automatically (item + quantity)
- [ ] Manage items / categories via config file or database
- [ ] Persist orders (JSON / SQLite)
- [ ] Finish show / edit / delete customer orders
- [ ] Export a single customer's shipping list
- [ ] Improve PDF layout

### Tech stack

- C# / **WPF**, .NET 6 (`net6.0-windows`)
- [iTextSharp 5.5.13.3](https://www.nuget.org/packages/iTextSharp/) for PDF generation
- System.Text.Encoding.CodePages for Chinese encoding support

### Build & run

Requires Windows + [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) (or Visual Studio 2022).

```powershell
dotnet restore
dotnet run
```

Or open `VegetableClassification.sln` in Visual Studio and press F5.
The exported PDF is written next to the executable (`bin/Debug/net6.0-windows/example.pdf`).

### License note

iTextSharp 5 is licensed under **AGPL**. For commercial or closed-source distribution, switch to another PDF library (e.g. QuestPDF, PdfSharp) or buy a commercial license.
