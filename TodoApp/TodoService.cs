using System;
using System.Collections.Generic;
using System.Text;

namespace TodoApp
{
    public class TodoService
    {
        private readonly TodoRepository _repository = new();
        public List<Todo> GetTodos() => _repository.GetAll();
        public Todo AddTodo(string title) => _repository.AddTodo(title);

        public bool RemoveTodo(int id ) => _repository.RemoveTodo(id);
        public void ToggleTodo(int id) => _repository.ToggleComplete(id);
        public bool UpdateTodo(int id, string title) => _repository.UpdateTodo(id, title);

    }
}
