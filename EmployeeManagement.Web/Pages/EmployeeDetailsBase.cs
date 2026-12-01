using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagement.Web.Pages;

public class EmployeeDetailsBase : ComponentBase
{
    public Employee? Employee { get; set; } = new();
    [Inject] public IEmployeeService EmployeeService { get; set; } = default!;
    [Inject] public NavigationManager Navigation { get; set; } = default!;
    [Parameter] public string? Id { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Id ??= "1";
        Employee = await EmployeeService.GetEmployee(int.Parse(Id));
    }

    protected async Task Delete()
    {
        if (Employee is null) return;
        await EmployeeService.DeleteEmployee(Employee.EmployeeId);
        Navigation.NavigateTo("/EmployeeList");
    }
}
