using System.Text.Json.Serialization;

namespace Todo.Core
{
    public class TodoItem
    {
        [JsonInclude]
        public Guid Id { get; private set; } = Guid.NewGuid();

        [JsonInclude]
        public string Title { get; private set; }

        [JsonInclude]
        public bool IsDone { get; private set; }

        public TodoItem(string title)
        {
            Title = NormalizeTitle(title);
        }

        [JsonConstructor]
        private TodoItem(Guid id, string title, bool isDone)
        {
            Id = id;
            Title = NormalizeTitle(title);
            IsDone = isDone;
        }

        public void MarkDone() => IsDone = true;

        public void MarkUndone() => IsDone = false;

        public void Rename(string newTitle) => Title = NormalizeTitle(newTitle);

        private static string NormalizeTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title required", nameof(title));
            }

            return title.Trim();
        }
    }
}
