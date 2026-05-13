using System;
using System.Collections.Generic;
using System.Text;

namespace TodoApp
{
    public class TodoUl
    {
        private readonly TodoService _service = new();
        public void ShowTodo()
        {
            var todos = _service.GetTodos();
            Console.WriteLine("======= DANH SÁCH CÔNG VIỆC ======");
            foreach (var item in todos)
            {
                Console.WriteLine(item.ToString());
            }
            if (todos.Count == 0)
                Console.WriteLine("Chưa có công việc!");
        }
        public void ShowMenu()
        {
            Console.WriteLine("Chức năng: ");
            Console.WriteLine("1. Thêm mới công việc ");
            Console.WriteLine("2. Đánh dấu hoàn thành  ");
            Console.WriteLine("3. Xóa công việc ");
            Console.WriteLine("4. Sửa công việc ");
            Console.WriteLine("0. Thoát ");
            Console.Write("Chọn: ");
        }
        public void AddTodo()
        {
            Console.WriteLine("Nhập Nội dung công việc: ");
            string input = Console.ReadLine();
            _service.AddTodo(input);
        }
        public void DeleteTodo ()
        {
            Console.Write("Nhập Id công việc muốn xóa ");
            int id = int.Parse(Console.ReadLine());
            _service.RemoveTodo(id);
        }
        public void ToggleTodo()
        {
            Console.WriteLine("Nhập Id công việc muốn đánh dấu ");
            int id = int.Parse(Console.ReadLine());
            _service.ToggleTodo(id);
        }
        public void EditTodo ()
        {
            Console.WriteLine("Nhập Id công việc");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập nội dung mới: ");
            string input = Console.ReadLine();
            _service.UpdateTodo(id,input);
        }
        public void Run()
        {
            while(true)
            {
                Console.Clear();
                ShowTodo();
                ShowMenu();
                string choice = Console.ReadLine();
                switch(choice)
                {
                    case "1":
                        AddTodo(); break;
                    case "2":
                        ToggleTodo(); break;
                    case "3":
                        DeleteTodo(); break;
                    case "4":
                        EditTodo(); break;
                    default:
                        Console.WriteLine("lựa chọn không hợp lệ");
                        break;
                }
                Console.WriteLine("Nhấn phím bất kỳ để tiếp tục");
                Console.ReadLine();
            }
        }
    }
}
