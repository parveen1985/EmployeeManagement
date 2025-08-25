using EmployeeApp.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }   //  creates "Employees" table by default

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().ToTable("Employee"); // force table name


        modelBuilder.Entity<Employee>().Property(e => e.Salary)
          .HasColumnType("decimal(18,2)");

        //  Default Data Seeding
        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                Id = 1,
                Name = "John",
                Email = "john@gmail.com",
                Department = Department.IT,
                HireDate = DateTime.Today.AddYears(-2),
                Salary = 60000
            },
            new Employee
            {
                Id = 2,
                Name = "Madan",
                Email = "madan.gmail.com",
                Department = Department.HR,
                HireDate = DateTime.Today.AddYears(-1),
                Salary = 50000
            },
            new Employee
            {
                Id = 3,
                Name = "Mydeen",
                Email = "mydeen@gmail.com",
                Department = Department.Finance,
                HireDate = DateTime.Today.AddMonths(-6),
                Salary = 70000
            },
            new Employee
            {
                Id = 4,
                Name = "Parveen",
                Email = "parveen@gmail.com",
                Department = Department.Marketing,
                HireDate = DateTime.Today.AddMonths(-3),
                Salary = 65000
            },
            new Employee
            {
                Id = 5,
                Name = "Nisha",
                Email = "nisha@gmail.com",
                Department = Department.IT,
                HireDate = DateTime.Today,
                Salary = 80000
            },
             new Employee
             {
                 Id = 6,
                 Name = "Kamal",
                 Email = "kamal@gmail.com",
                 Department = Department.IT,
                 HireDate = DateTime.Today,
                 Salary = 80000
             }
        );
    }
}
