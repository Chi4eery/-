# SportsShop Demo (ООО «СпортТов»)

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6)
![SQL Server](https://img.shields.io/badge/DB-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Status](https://img.shields.io/badge/build-passing-success)

Учебное desktop-приложение для магазина спортивных товаров на `C#`, `Windows Forms` и `SQL Server`.

## О проекте
Приложение реализует базовый цикл работы магазина:
- авторизация пользователя или вход как гость;
- просмотр каталога товаров карточками;
- поиск, сортировка и фильтрация (по роли);
- добавление, редактирование и удаление товаров;
- просмотр и управление заказами.

Интерфейс полностью на русском языке, с кастомной цветовой темой и карточным отображением каталога.

## Функциональность
### Каталог товаров
- карточки с фото, описанием, ценой, скидкой, остатком и метаданными;
- визуальная подсветка товаров:
  - нет в наличии;
  - высокая скидка;
  - выбранная карточка;
- поиск по тексту;
- сортировка по остатку (возрастание/убывание);
- фильтр по поставщику.

### Товары (CRUD)
- создание нового товара с автогенерацией артикула;
- редактирование существующего товара;
- удаление товара (с проверкой, что товар не участвует в заказах);
- загрузка изображения товара с ограничением до `300x200`.

### Заказы
- список заказов: статус, пункт выдачи, дата заказа, дата выдачи;
- создание/редактирование/удаление заказа;
- привязка товара к заказу по артикулу;
- генерация кода получения (`ReceiptCode`), если колонка присутствует в БД.

## Роли пользователей
| Роль | Доступ |
|---|---|
| `Администратор` (`RoleId = 1`) | Полный доступ: каталог, товары, заказы (CRUD). |
| `Менеджер` (`RoleId = 2`) | Каталог с поиском/сортировкой/фильтрацией, просмотр списка заказов. |
| `Гость` (`RoleId = 3`) | Только просмотр каталога без расширенных фильтров. |

## Технологии
- `.NET 8` (`net8.0-windows`)
- `Windows Forms`
- `System.Data.SqlClient`
- `SQL Server` (`SportsShopDB`)

## Структура проекта
```text
demo.sln
demo/
  Program.cs              # точка входа
  Form1.cs                # авторизация
  Form2.cs                # каталог товаров
  Form3.cs                # добавление/редактирование товара
  Form4.cs                # список заказов
  Form5.cs                # добавление/редактирование заказа
  Producties.cs           # карточка товара (UserControl)
  Properties/Resources.*  # встроенные ресурсы
  Resources/              # изображения и иконки
```

## Требования
- Windows 10/11
- .NET SDK 8.0+
- SQL Server Express (или другой SQL Server)
- База данных `SportsShopDB` с таблицами:
  - `User`, `Product`, `Producer`, `Provider`, `Category`, `Unit`
  - `Order`, `OrderStatus`, `PickUpPoint`, `ProductInOrder`

## Настройка подключения к БД
В проекте строка подключения сейчас зашита в коде. Перед запуском проверьте сервер и БД в файлах:
- `demo/Form1.cs`
- `demo/Form2.cs`
- `demo/Form3.cs`
- `demo/Form4.cs`
- `demo/Form5.cs`

Текущий шаблон:
```csharp
Data Source=localhost\SQLEXPRESS;Initial Catalog=SportsShopDB;Integrated Security=True;TrustServerCertificate=True
```

## Запуск
```bash
dotnet restore demo.sln
dotnet build demo.sln
dotnet run --project demo/demo.csproj
```

## Проверка сборки
Сборка проверена локально командой `dotnet build demo.sln`:
- ошибок: `0`
- предупреждения: есть (в основном `System.Data.SqlClient` и nullable-анализатор)

## Что можно улучшить
- вынести строку подключения в `appsettings.json`;
- перейти с `System.Data.SqlClient` на `Microsoft.Data.SqlClient`;
- добавить SQL-скрипт инициализации БД;
- добавить автоматические тесты и `.gitignore`.

## Статус
Проект в рабочем состоянии и подходит как учебный/демонстрационный кейс WinForms + SQL Server.
