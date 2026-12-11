using Xunit;
using Todo.Core;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add("  task  ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }

        [Fact]
        public void Add_EmptyTitle_Throws()
        {
            var list = new TodoList();
            Assert.Throws<ArgumentException>(() => list.Add("   "));
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void MarkDone_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.MarkDone(item.Id));
            Assert.True(item.IsDone);
        }

        [Fact]
        public void MarkDone_UnknownId_ReturnsFalse()
        {
            var list = new TodoList();
            Assert.False(list.MarkDone(Guid.NewGuid()));
        }

        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void SaveAndLoad_PreservesItems()
        {
            var path = Path.GetTempFileName();
            try
            {
                var source = new TodoList();
                var item = source.Add("Buy milk");
                item.MarkDone();
                source.Save(path);

                var target = new TodoList();
                target.Add("old task");
                target.Load(path);

                Assert.Single(target.Items);
                Assert.Equal(item.Id, target.Items[0].Id);
                Assert.Equal("Buy milk", target.Items[0].Title);
                Assert.True(target.Items[0].IsDone);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void Load_MissingFile_Throws()
        {
            var list = new TodoList();
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            Assert.Throws<FileNotFoundException>(() => list.Load(path));
        }
    }
}
