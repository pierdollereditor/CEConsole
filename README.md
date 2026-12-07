# Практическое задание

**Дисциплина:** Поддержка и тестирование программных модулей  
**Тема:** Комплексная разработка, тестирование и демонстрация модуля управления компаниями и сотрудниками  
**Язык и платформа:** C# / .NET 9.0

**Выполнил:** Маркелов Игорь Вячеславович, группа ИПО-31  
**Проверяющий:** Берестов Дмитрий Борисович  
**Срок сдачи:** 07.12.2026

---

## 1. Краткое описание архитектуры

Решение `libCompEmp.sln` состоит из трёх проектов:

```
libCompEmp.sln
├── src/
│   ├── libCompEmp/            — библиотека бизнес-логики
│   │   ├── ApplicationContext.cs
│   │   ├── CEFactory.cs
│   │   ├── Company.cs
│   │   ├── CompanyDto.cs
│   │   ├── Employee.cs
│   │   ├── EmployeeDto.cs
│   │   ├── IRepository.cs
│   │   └── Repository.cs
│   │
│   └── CEConsole/             — консольное приложение
│       ├── Program.cs
│       ├── Menu.cs
│       ├── ConsoleInput.cs
│       ├── ViewUtils.cs
│       └── AppContextInitializer.cs
│
└── tests/
    └── libCompEmp.Tests/      — тесты xUnit
        ├── libCompEmp.Tests.csproj
        └── Tests/
            ├── CompanyTests.cs
            ├── EmployeeTests.cs
            └── RepositoryIntegrationTests.cs
```

Модуль построен по слоям:

1. **Модели** (`Company`, `Employee`) — хранят данные и проверяют имя при создании.
2. **Контекст** (`ApplicationContext`) — единое хранилище компаний (`ObservableCollection<Company>`). Сотрудники хранятся внутри компаний.
3. **Фабрика** (`CEFactory`) — единственный поставщик новых сущностей, генерирует ID и сразу добавляет объекты в контекст.
4. **Репозиторий** (`Repository` / `IRepository`) — предоставляет CRUD-операции и делегирует создание фабрике.
5. **DTO** (`CompanyDto`, `EmployeeDto`) — плоские структуры только для передачи/отображения данных.
6. **Консольный слой** (`CEConsole`) — меню, ввод и форматированный вывод; использует только репозиторий.

Связь «многие к одному»: несколько сотрудников принадлежат одной компании. `Employee.CompanyId` хранит идентификатор компании, `Employee.Company` — ссылку на объект компании (может быть `null` после удаления компании).

Все проекты нацелены на `net9.0`, для всех включены:

```xml
<ImplicitUsings>enable</ImplicitUsings>
<Nullable>enable</Nullable>
```

Единое пространство имён библиотеки — `namespace libCompEmp;`.

---

## 2. Назначение классов

| Класс | Назначение |
|---|---|
| `Company` | Модель компании. Свойства `Id` (только чтение), `Name`, `Employees`. Конструктор проверяет имя и инициализирует список сотрудников. |
| `Employee` | Модель сотрудника. Свойства `Id` (только чтение), `Name`, `CompanyId`, `Company?`. Два конструктора: по `companyId` и по объекту `Company`. |
| `CompanyDto` | DTO компании: `Id`, `Name`, `Employees`. Только публичные свойства, без логики. |
| `EmployeeDto` | DTO сотрудника: `Id`, `Name`, `CompanyId`. Только публичные свойства, без логики. |
| `ApplicationContext` | Контекст данных. Хранит `ObservableCollection<Company>`. Реализует `IDisposable`. Единственный источник данных для репозитория. |
| `CEFactory` | Фабрика. Создаёт компании и сотрудников, автоматически назначает ID, добавляет объекты в контекст. Реализует `IDisposable`; после `Dispose()` операции выбрасывают `ObjectDisposedException`. |
| `IRepository` | Контракт всех операций с компаниями и сотрудниками. |
| `Repository` | Реализация `IRepository`. Работает через `ApplicationContext`, создание делегирует `CEFactory`. |
| `Menu` | Циклическое консольное меню и обработка действий пользователя. |
| `ConsoleInput` | Ввод чисел, строк и подтверждений с повторным запросом при ошибке. |
| `ViewUtils` | Форматирование заголовков, карточек компаний/сотрудников, сообщений и ошибок. |
| `AppContextInitializer` | Создаёт единственный контекст, репозиторий и фабрику, регистрирует фабрику в репозитории. |

### Модели

`Company`:

```csharp
public int Id { get; private set; }
public string Name { get; set; }
public List<Employee> Employees { get; set; }
```

`Company(string name, int id)` выбрасывает `ArgumentException`, если `name` равен `null`, пустой строке или строке из пробелов.

`Employee`:

```csharp
public int Id { get; private set; }
public string Name { get; set; }
public int CompanyId { get; set; }
public Company? Company { get; set; }
```

Оба конструктора проверяют имя; конструктор с объектом компании дополнительно выбрасывает `ArgumentNullException`, если компания равна `null`.

### DTO

DTO содержат только публичные свойства и не содержат методов создания, обновления или удаления. Используются для вывода, сериализации и передачи данных.

---

## 3. Фабрика и генерация ID

`CEFactory` отвечает за создание сущностей и назначение идентификаторов.

**ID компании:**

- если коллекция компаний пуста — `Id = 1`;
- иначе — `Max(Id всех компаний) + 1`.

**ID сотрудника:**

- ID уникален внутри компании;
- если у компании нет сотрудников — `EmployeeId = 1`;
- иначе — `Max(Id сотрудников этой компании) + 1`.

Фабрика:

- принимает `Repository` в конструкторе и работает через его контекст;
- созданную компанию сразу добавляет в `ApplicationContext.Companies`;
- созданного сотрудника сразу добавляет в `company.Employees` и связывает с компанией;
- после `Dispose()` выбрасывает `ObjectDisposedException` при попытке создать сущность.

Пример: в компании 1 сотрудники с ID 1 и 2, в компании 2 — сотрудник с ID 1. Это допустимо, так как ID уникальны внутри компании.

---

## 4. Репозиторий

`Repository` реализует `IRepository`, хранит ссылку на `ApplicationContext` и зарегистрированную фабрику.

- Конструктор принимает контекст; свойство `Context` доступно только для чтения.
- `FactoryRegistration(CEFactory factory)` устанавливает фабрику.
- Если фабрика не зарегистрирована, методы создания возвращают `null`.
- Репозиторий не создаёт сущности напрямую — только через фабрику.
- Поиск сотрудника выполняется через контекст по `companyId` и `employeeId`, а не по ссылке на объект.
- `RemoveCompany` разрывает связь сотрудников с компанией (`Company = null`), очищает список сотрудников и удаляет компанию из контекста.

---

## 5. Таблица «Метод — ожидаемое поведение»

| Метод | Сценарий | Ожидаемый результат |
|---|---|---|
| `Company(name, id)` | корректное имя | объект создан, список сотрудников пуст |
| `Company(name, id)` | `null` / пустое имя / пробелы | `ArgumentException` |
| `Employee(name, id, companyId)` | корректное имя | объект создан, `CompanyId` установлен |
| `Employee(name, id, company)` | корректные данные | `CompanyId == company.Id`, `Company == company` |
| `Employee(name, id, company)` | `company == null` | `ArgumentNullException` |
| `CreateCompany` | пустой контекст | компания с `Id = 1`, добавлена в контекст |
| `CreateCompany` | есть компании | `Id = Max + 1`, добавлена в контекст |
| `CreateEmployee` | компания не найдена | `null` |
| `CreateEmployee` | компания найдена | сотрудник добавлен в `company.Employees`, ID уникален внутри компании |
| `CreateCompany` / `CreateEmployee` после `Dispose` | фабрика удалена | `ObjectDisposedException` |
| `AddCompany` | фабрика не зарегистрирована | `null` |
| `AddCompany` | фабрика зарегистрирована | компания создана и добавлена в контекст |
| `AddCompanies` | передан `null` | `ArgumentNullException` |
| `AddCompanies` | пустой список | коллекция очищена, возвращено `0` |
| `AddCompanies` | список компаний | коллекция заменена, возвращено количество |
| `UpdateCompany` | компания найдена | название обновлено, `Id` не изменился |
| `UpdateCompany` | компания не найдена | `null` |
| `UpdateCompany` | `null` / пустое имя | `ArgumentNullException` / `ArgumentException` |
| `RemoveCompany` | компания существует | компания и связанные сотрудники удалены, ссылки разорваны |
| `RemoveCompany` | `null` | операция игнорируется |
| `GetCompanies` | есть компании | возвращена копия списка компаний |
| `GetCompany` | корректный ID | компания найдена |
| `GetCompany` | `id <= 0` или компании нет | `null` |
| `AddEmployee(name, company)` | фабрики нет / компания не найдена / имя некорректно | `null` |
| `AddEmployee(name, company)` | успешно | сотрудник создан, связан с компанией, добавлен в её список |
| `AddEmployee(name, companyId)` | компания не найдена | `null` |
| `AddEmployee(name, companyId)` | успешно | сотрудник создан и связан с компанией |
| `AddEmployees` | `company` или `emplist` равен `null` | `ArgumentNullException` |
| `AddEmployees` | корректный список | коллекция сотрудников заменена, возвращено количество |
| `UpdateEmployee` | сотрудник найден | имя обновлено, `Id` не изменился |
| `UpdateEmployee` | сотрудник не найден | `null` |
| `UpdateEmployee` | `employee == null` | `ArgumentNullException` |
| `RemoveEmployee` | сотрудник найден | удалён из коллекции компании |
| `RemoveEmployee` | сотрудник не найден | исключение не выбрасывается |
| `GetEmployees` | `company == null` | пустая коллекция |
| `GetEmployees` | компания существует | список сотрудников компании |
| `GetEmployee` | корректные ID | сотрудник найден |
| `GetEmployee` | `employeeId <= 0` или `companyId <= 0` | `null` |

---

## 6. Тестирование

Тестовый проект: `tests/libCompEmp.Tests`, фреймворк **xUnit**, целевая платформа **.NET 9.0**.

Подключённые пакеты:

```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" />
<PackageReference Include="xunit" Version="2.9.2" />
<PackageReference Include="xunit.runner.visualstudio" Version="2.8.2" />
<PackageReference Include="coverlet.collector" Version="6.0.2" />
```

Каждый тест построен по схеме **Arrange — Act — Assert**.

### 6.1. Тесты компаний (`CompanyTests.cs`)

1. `AddCompany_WithoutFactory_ReturnsNull` — добавление компании без фабрики возвращает `null`.
2. `AddCompany_WithFactory_CreatesCompanyAndAddsToContext` — компания создаётся с `Id = 1` и попадает в контекст.
3. `AddCompanies_AssignsSequentialIds` — ID компаний: 1, 2, 3.
4. `AddCompanies_ReplacesCollectionAndReturnsCount` — `AddCompanies` заменяет коллекцию и возвращает количество.
5. `GetCompanies_ReturnsAllCompanies` — возвращается непустая коллекция нужного размера.
6. `GetCompany_ById_ReturnsSameCompany` — компания находится по ID.
7. `GetCompany_InvalidId_ReturnsNull` — `GetCompany(0)` и `GetCompany(-1)` возвращают `null`.
8. `UpdateCompany_ChangesNameAndKeepsId` — название изменено, ID прежний.
9. `RemoveCompany_RemovesCompanyAndDetachesEmployees` — компания удалена, сотрудники отключены, `GetCompany` возвращает `null`.

### 6.2. Тесты сотрудников (`EmployeeTests.cs`)

1. `AddEmployee_WithoutFactory_ReturnsNull` — добавление сотрудника без фабрики возвращает `null`.
2. `AddEmployee_ByCompanyObject_CreatesLinkedEmployee` — сотрудник связан с компанией по объекту.
3. `AddEmployee_ByCompanyId_CreatesLinkedEmployee` — сотрудник связан с компанией по ID.
4. `AddMultipleEmployees_AssignsSequentialIdsInsideCompany` — ID сотрудников: 1, 2.
5. `GetEmployees_ReturnsAllCompanyEmployees` — количество сотрудников совпадает.
6. `GetEmployee_ById_ReturnsEmployee` — сотрудник найден по ID.
7. `GetEmployee_InvalidIds_ReturnsNull` — некорректные ID (`0`, `0`, `-1`) дают `null`.
8. `UpdateEmployee_ChangesNameAndKeepsId` — имя обновлено, ID прежний.
9. `AddEmployees_ReplacesCompanyEmployeeCollection` — `AddEmployees` заменяет коллекцию компании.
10. `RemoveEmployee_RemovesEmployeeFromCompany` — сотрудник удалён из коллекции компании.

### 6.3. Интеграционные тесты (`RepositoryIntegrationTests.cs`)

1. `FullScenario_CompaniesAndEmployeesAreConsistent` — полный сценарий: создание контекста, репозитория, фабрики, регистрация фабрики, добавление компаний и сотрудников в разные компании; проверка контекста, `GetCompany`, `GetEmployee`, `GetEmployees`.
2. `RemoveCompany_RemovesRelatedEmployeesAndBreaksLinks` — после удаления компании все связанные сотрудники удалены из контекста, их свойство `Company` равно `null`, `GetEmployee` возвращает `null`.

### 6.4. Результат запуска тестов

Команда:

```bash
dotnet test
```

Результат:

```
Пройден!   : не пройдено     0, пройдено    24, пропущено     0, всего    24, длительность 40 ms.
```

В формате из задания:

```
Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24
```

Сборка:

```
Сборка успешно завершена.
    Предупреждений: 0
    Ошибок: 0
```

### 6.5. Покрытие кода

Запуск с `coverlet.collector`:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Примерное покрытие библиотеки `libCompEmp`:

- покрытие строк — **72,3 %**;
- покрытие ветвей — **61,4 %**.

Покрытие рассчитано по файлу `coverage.cobertura.xml`, сформированному coverlet.

---

## 7. Скриншоты консольного приложения

Главное меню:

![Главное меню](docs/screenshots/01_main_menu.png)

Подменю компаний:

![Управление компаниями](docs/screenshots/02_companies_menu.png)

Подменю сотрудников:

![Управление сотрудниками](docs/screenshots/03_employees_menu.png)

Создание сотрудника:

![Создание сотрудника](docs/screenshots/08_create_employee.png)

Просмотр данных:

![Просмотр данных](docs/screenshots/04_view_data.png)

После обновления компании и сотрудника:

![После обновления](docs/screenshots/05_after_update.png)

После удаления компании вместе с сотрудниками:

![После удаления компании](docs/screenshots/06_after_delete.png)

После очистки всех данных:

![После очистки](docs/screenshots/07_after_clear.png)

---

## 8. Консольное приложение

### Меню

1. Управление компаниями
2. Управление сотрудниками
3. Просмотр данных
4. Очистка всех данных
5. Выход

Подменю компаний: добавить, показать список, обновить (выбор по ID), удалить (с подтверждением), назад.  
Подменю сотрудников: добавить (ID компании + имя), показать, обновить (ID компании + ID сотрудника), удалить (с подтверждением), назад.

`AppContextInitializer` создаёт контекст, репозиторий и фабрику один раз; все операции выполняются через один репозиторий. Отдельные контексты не создаются.

`ConsoleInput`:

- `ReadInt` повторяет запрос при нечисловом вводе;
- `ReadString` возвращает введённую строку (пустую или `null`, если ввод пуст);
- `Confirm` принимает `y` / `n`, `yes` / `no`, `да` / `нет`, `д` / `н`.

`ViewUtils` отвечает за заголовки, карточки компаний и сотрудников, сообщения и ошибки.

Обрабатываются: пустые строки, нечисловой ввод, отрицательные ID, несуществующие компании и сотрудники, удаление несуществующих сущностей, отмена операций пользователем.

---

## 9. Принятые решения

- **Хранение сотрудников внутри компании.** Отдельной коллекции сотрудников в контексте нет: сотрудник принадлежит компании, поэтому `company.Employees` одновременно является частью контекста. Это соответствует модели «многие к одному» и требованию удалять сотрудников вместе с компанией.
- **Копии коллекций в get-методах.** `GetCompanies` и `GetEmployees` возвращают `ToList()`, чтобы вызывающий код не мог незаметно изменить внутреннее состояние контекста.
- **Проверка имени в конструкторах.** Модели не пропускают `null`, пустые строки и строки из пробелов; репозиторий дополнительно проверяет имя в `UpdateCompany` и методы добавления сотрудника.
- **Обновление через объект-заготовку.** `UpdateCompany` и `UpdateEmployee` принимают объект с новыми данными, находят существующую сущность по ID и переносят в неё новое имя, сохраняя исходный ID и связи.
- **Простое консольное меню.** Приоритет отдан работоспособности и читаемости: циклическое меню, явные проверки ввода, подтверждение опасных операций.
- **Идентификаторы.** Генерация ID вынесена в фабрику; репозиторий и консольное приложение ID не придумывают.

---

## 10. Ограничения реализации

- Данные хранятся только в памяти; после завершения приложения они не сохраняются.
- `ApplicationContext.Dispose()` не запрещает дальнейшее использование коллекции — это пустая заготовка, как разрешено заданием.
- `CEFactory` после `Dispose()` выбрасывает `ObjectDisposedException` только при создании сущностей; чтение через репозиторий при этом остаётся доступным.
- `AddCompanies` и `AddEmployees` заменяют коллекции переданными объектами и не пересоздают их через фабрику — так задан контракт этих методов.
- Консольное приложение не сохраняет данные между запусками и не поддерживает импорт/экспорт.
- Скриншоты подготовлены по фактическому выводу работающего приложения и сохранены в виде PNG-изображений в `docs/screenshots`.

---

## 11. Сборка и запуск

```bash
# Сборка
dotnet build

# Тесты
dotnet test

# Консольное приложение
dotnet run --project src/CEConsole
```

Требуется .NET 9.0 SDK.

---

## 12. Репозиторий

Проект опубликован на GitHub:

**https://github.com/pierdollereditor/CEConsole**

Клонирование:

```bash
git clone https://github.com/pierdollereditor/CEConsole.git
```
