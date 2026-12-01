using EmployeeManagement.Models;
using System.Net.Http.Json;

namespace EmployeeManagement.Web.Services;

public class EmployeeService(HttpClient httpClient) : IEmployeeService
{
    public async Task<IEnumerable<Employee>> GetEmployees() => await httpClient.GetFromJsonAsync<Employee[]>("api/employees") ?? [];
    public Task<Employee> GetEmployee(int id) => httpClient.GetFromJsonAsync<Employee>($"api/employees/{id}")!;
    public async Task UpdateEmployee(Employee employee)
    {
        var response = await httpClient.PutAsJsonAsync($"api/employees/{employee.EmployeeId}", employee);
        response.EnsureSuccessStatusCode();
    }
    public async Task DeleteEmployee(int id)
    {
        var response = await httpClient.DeleteAsync($"api/employees/{id}");
        response.EnsureSuccessStatusCode();
    }
}
