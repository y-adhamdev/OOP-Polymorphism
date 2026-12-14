### 1. NOTIFICATION — EMAIL VA SMS YUBORISH

`Notification` base classini yarating. Unda oluvchini saqlaydigan `Recipient`
property va xabarni saqlaydigan `Message` property bo‘lsin. Constructor
ikkalasini qabul qilsin. `Send()` methodini `virtual` deb e’lon qilib,
umumiy `"Bildirishnoma yuborildi."` matnini chiqarsin.

`EmailNotification` va `SmsNotification` classlari `Notification`dan meros
olsin. Ikkalasida ham `Send()` methodini `override` qilib, yuborish kanalini,
oluvchini va xabarni chiqaring. Har bir derived constructor umumiy qiymatlarni
`base(...)` orqali uzatsin.

Email va SMS objectlarini `Notification[]` massiviga joylang va `foreach`
yordamida har birining `Send()` methodini chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| Email objectining yuborish kanali | `Email` |
| SMS objectining yuborish kanali | `SMS` |
| Ikkala object `Notification[]`da saqlanishi | Ikkala xabar ham o‘z kanaliga mos chiqadi |
| Chaqirilgan method | `Notification.Send()` emas, objectning override qilingan `Send()` methodi ishlaydi |

### 2. PAYMENT — TO‘LOV USULLARI

`Payment` base classini yarating va `Pay(decimal amount)` methodini
`virtual` deb e’lon qiling. `CardPayment`, `BankTransferPayment` va
`WalletPayment` classlari undan meros olsin. Har biri `Pay(amount)`ni
`override` qilib, to‘lov usuli va summani chiqarsin.

Uchala objectni `Payment[]` massivida saqlang. Har biriga bir xil summani
uzatib `Pay()`ni chaqiring.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| `CardPayment` | `Karta orqali to‘landi: 50000 so‘m` |
| `BankTransferPayment` | `Bank o‘tkazmasi orqali to‘landi: 50000 so‘m` |
| `WalletPayment` | `Elektron hamyon orqali to‘landi: 50000 so‘m` |
| Chaqiruv kodi | Barcha turlar uchun bitta `foreach` va `payment.Pay(50000)` ishlatiladi |

Summani formatlash uchun `Console.WriteLine` ichida interpolatsiyadan
foydalaning. Har bir to‘lov turi uchun alohida `if` yoki `switch` yozmang.

### 3. METHOD OVERLOADING — HISOBOTNI CHIQARISH

`ReportPrinter` classini yarating va unda bir xil nomli, ammo turli
parametrli ikki `Print()` methodini yozing:

- `Print(string title)` faqat hisobot sarlavhasini chiqarsin.
- `Print(string title, decimal total)` sarlavha va jami summani chiqarsin.

Ikkala methodni ham chaqiring. Bu mashqda method tanlovi argumentlar soni va
turlariga qarab compile time’da amalga oshadi; inheritance yoki `override`
ishlatmang.

| Chaqiruv | Kutilgan natija |
| --- | --- |
| `Print("Oylik hisobot")` | `Oylik hisobot` |
| `Print("Oylik hisobot", 125000)` | `Oylik hisobot: 125000 so‘m` |

## O‘RTACHA

### 4. REPORT EXPORTER — PDF VA CSV

`ReportExporter` base classini yarating. Unda `Export(string data)` methodi
`virtual` bo‘lsin va umumiy formatda eksport qilinganini bildirsin.
`PdfReportExporter` va `CsvReportExporter` classlari `ReportExporter`dan
meros olib, `Export(data)` methodini override qilsin: birinchisi PDF,
ikkinchisi CSV formatida eksport qilinganini ko‘rsatsin.

Hisobot matnini `string` o‘zgaruvchida saqlang. Ikki eksporterni
`ReportExporter[]` massiviga joylang va har biriga shu matnni eksport qildiring.
Natijada format hamda hisobot mazmuni ko‘rinsin.

| Tekshiruv | Kutilgan natija |
| --- | --- |
| PDF exporter | Hisobot PDF formatida eksport qilinganini bildiradi |
| CSV exporter | Hisobot CSV formatida eksport qilinganini bildiradi |
| Massiv orqali chaqiruv | Har bir exporter uchun `Export(data)` chaqiriladi |

`Export()` methodini `override` bilan qayta aniqlang. Method nomi bir xil
ekaniga qarab buni overloading deb hisoblamang: bu mashqda `Export(data)`
chaqiruvi derived classning runtime turiga mos ravishda ishlaydi.

### 5. DELIVERY — YETKAZIB BERISH NARXINI HISOBLASH

`Delivery` base classini yarating. U `DistanceKm` propertyga ega bo‘lsin va
masofani qabul qiladigan constructor bilan boshlang‘ich qiymatni o‘rnatsin.
`CalculateCost()` methodini `virtual` deb e’lon qiling; standart yetkazib
berish narxi kilometriga 2 000 so‘m bo‘lsin.

`StandardDelivery` va `ExpressDelivery` classlari `Delivery`dan meros olsin.
`StandardDelivery` standart hisobni saqlasin. `ExpressDelivery` esa
`CalculateCost()`ni override qilib, kilometriga 3 500 so‘mdan hisoblansin va
natijaga 10 000 so‘m tezkor xizmat haqini qo‘shsin.

Quyidagi yetkazmalarni `Delivery[]` massivida saqlang. Bitta `foreach`
yordamida har bir yetkazma narxini va umumiy summani hisoblab, chiqaring:

- 5 km standart yetkazib berish
- 5 km tezkor yetkazib berish
- 12 km standart yetkazib berish

| Tekshiruv | Kutilgan natija |
| --- | --- |
| 5 km standart yetkazib berish | `10000 so‘m` |
| 5 km tezkor yetkazib berish | `27500 so‘m` |
| 12 km standart yetkazib berish | `24000 so‘m` |
| Umumiy summa | `61500 so‘m` |

