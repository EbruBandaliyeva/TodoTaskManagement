using System;
using System.Collections.Generic;
using System.Text;

namespace Todo.Domain.Entities
{
    public class TodoTask
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }

        public TodoTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title bos ola bilmez");
            }

            Id = Guid.NewGuid();
            Title = title;
            IsCompleted = false;
        }
        public void Complete()
        {
            if (IsCompleted)
            {
                throw new InvalidOperationException("Task Artiq Tamamlanib");
            }
            IsCompleted = true;
        }
    }
}
