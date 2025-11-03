using Microsoft.Extensions.DependencyInjection;
using TodoApp.Application.Contracts;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Enums;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Seeding
{
    public class DataSeeder
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            // Ensure database is created
            context.Database.EnsureCreated();

            if (context.Users.Any())
                return; // DB has been seeded

            // Seed test user
            var testUser = new User
            {
                UserName = "test1",
                PasswordHash = passwordHasher.Hash("veripark123")
            };
            context.Users.Add(testUser);
            context.SaveChanges();

            // Seed sample tasks
            var t1 = new TaskItem("Buy groceries", testUser.Id, PriorityLevel.Medium, "Milk, eggs") { CreateDate = DateTime.UtcNow };
            var t2 = new TaskItem("Daily meeting notes", testUser.Id, PriorityLevel.High) {  CreateDate = DateTime.UtcNow };
            var t3 = new TaskItem("Read docs", testUser.Id, PriorityLevel.Low) { CreateDate = DateTime.UtcNow, };
            context.TaskItems.AddRange(t1, t2, t3);
            context.SaveChanges();


        }
    }
}
