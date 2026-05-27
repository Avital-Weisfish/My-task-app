using Repositories.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context,int count)
        {
            if (context.Tasks.Any())
                return;

            var statuses = new[] { "Pending", "InProgress", "Completed" };
            var priorities = new[] { "Low", "Medium", "High" };

            var tasks = new List<TaskEntity>();

            for (int i = 1; i <= count; i++)
            {
                tasks.Add(new TaskEntity
                {
                    Title = $"Task {i}",
                    Status = statuses[Random.Shared.Next(statuses.Length)],
                    Priority = priorities[Random.Shared.Next(priorities.Length)]
                });
            }

            context.Tasks.AddRange(tasks);
            context.SaveChanges();
        }
    }
}
