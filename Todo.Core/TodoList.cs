using System.Text.Json;

namespace Todo.Core
{
    public class TodoList
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        private readonly List<TodoItem> _items = new();

        public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

        public int Count => _items.Count;

        public TodoItem Add(string title)
        {
            var item = new TodoItem(title);
            _items.Add(item);
            return item;
        }

        public bool Remove(Guid id) => _items.RemoveAll(i => i.Id == id) > 0;

        public bool MarkDone(Guid id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            item?.MarkDone();
            return item is not null;
        }

        public IEnumerable<TodoItem> Find(string substring) =>
            _items.Where(i => i.Title.Contains(substring ?? string.Empty, StringComparison.OrdinalIgnoreCase));

        public void Save(string path)
        {
            var json = JsonSerializer.Serialize(Items, JsonOptions);
            File.WriteAllText(path, json);
        }

        public void Load(string path)
        {
            var json = File.ReadAllText(path);
            var loaded = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions)
                         ?? throw new JsonException("File does not contain a task list");

            _items.Clear();
            _items.AddRange(loaded);
        }
    }
}
