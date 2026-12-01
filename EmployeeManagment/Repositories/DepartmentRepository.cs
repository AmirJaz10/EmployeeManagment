using EmployeeManagement.Api.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Repositories;

public class DepartmentRepository(EmployeeDbContext db) : IDepartmentRepository
{
    public async Task<IEnumerable<Department>> GetDepartments() => await db.Departments.AsNoTracking().OrderBy(d => d.DepartmentId).ToListAsync();
    public Task<Department?> GetDepartment(int id) => db.Departments.AsNoTracking().FirstOrDefaultAsync(d => d.DepartmentId == id);
}
