using todo.Models;

namespace todo.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();


            if (context.Users.Any())
            {
                return; 
            }


            var categories = new Category[]
            {
                new Category { Name = "Работа", Color = "#3498db" },
                new Category { Name = "Личное", Color = "#2ecc71" },
                new Category { Name = "Учеба", Color = "#9b59b6" },
                new Category { Name = "Здоровье", Color = "#e74c3c" },
                new Category { Name = "Финансы", Color = "#f39c12" }
            };
            context.Categories.AddRange(categories);

            // администратор
            var admin = new User
            {
                Username = "admin",
                Email = "admin@example.com",
                PasswordHash = "hashed_password_here", 
                CreatedAt = DateTime.Now,
                IsAdmin = true
            };

            var user = new User
            {
                Username = "user1",
                Email = "user1@example.com",
                PasswordHash = "hashed_password_here",
                CreatedAt = DateTime.Now,
                IsAdmin = false
            };

            context.Users.AddRange(admin, user);
            context.SaveChanges();

            // заметки
            var notes = new Note[]
            {
                new Note
                {
                    Title = "Добро пожаловать!",
                    Content = "Это ваша первая заметка",
                    Type = NoteType.Daily,
                    Priority = PriorityLevel.Medium,
                    CreatedDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(7),
                    IsCompleted = false,
                    UserId = user.Id,
                    CategoryId = categories[1].Id
                },
                new Note
                {
                    Title = "Важное сообщение от администратора",
                    Content = "Пожалуйста, ознакомьтесь с правилами",
                    Type = NoteType.Admin,
                    Priority = PriorityLevel.High,
                    CreatedDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(30),
                    IsCompleted = false,
                    UserId = admin.Id,
                    CategoryId = categories[0].Id
                },
                new Note
                {
                    Title = "Задачи на сегодня",
                    Content = "1. Проверить почту\n2. Создать отчет\n3. Встреча в 15:00",
                    Type = NoteType.Today,
                    Priority = PriorityLevel.High,
                    CreatedDate = DateTime.Now,
                    DueDate = DateTime.Now,
                    IsCompleted = false,
                    UserId = user.Id,
                    CategoryId = categories[0].Id
                }
            };
            context.Notes.AddRange(notes);


 
            context.AdminNotifications.AddRange(notifications);

            context.SaveChanges();
        }
    }
}