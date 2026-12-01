using EmployeeManagement.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController(IDepartmentRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetDepartments() => Ok(await repository.GetDepartments());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDepartment(int id)
    {
        var department = await repository.GetDepartment(id);
        return department is null ? NotFound() : Ok(department);
    }
}
