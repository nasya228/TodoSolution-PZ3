# Todo.Core

Простая .NET 8 библиотека для работы со списком задач: добавление, удаление,
отметка выполнения, поиск, сохранение и загрузка в JSON.

## Установка из GitHub Packages

1. Создайте Personal access token (classic) с правом `read:packages`.
   Токен нужен и для публичных пакетов. Не добавляйте его в репозиторий.
2. Добавьте источник (замените `OWNER` на логин владельца, `TOKEN` на токен):

```bash
dotnet nuget add source "https://nuget.pkg.github.com/OWNER/index.json" --name github --username OWNER --password TOKEN --store-password-in-clear-text
```

3. Установите пакет в свой проект:

```bash
dotnet add package Todo.Core --version 0.1.0 --source github
```

В Visual Studio: Сервис → Параметры → Диспетчер пакетов NuGet → Источники пакетов,
добавьте тот же URL и выберите этот источник при установке.

## Использование

```csharp
using Todo.Core;

var list = new TodoList();
var item = list.Add("Купить молоко");
list.MarkDone(item.Id);

list.Save("tasks.json");

var restored = new TodoList();
restored.Load("tasks.json");

restored.Remove(item.Id);
```

## Сборка и тесты

```bash
dotnet test
dotnet pack Todo.Core/Todo.Core.csproj -c Release -o ./artifacts
```
