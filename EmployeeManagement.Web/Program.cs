using EmployeeManagement.Web;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Remplacer le port par celui indiqué au démarrage du projet EmployeeManagement.Api.
var apiBaseAddress = new Uri("https://localhost:7290/");
builder.Services.AddHttpClient<IEmployeeService, EmployeeService>(client => client.BaseAddress = apiBaseAddress);
builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(client => client.BaseAddress = apiBaseAddress);

await builder.Build().RunAsync();
