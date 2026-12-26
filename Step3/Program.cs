
using Step3.Interfaces;
using Step3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer(); // desc endpoints

builder.Services.AddControllers();

builder.Services.AddSingleton<ISingletonCoffee, CoffeeShopService>();
builder.Services.AddScoped<IScopeCoffee, CoffeeShopService>();
builder.Services.AddTransient<ITransientCoffee, CoffeeShopService>();

var app = builder.Build();


app.MapControllers();

app.Run();