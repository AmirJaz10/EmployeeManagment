using EmployeeManagement.Api.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Repositories;

public class EmployeeRepository(EmployeeDbContext db) : IEmployeeRepository
{
    public async Task<IEnumerable<Employee>> GetEmployees() => await db.Employees.Include(e => e.Department).AsNoTracking().OrderBy(e => e.EmployeeId).ToListAsync();
    public Task<Employee?> GetEmployee(int employeeId) => db.Employees.Include(e => e.Department).AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

    public async Task<bool> UpdateEmployee(Employee employee)
    {
        var current = await db.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId);
        var department = await db.Departments.FindAsync(employee.Department.DepartmentId);
        if (current is null || department is null) return false;
        current.FirstName = employee.FirstName;
        current.LastName = employee.LastName;
        current.Email = employee.Email;
        current.Department = department;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteEmployee(int employeeId)
    {
        var employee = await db.Employees.FindAsync(employeeId);
        if (employee is null) return false;
        db.Employees.Remove(employee);
        await db.SaveChangesAsync();
        return true;
    }
}
