using System;
using System.Collections.Generic;
using System.Text;

namespace TodoApp
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public override string ToString()
        {
            return $"[{(IsCompleted ? "x" : " ")}] {Id} : {Title}";
        }
        public string ToFileString ()
        {
            return $"{Id} : {Title} : {IsCompleted}";
        }
        public static Todo FromFileString(string line)
        {
            var parts = line.Split(":");
            return new Todo
            {
                Id = int.Parse(parts[0]),
                Title = parts[1],
                IsCompleted = bool.Parse(parts[2])
            };
        }

    }
}
