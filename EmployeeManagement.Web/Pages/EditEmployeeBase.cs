using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages;

public class EditEmployeeBase : ComponentBase
{
    [Inject] public IEmployeeService EmployeeService { get; set; } = default!;
    [Inject] public IDepartmentService DepartmentService { get; set; } = default!;
    public Employee Employee { get; set; } = new();
    public List<Department> Departments { get; set; } = [];
    public string DepartmentId { get; set; } = string.Empty;
    [Parameter] public string? Id { get; set; }
    public bool Saved { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Employee = await EmployeeService.GetEmployee(int.Parse(Id ?? "1"));
        Departments = (await DepartmentService.GetDepartments()).ToList();
        DepartmentId = Employee.Department.DepartmentId.ToString();
    }

    protected async Task Save()
    {
        Employee.Department = Departments.Single(d => d.DepartmentId.ToString() == DepartmentId);
        await EmployeeService.UpdateEmployee(Employee);
        Saved = true;
    }
}
