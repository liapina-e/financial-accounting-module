# Модуль «Учет финансов» - ВШЭ-Банк

## Описание проекта
Консольное приложение для управления личными финансами с поддержкой учета счетов, категорий, операций (доходы/расходы), аналитикой и импортом/экспортом данных.

## Функциональность

### Основные возможности
- Создание, редактирование, удаление счетов
- Создание, редактирование, удаление категорий (доход/расход)
- Создание, редактирование, удаление операций с автоматическим пересчетом баланса
- Валидация данных при создании объектов

### Дополнительные возможности
- **Аналитика**: разница доходов/расходов, группировка по категориям, статистика по месяцам
- **Импорт/экспорт**: поддержка JSON, CSV, YAML форматов
- **Сервисные функции**: пересчет баланса, измерение времени операций
- **Отмена операций**: поддержка Undo для всех команд
- **Измерение времни операций**: поддержка измерения времени выполнения операций с помощью декоратора

## Архитектура и паттерны

### Реализованные паттерны GoF

### Factory 
**Файлы:** Factory/BankAccountFactory.cs, Factory/CategoryFactory.cs, Factory/OperationFactory.cs.  
**Зачем:** централизует создание сущностей и в одном месте выполняет валидацию/инициализацию (избегает дублирования new + валидаций по коду).

### Facade 
**Файлы:** FacadeForValidation/ValidationFacade.cs, Analithics/AnalithicsFacade.cs, WorkingWithFiles/ExportToFile/FacadeForExport.cs.  
**Зачем:** предоставляет простой интерфейс для сложных подсистем (валидация, аналитика, экспорт), снижает связанность клиентов с деталями реализации.

### Command 
**Файлы:** Commands/*Command.cs (Create/Edit/Delete/Recalculate).  
**Зачем:** каждая пользовательская операция оформлена как команда — это даёт удобную структуру для вызова/логирования и возможности undo (частично реализовано в некоторых командах).

### Decorator 
**Файл:** Commands/TimedCommandDecorator.cs.  
**Зачем:** оборачивает команды, добавляя универсальное поведение — измерение времени выполнения (не дублируя код в каждой команде).

### Template Method 
**Файлы:** WorkingWithFiles/ImportFromFiles/Importer.cs, ImportFromCsv.cs, ImportFromJson.cs, ImportFromYaml.cs.  
**Зачем:** общий алгоритм импорта (открыть файл → распарсить → создать сущности → валидация/сохранение), парсинг форматов вынесен в подклассы.

### Visitor 
**Файлы:** WorkingWithFiles/ExportToFile/ExportVisitor.cs, FacadeForExport.cs.  
**Зачем:** при экспорте каждая сущность "принимает" посетителя, который знает, как её представить в нужном формате (CSV/JSON/YAML).

### Adapter 
**Расположение:** FacadeForValidation/Adapters/* (адаптеры валидаторов).  
**Зачем:** позволяет использовать ValidationFacade через интерфейсы IValidator<T>, упрощает интеграцию и тестирование.

### Proxy 
**Файл:** Commands/DomainReposytory/DomainRepositoryProxy.cs.  
**Зачем:** прокси-слой между клиентом и реальным репозиторием (DomainRepository). Предоставляет кэширование, логирование доступа, инвалидацию кэша при модификациях и делает архитектуру готовой к замене хранилища на реальную БД (без изменения клиентского кода).

# Реализация принципов SOLID
Проект полностью соответствует всем пяти принципам SOLID. 

## S: Single Responsibility Principle
- Каждый класс имеет ровно одну причину для изменения. 

- Класс BankAccount отвечает исключительно за хранение и обновление данных счёта — идентификатор, название, баланс. 
- Класс Category управляет только данными категории — идентификатор, тип (доход/расход), название — и проверяет корректность типа. 
- Класс Operation содержит только данные операции и валидирует их (например, сумма должна быть положительной).
- Фасады разделены по зонам ответственности:  AnalyticsFacade — отвечает исключительно за аналитические расчёты. FacadeForExport занимается только чтением и записью файлов. ValidationFacade отвечает за валидацию данных объектов.

## O: Open-Closed Principle
Классы открыты для расширения (новые функции через наследование/интерфейсы), но закрыты для изменения (не меняем существующий код).

- **Importer.cs:** Абстрактный шаблон — расширяем подклассами (например, ImportFromJson.cs для JSON-парсинга). Новый формат — новый подкласс, без правки базового.
- **IVisitor.cs:** Сущности закрыты, но новый экспорт — новый Visitor, без изменений в BankAccount.cs и т.д.
- **ICommand.cs:** Новая операция (например, "ExportCommand") — новый класс, реализующий интерфейс. Декоратор работает с любой.
- **OperationFactory.cs:** Новые правила валидации — добавляем в конструктор новый IValidator<Operation>, без правки метода Create().

Добавление формата импорта/экспорта или команды не ломает существующий код.

## L: Liskov Substitution Principle 
- Подтипы полностью заменяемы базовыми без нарушения поведения.
- **DomainRepositoryProxy.cs** реализует IDomainModel.cs — можно подставить вместо DomainRepository.cs.
- **TimedCommandDecorator.cs** реализует ICommand.cs — оборачивает любую команду (например, CreateBankAccCommand.cs), поведение не меняется.
- Подклассы Importer.cs (ImportFromCsv.cs и т.д.) заменяемы — все возвращают `List<Entity>`, валидация одинакова.
- **OperationWithDependenciesValidatorAdapter.cs** реализует IValidator<Operation> — подставляется в фабрику как базовый валидатор.

DI-контейнер может подменять реализации без ошибок, упрощает тестирование с моками.

## I: Interface Segregation Principle 
Интерфейсы маленькие и специализированные, клиенты зависят только от нужного.

- **IValidator<T>.cs:** Только Validate(T) — валидаторы не знают о фасадах или репозиториях.
- **ICommand.cs:** Только Execute() (и Undo() опционально) — команды не зависят от деталей хранения.
- **IVisitor.cs:** Методы Visit(BankAccount), Visit(Category), Visit(Operation) — отдельно для каждой сущности.
- **IDomainModel.cs:** Методы по типам (GetBankAccounts(), AddOperation() и т.д.).

DemoRunner.cs зависит только от ICommand и фасадов, не от всего проекта. Снижает coupling.

## D: Dependency Inversion Principle 
- Высокоуровневые модули зависят от абстракций, а не от деталей.
- Фабрики зависят от IValidator<T>.
- Команды зависят от IDomainModel.

# Реализация GRASP

## High Cohesion — Высокая связность
Классы содержат только тесно связанные элементы, что делает их легко поддерживаемыми. Это снижает сложность и повышает читаемость.

- **AnalithicsService.cs:** Все методы расчётов (разница доходов/расходов, группировка по категориям, ежемесячная статистика) в одном классе. Нет смешивания с выводом или хранением.
- **ValidationFacade.cs:** Координирует всю валидацию (для BankAccount, Category, Operation, включая зависимости). Все проверки — здесь, без размазывания по фабрикам или командам.
- **BankAccountFactory.cs:** Только создание + валидация счёта. Связанные параметры (id, name, balance) обрабатываются вместе. C фабриками для остальных типов также.
- **TimedCommandDecorator.cs:** Только добавление времени к командам.
- **Importer.cs:** Общий алгоритм импорта + валидация данных/файлов/зависимостей. Подклассы фокусированы на парсинге (например, ImportFromJson.cs: только JSON-парсинг и проверки полей).

Изменение валидации — только в фасаде. Добавление аналитики — только в сервисе.

## Low Coupling — Низкая связанность
Модули слабо зависят друг от друга, изменения в одном не влияют на другие. Это достигается через интерфейсы, фасады и паттерны.

- Сущности (BankAccount.cs и т.д.) не знают о репозитории, аналитике, файлах или валидаторах — только данные и Accept().
- Команды зависят только от абстракций (IDomainModel, фабрик) — не от конкретных реализаций.
- Visitor паттерн: Сущности не знают формат экспорта (CSV/JSON) — Visitor обрабатывает.
- Proxy (DomainRepositoryProxy.cs): Клиенты работают с интерфейсом, не зная о кэше или хранилище.
- Template Method в Importer.cs: Изолирует парсинг — изменение JSON-парсинга (ImportFromJson.cs) не влияет на CSV.
- DI: Нет жёстких new — зависимости инжектируются, легко подменять (например, mock репозиторий для тестов).

Смена хранилища (на БД) — меняется только DomainRepository.cs. Добавление формата импорта — новый подкласс, без правки существующих. 

## Структура проекта

```
kpo_hw2/
  kpo_hw2.sln
  kpo_hw2/
    RADME.md
    Entities/
      BankAccount.cs
      Category.cs
      Operation.cs
      Entity.cs
    Functionality/
      Program.cs
      DemoRunner.cs
    FacadeForValidation/
      IValidator.cs
      ValidationFacade.cs
      ValidationResult.cs
      CategoryValidator.cs
      OperationValidator.cs
      BankAccountValidator.cs
      Adapters/
        BankAccountValidatorAdapter.cs
        CategoryValidatorAdapter.cs
        OperationValidatorAdapter.cs
        OperationWithDependenciesValidatorAdapter.cs
    Factory/
      BankAccountFactory.cs
      CategoryFactory.cs
      OperationFactory.cs
    Commands/
      ICommand.cs
      CreateBankAccCommand.cs
      EditBankAccComand.cs
      DeleteBankAccCommand.cs
      CreateCategoryCommand.cs
      EditCategoryCommand.cs
      DeleteCategoryCommand.cs
      CreateOperationCommand.cs
      EditOperationCommand.cs
      DeleteOperationCommand.cs
      RecalculateBalanceCommand.cs
      TimedCommandDecorator.cs
      DomainReposytory/
      IDomainModel.cs
      Domain.Repository.cs
      DomainRepositoryProxy.cs
    Analithics/
      AnalithicsService.cs
      AnalithicsFacade.cs
    WorkingWithFiles/
      ImportFromFiles/
        Importer.cs
        ImportFromCsv.cs
        ImportFromJson.cs
        ImportFromYaml.cs
      ExportToFile/
        IVisitor.cs
        FacadeForExport.cs
        CsvExportVisitor.cs
        JsonExportVisitor.cs
        YamlExportVisitor.cs
    kpo_hw2.csproj
```

# Как запустить приложение

## Требования

- **.NET SDK 8.0+**
- **Visual Studio 2022**  или **Rider**
- **Зависимости:**
    - `Microsoft.Extensions.DependencyInjection` (v8.0+)
    - `YamlDotNet` (для YAML)

## Инструкция

1. Откройте `kpo_hw2.sln` в IDE
2. Соберите проект
3. Запустите его        

Либо
1. Распакуйте архив проекта в любую папку.
2. Откройте терминал и перейдите в папку проекта:
   ```bash
   cd path/to/kpo_hw2/kpo_hw2
   ```
3. Выполните команду:
   ```bash
   dotnet run
   ```

# Вывод в консоль:

В консоле будет показана вся функциональность программы.
- Создание/редактирование/удаление сущностей через команды
- Валидация (с ошибками и без)
- Аналитика (разница доходов/расходов, группировка, статистика)
- Экспорт в `export.json`, `export.csv`, `export.yaml`
- Импорт из файлов
- Пересчёт баланса
- Измерение времени команд

**Файлы создаются в `bin/Debug/net8.0/`**
