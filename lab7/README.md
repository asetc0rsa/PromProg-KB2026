# Лабораторные работы №1–4 (ASP.NET Core MVC)

Готовое cumulative-приложение: каждая следующая лаборатория использует проект предыдущей.

## Состав

| Лабораторная | Что реализовано | Файлы |
|---|---|---|
| №1 «Знакомство с HTML» | Статическая HTML-страница с Bootstrap 4.3 / FontAwesome, шапка, меню, информация пользователя, подвал, форма с `method="post"` | `WebLabsV06/wwwroot/lab1.html`, `wwwroot/css/site.css`, `wwwroot/lib/*`, `wwwroot/images/avatar.jpg` |
| №2 «ASP.NET MVC и Razor» | Контроллеры `Home`, `Product`, `Cart`; представление `Index` с Razor-циклом `for`, `ViewData`, `SelectList` + `asp-items`, макет с tag-helpers | `Controllers/`, `Views/Home/Index.cshtml`, `Views/Shared/_Layout.cshtml`, `Views/_ViewStart.cshtml` |
| №3 «Частичные представления и компоненты» | `MenuViewComponent` с активным пунктом меню, `CartViewComponent`, частичное представление `_UserPartial.cshtml` | `Components/`, `Models/MenuItem.cs`, `Views/Shared/Components/`, `Views/Shared/_UserPartial.cshtml` |
| №4 «ASP.NET Core Identity» | Регистрация/вход/выход, роли (`admin`), простые пароли, отдельный проект DAL, миграции,начальные данные, изменение пользовательской панели | `WebLabsV06.DAL/`, `Areas/Identity/Pages/Account/`, `Services/DbInitializer.cs`, `Areas/Admin/Pages/Index.cshtml` |

## Запуск

```bash
cd /home/c0rsa/Desktop/lab55
dotnet build WebLabsV06.slnx
cd WebLabsV06
dotnet run
```

Открыть:

- главная страница — `http://localhost:5088/` (порт смотри в `Properties/launchSettings.json`);
- лабораторная №1 — `http://localhost:5088/lab1.html`;
- каталог — `http://localhost:5088/Product`;
- корзина — `http://localhost:5088/Cart`;
- администрирование (только для роли `admin`) — `http://localhost:5088/Admin`;
- вход — `http://localhost:5088/Identity/Account/Login`.

### Пользователи (создаются автоматически при первом запуске)

| Email | Пароль | Роль |
|---|---|---|
| `user@mail.ru` | `123456` | — |
| `admin@mail.ru` | `123456` | `admin` |

При старте приложение само применяет миграции и заполняет базу (`Services/DbInitializer.cs`).

## Проверка лабораторных заданий

1. **Лаб 1.** Открыть `/lab1.html`, нажать F12 → Network, отправить форму. Во вкладке Headers → Form Data видны отправленные поля (форма использует `POST`).
2. **Лаб 2.** На главной: цикл `for` формирует `<ol type="A">`, заголовок из `ViewData["Text"]`, список `<select>` получает данные через `asp-items`.правый клик по списку → «Инспектировать элемент» — атрибут `value` равен 1, 2, 3.
3. **Лаб 3.** Главное меню формируется компонентом `Menu`; текущий пункт выделяется классом `active`. Корзина — компонент `Cart`, пользовательская информация — `_UserPartial.cshtml`.
4. **Лаб 4.** Войти как `user@mail.ru`, убедиться, что в панели отображается имя и корзина; «Log off» разлогинивает. Войти как `admin@mail.ru` — страница `/Admin` доступна. Для `user@mail.ru` она вернёт AccessDenied.

## Отличия от методички (обязательная адаптация под Linux/.NET 10)

- Вместо Visual Studio используется `dotnet CLI`,solution-file — `WebLabsV06.slnx`.
- Вместо `Startup.cs` используется `Program.cs` (.NET 6+). Вся логика `ConfigureServices`/`Configure` перенесена туда.
- Вместо SQL Server LocalDB используется **SQLite** (`weblabs.db` в каталоге проекта), так как в среде Linux нет SQL Server. Строка подключения для SQL Server сохранена в `appsettings.json` (`SqlServerConnection`). Для перехода на SQL Server достаточно заменить `UseSqlite` на `UseSqlServer` и использовать эту строку.
- Страницы Identity созданы вручную по образцу scaffolding (Login / Logout / Register), так как генератор Visual Studio недоступен.
- `AddDefaultUI(UIFramework.Bootstrap4)` в .NET 10 отсутствует — вместо него используются собственные страницы в `Areas/Identity/Pages/Account`.
- Статическая страница `/lab1.html` не обрабатывает POST на сервере (это статический файл); задание №2.7 демонстрирует передачу данных через Network.

## Контрольные вопросы

### Лабораторная работа №2

1. **Где будет находиться файл представления List контроллера Product?** — `Views/Product/List.cshtml` (или `Views/Shared/List.cshtml`, если используется Shared).
2. **Как на странице шаблона указать место для разметки представления?** — вызвать `@RenderBody()` (и `@RenderSection("Имя")` для секций).
3. **Как в представлении указать, куда поместить разметку на страницу шаблона?** — в представлении задать `Layout = "~/Views/Shared/_Layout.cshtml"` (обычно через `_ViewStart.cshtml`), а секции — через `@section Имя { ... }`.
4. **Для чего используется tag-helper `asp-action`?** — чтобы сгенерировать URL (`href`) на метод контроллера с учётом маршрутизации; также позволяет передать параметры через `asp-route-*`.

### Лабораторная работа №3

1. **Как передать в представление одновременно несколько объектов разных классов?** — через `ViewData`/`ViewBag`, через составную модель (ViewModel), содержащую свойства нужных типов, или через `Tuple`/анонимный объект.
2. **Что такое строго типизированное представление?** — представление с директивой `@model T`; свойство `Model` имеет известный компилятору тип `T`, что даёт IntelliSense и проверку типов.

### Лабораторная работа №4

1. **Что такое шаблон проектирования «Внедрение зависимостей» (DI)?** — объект получает свои зависимости извне (через конструктор, свойство или параметр), а не создаёт их сам. Это ослабляет связность и упрощает тестирование.
2. **Как DI реализуется в ASP.NET MVC?** — сервисы регистрируются в контейнере на этапе настройки (`builder.Services.Add...` / `ConfigureServices`), а фреймворк автоматически внедряет их в конструкторы контроллеров, компонентов, PageModel и в представления через `@inject`.
3. **Как работает привязка модели к параметрам методов контроллера?** — ASP.NET Core сопоставляет данные запроса (маршрут, query string, form, JSON-тело) с именами параметров/свойствами модели, использует конвертеры типов и валидацию; результат доступен как аргумент действия или через `ModelState`.
4. **Для чего используется библиотека Moq?** — для создания мок-объектов в юнит-тестах: имитация зависимостей (интерфейсов) и настройка ожидаемых вызовов/результатов без реальной реализации.
