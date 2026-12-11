# Todo.Core

Моя библиотека для списка задач (ПЗ 3). Можно добавлять и удалять задачи, отмечать выполненные, искать, сохранять список в JSON и загружать обратно.

## Как подключить

Нужен токен GitHub (classic) с галочкой `read:packages`.

```bash
dotnet nuget add source "https://nuget.pkg.github.com/nasya228/index.json" --name github --username ТВОЙ_ЛОГИН --password ТВОЙ_ТОКЕН --store-password-in-clear-text
dotnet add package Todo.Core.PZ3 --version 0.1.0
```

## Пример

```csharp
using Todo.Core;

var list = new TodoList();
var task = list.Add("Купить молоко");
list.MarkDone(task.Id);
list.Save("tasks.json");
list.Load("tasks.json");
list.Remove(task.Id);
```

## Тесты

```bash
dotnet test
```
