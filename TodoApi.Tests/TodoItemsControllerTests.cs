using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using TodoApi.Controllers;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Tests
{
    public class TodoItemsControllerTests
    {
        private readonly Mock<ITodoItemRepository> _repoMock;
        private readonly TodoItemsController _controller;

        public TodoItemsControllerTests()
        {
            _repoMock = new Mock<ITodoItemRepository>();
            _controller = new TodoItemsController(_repoMock.Object);
        }

        [Fact]
        public async Task GetTodoItems_ReturnsOkWithItems()
        {
            var items = new List<TodoItem> { new() { Id = 1, Name = "A" }, new() { Id = 2, Name = "B" } };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(items);

            var result = await _controller.GetTodoItems();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsAssignableFrom<IEnumerable<TodoItem>>(ok.Value);
            Assert.Equal(2, returned.Count());
        }

        [Fact]
        public async Task GetTodoItem_ReturnsItem_WhenFound()
        {
            var item = new TodoItem { Id = 1, Name = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            var result = await _controller.GetTodoItem(1);

            Assert.Null(result.Result);
            Assert.Equal(item, result.Value);
        }

        [Fact]
        public async Task GetTodoItem_ReturnsNotFound_WhenMissing()
        {
            _repoMock.Setup(r => r.GetByIdAsync(42)).ReturnsAsync(() => null);

            var result = await _controller.GetTodoItem(42);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task PostTodoItem_ReturnsCreatedWithItem()
        {
            var item = new TodoItem { Name = "New" };
            _repoMock.Setup(r => r.AddAsync(It.IsAny<TodoItem>()))
                     .Callback<TodoItem>(t => t.Id = 5)
                     .Returns<TodoItem>(t => Task.FromResult(t));

            var result = await _controller.PostTodoItem(item);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var value = Assert.IsType<TodoItem>(created.Value);
            Assert.Equal(5, value.Id);
        }

        [Fact]
        public async Task PutTodoItem_ReturnsBadRequest_OnIdMismatch()
        {
            var item = new TodoItem { Id = 2 };
            var result = await _controller.PutTodoItem(1, item);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PutTodoItem_ReturnsNotFound_OnConcurrencyAndMissing()
        {
            var item = new TodoItem { Id = 3 };
            _repoMock.Setup(r => r.UpdateAsync(item)).ThrowsAsync(new DbUpdateConcurrencyException());
            _repoMock.Setup(r => r.ExistsAsync(item.Id)).ReturnsAsync(false);

            var result = await _controller.PutTodoItem(item.Id, item);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteTodoItem_ReturnsNoContent_WhenDeleted()
        {
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteTodoItem(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteTodoItem_ReturnsNotFound_WhenMissing()
        {
            _repoMock.Setup(r => r.DeleteAsync(2)).ReturnsAsync(false);

            var result = await _controller.DeleteTodoItem(2);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
