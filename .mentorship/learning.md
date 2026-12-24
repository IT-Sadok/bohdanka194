# Навчальний прогрес
stages_version: 1
Етап: files-json — Файли, JSON, колекції та LINQ (в процесі), 2026-12-24
Попередній: oop-console — C# і ООП у консольному застосунку (verified; усі критерії закриті 2026-12-24)

Докази етапу 1:
  Питання: abstract vs інтерфейс — зараховано; override vs new — зараховано; додати Bmw без змін у Program.cs (virtual + override) — зараховано.
  Міні-задача (Bmw, поліморфний опис, List<Car> + один цикл) — зроблено 2026-12-21.
  «Автопарк»: CarMarket (без Console, видає Id через ++LatestId, Find/Remove -> bool, GetAll -> IReadOnlyList),
  DisplayMenu (while-цикл, switch з default, TryParse, ReadEnum і InputYear питають ще раз), enum CarBodyType/FuelType,
  CarMarket створюється в Program.cs і передається в меню; 0 попереджень; без закоментованого коду.
  Питання 2026-12-24: ReadEnum — частково («TEnum is enum and struct»: назвала обмеження, не пояснила навіщо; while(true) — без відповіді);
  GetAll()[0].Year = 1900 — частково («компілюється»; не сказала, що змінює реальний об'єкт). Повторити: generic constraints, reference types.
  Дрібниці: ChangeYear мовчить на нечисловий id; DeleteCar на «abc» каже «Car 0 not found»; повідомлення про рік не називає діапазон;
  _cars можна зробити List<Car>.

Зараз роблю: збереження «Автопарку» в JSON (етап 2)
  Критерії готовності: доступ до файлу в одному класі-сховищі (не в DisplayMenu); завантаження при старті + збереження
  з маркою та IsQuattro/IsXDrive; помилка файлу — зрозуміле повідомлення, без catch {}; шлях до файлу в одному місці;
  LINQ-звіт (наприклад GroupBy за FuelType).
  Рішення 2026-12-24: save/load викликає Program.cs (причину не назвала); файловий код — в окремому класі-сховищі.
  Зараз: JSON пишеться прямо в DisplayMenu при виході; марка і IsQuattro/IsXDrive не зберігаються; завантаження нема.

Примітка: SDK 11 у ~/.dotnet (у /usr/local/share/dotnet лише SDK 10 → NETSDK1045).
Історія: 2026-12-11 oop-console self-reported
  2026-12-21 oop-console verified (міні-задача + пояснення)
  2026-12-24 oop-console — усі критерії закриті; старт files-json
