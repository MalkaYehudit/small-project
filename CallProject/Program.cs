using CallProject.Models;
using CallProject.Repositories;
using CallProject.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IJsonRepository<Restaurant>>(new JsonRepository<Restaurant>("Data/customer.json"));
builder.Services.AddSingleton<IJsonRepository<Call>>(new JsonRepository<Call>("Data/calls.json"));
builder.Services.AddSingleton<CallService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Call}/{action=Index}/{id?}");

app.Run();
