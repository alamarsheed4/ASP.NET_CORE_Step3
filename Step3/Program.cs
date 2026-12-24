
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer(); // desc endpoints

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();