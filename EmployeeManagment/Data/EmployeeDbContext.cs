using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Data;

public class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasKey(e => e.EmployeeId);
        modelBuilder.Entity<Department>().HasKey(d => d.DepartmentId);
        modelBuilder.Entity<Employee>().HasOne(e => e.Department).WithMany().IsRequired();
    }

    public static async Task SeedAsync(EmployeeDbContext db)
    {
        if (await db.Departments.AnyAsync()) return;
        var engineering = new Department { DepartmentId = 1, DepartmentName = "Engineering" };
        var humanResources = new Department { DepartmentId = 2, DepartmentName = "Human Resources" };
        db.Departments.AddRange(engineering, humanResources);
        db.Employees.AddRange(
            new Employee { EmployeeId = 1, FirstName = "Amina", LastName = "Diallo", Email = "amina@example.com", DateOfBrith = new DateTime(1992, 4, 18), Gender = Gender.Female, Department = engineering, PhotoPath = "images/amina.svg" },
            new Employee { EmployeeId = 2, FirstName = "Lucas", LastName = "Martin", Email = "lucas@example.com", DateOfBrith = new DateTime(1988, 9, 2), Gender = Gender.Male, Department = humanResources, PhotoPath = "images/lucas.svg" });
        await db.SaveChangesAsync();
    }
}
