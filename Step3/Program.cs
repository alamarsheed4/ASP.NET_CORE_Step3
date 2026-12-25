
using Step3.Interfaces;
using Step3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer(); // desc endpoints

builder.Services.AddControllers();

builder.Services.AddTransient<IEmployeeService, EmployeeService>();

var app = builder.Build();


app.MapControllers();

app.Run();