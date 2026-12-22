# Навчальний прогрес
stages_version: 1
Етап: oop-console — C# і ООП у консольному застосунку (verified, в процесі — критерії етапу ще не закриті), 2026-12-21
Докази: LearnRiderIDE — абстрактний Car + Audi : Car з base(...), record Person, init-властивості, Models/ з namespace.
  Питання 1 (abstract vs інтерфейс) — зараховано; уточнено: інтерфейс має властивості, але не поля/конструктор; один базовий клас, багато інтерфейсів.
  Питання 2 (додати Bmw без змін у Program.cs) — зараховано: virtual-метод у Car + override у нащадках.
Прогалини: немає інтерфейсів, enum, Dictionary (List<Car> вже є); немає меню CRUD; Console не відокремлений від логіки; немає обробки некоректного вводу;
  у Person.cs другий клас Program з Main поруч із top-level statements у Program.cs.
Зараз роблю: дрібні правки з рев'ю → консольний «Автопарк» (CRUD над List<Car>, enum, окремий клас вводу/виводу)
  Критерії готовності: логіка не знає про Console; типи/статуси — enum; некоректний ввід не валить програму; немає «класу на все»; зрозумілі імена.
Міні-задача: Bmw : Car + поліморфний опис авто, Program.cs виводить список авто одним циклом (30 хв, без AI) — 2026-12-21 зроблено 3 з 4 пунктів
  (Bmw, virtual WriteInfo + override з base, List<Car> + один цикл, protected-конструктор у Car). Лишилось: другий Main у Person.cs.
  Пояснення: override vs new — «надрукує версію Car, бо змінна типу Car» — зараховано.
  Зауваження з рев'ю: назва WriteInfo нічого не пише (→ GetInfo/Describe або ToString); зайвий окремий вивід audi і "Hello, World!"; Bmw з primary constructor, Audi — класичний.
  Примітка: збирається в Rider; у терміналі SDK 10, а проєкт net11.0 → NETSDK1045.
Історія: 2026-12-11 oop-console self-reported
  2026-12-21 oop-console verified (міні-задача + пояснення)
