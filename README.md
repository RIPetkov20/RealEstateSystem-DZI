# PropertyPro

PropertyPro е уеб платформа за управление на недвижими имоти, разработена с ASP.NET Core, предоставяща възможност за ефективна комуникация между мениджъри на имоти и клиенти. Проектът е разработен като част от дипломна работа в ПГКПИ – Бургас.

## 🌐 Основни функционалности

### За мениджъри:
- **Управление на имоти:** създаване, редактиране, изтриване, филтриране.
- **Управление на договори:** сключване, редакция, генериране на PDF отчети.
- **Управление на запитвания:** преглед, отговор и промяна на статуси.
- Поддържан потребителски интерфейс с OpenStreetMap и Rich Text Editor (TinyMCE).

### За клиенти:
- **Преглед на налични имоти:** визуално представяне с филтри и карта.
- **Изпращане на запитвания:** подаване на запитвания чрез формуляр.
- **Проследяване на запитвания:** актуална информация за статуса и детайлите на имота.

## 🧱 Архитектура на проекта

Проектът е разделен на три основни слоя, съхранени в папката src:

- **Data Layer** (`RealEstateSystem.Data`) – съдържа базата от данни и моделите.
- **Business Logic Layer** (`RealEstateSystem.Services`) – управлява бизнес логиката и функционалността.
- **Presentation Layer** (`RealEstateSystem.Presentation`) – Razor Pages и MVC уеб интерфейс.

Допълнителни проекти:
- `RealEstateSystem.Common` – ресурсни файлове и преводи.
- `RealEstateSystem.Services.Tests` – unit тестове за бизнес логиката.
- `RealEstateSystem.Presentation.Tests` – тестове за уеб интерфейса.

## 🧪 Тестване

Използвани технологии:
- **xUnit**, **Moq**, **FluentAssertions** – за unit и integration тестове.
- **Microsoft.EntityFrameworkCore.InMemory** – временна база за тестване.
- **Coverlet.Collector** – за генериране на покритие на тестовете.

## 🔧 Технологии и зависимости

- ASP.NET Core 8
- Entity Framework Core 8 (Code First)
- Razor Pages (MVC)
- SendGrid (изпращане на имейли)
- LINQ, Dependency Injection, Repository & Factory Patterns
- StyleCop Analyzer

## 💬 Дизайнерски шаблони (Design Patterns)

- Dependency Injection (IoC)
- Repository Pattern
- Factory Pattern

## 🚀 Бъдещо развитие

- Поддръжка на PWA и реално време уведомления
- Виртуални обиколки на имоти
- API за интеграция с външни системи
- Инструменти за пазарен анализ

## ⚙️ Инсталация и стартиране на проекта

### Предварителни изисквания

- [.NET SDK 8.0.100](https://dotnet.microsoft.com/download/dotnet/8.0)
- Entity Framework Core 9.0.0 с команда `dotnet tool install --global dotnet-ef --version 9.0.0` в терминала на Visual Studio 2022 или JetBrains Rider
- [SQL Server](https://www.microsoft.com/en-us/sql-server/) или друга поддържана база от данни
- [Node.js и npm](https://nodejs.org/) (при необходимост за компилиране на фронтенд части)
- IDE като Visual Studio 2022 или JetBrains Rider
- Git

### Стъпки за инсталация

1. **Клониране на репозиторито:**
   ```bash
   git clone https://github.com/codingburgas/2425-dzi-csharp-RIPetkov20.git
2. **Конфигурация на базата данни с LocalDB**
   Проектът е предварително зададен за свързване с инстанцията LocalDB в SSMS.
   Ако не е свързан, за да осъществите достъп до базата данни, отворете файла `appsettings.json` в проекта `RealEstateSystem.Presentation` и актуализирайте секцията `ConnectionStrings` със следния пример за инстанцията LocalDB в SSMS: "DefaultConnection": `Server=(localdb)\\MSSQLLocalDB;Database=RealEstateSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true`. Ако машината, на която се клонира проекта използва друг сървър напишете неговото име вместо `(localdb)\\MSSQLLocalDB`. За стартиране на интеграционните тестове трябва да се изпълнят същите действия и за файла `appsettings.Test.json`.

3. **Стартиране на проекта**
   Ако сте задали правилният сървър във файла `appsettings.json` значи сте гототви да стартирате приложението. Няма нужда от обновяване на базата данни, за да се приложи последната миграция понеже файлът `AppPreparation.cs` го прави автоматично.

### Достъп до проекта от виртуалната машина
Всичко е настроено и готово за употреба.
В случай на неуспешно стартиране на проекта във виртуалната машина е нужно да се провери дали е поставено правилнито име на сървъра за базата данни във файла `appsettings.json` и дали записите за таблиците от файлът Record в папка Query, съдържащ заявката, която трябва да се приложи за базата данни, са запазени преди стартиране на проекта на нова машина.
