using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Data
{
    public static class DbSeeder2
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Employees.Any())
                {
                    return;
                }

                var departments = context.Departments.ToList();
                if (!departments.Any())
                {
                    departments = new List<Department>
                    {
                        new Department { Name = "IT" },
                        new Department { Name = "HRD" },
                        new Department { Name = "Production" },
                        new Department { Name = "Maintenance" }
                    };
                    context.Departments.AddRange(departments);
                    context.SaveChanges();
                }

                var random = new Random();
                var positions = new[] { "Operator", "Technician", "Leader", "Supervisor", "Manager" };
                var employees = new List<Employee>();

                for (int i = 1; i <= 20; i++)
                {
                    var position = positions[random.Next(positions.Length)];
                    var allowances = "BPJS";
                    if (position == "Supervisor" || position == "Manager") allowances += ",Laptop";
                    if (position != "Manager") allowances += ",Meal";

                    // Generate 16 digit NIK
                    var nikPart1 = random.Next(10000000, 99999999).ToString();
                    var nikPart2 = random.Next(10000000, 99999999).ToString();
                    var nik = nikPart1 + nikPart2;

                    var employee = new Employee
                    {
                        NIK = nik,
                        Name = $"Employee {i}",
                        Department = departments[random.Next(departments.Count)],
                        Position = position,
                        Allowances = allowances
                    };
                    employees.Add(employee);
                }
                context.Employees.AddRange(employees);
                context.SaveChanges();

                var overtimes = new List<OverTime>();
                for (int i = 1; i <= 20; i++)
                {
                    var emp = employees[random.Next(employees.Count)];
                    var start = DateTime.Now.AddDays(-random.Next(1, 30)).Date.AddHours(17);
                    var hours = random.Next(1, 4);
                    var finish = start.AddHours(hours);

                    var ot = new OverTime
                    {
                        Employee = emp,
                        TimeStart = start,
                        TimeFinish = finish,
                        ActualHours = hours,
                        CalculatedHours = hours * 2
                    };
                    overtimes.Add(ot);
                }
                context.OverTimes.AddRange(overtimes);
                context.SaveChanges();
            }
        }
    }
}
