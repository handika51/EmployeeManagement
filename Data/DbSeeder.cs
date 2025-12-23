using System;
using System.Linq;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Data
{
    public static class DbSeeder
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Departments.Any())
                {
                    return;
                }

                context.Departments.AddRange(
                    new Department { Name = "IT" },
                    new Department { Name = "HRD" },
                    new Department { Name = "Production" },
                    new Department { Name = "Maintenance" }
                );

                context.SaveChanges();
            }
        }
    }
}
