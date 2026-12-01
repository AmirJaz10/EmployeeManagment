using EmployeeManagement.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Web.Services;

public class DepartmentService(HttpClient httpClient) : IDepartmentService
{
    public async Task<IEnumerable<Department>> GetDepartments() => await httpClient.GetFromJsonAsync<Department[]>("api/departments") ?? [];
    public Task<Department> GetDepartment(int id) => httpClient.GetFromJsonAsync<Department>($"api/departments/{id}")!;
}
