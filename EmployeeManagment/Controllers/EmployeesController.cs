using EmployeeManagement.Api.Repositories;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IEmployeeRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetEmployees() => Ok(await repository.GetEmployees());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = await repository.GetEmployee(id);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEmployee(int id, Employee employee)
    {
        if (id != employee.EmployeeId) return BadRequest();
        return await repository.UpdateEmployee(employee) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEmployee(int id) => await repository.DeleteEmployee(id) ? NoContent() : NotFound();
}
