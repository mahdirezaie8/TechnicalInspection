using App.Domain.AppServices;
using App.Domain.Core.Contact.IAppServices;
using App.Domain.Core.Contact.IServices;
using App.Domain.Core.Data;
using App.Domain.Services;
using App.Infra.DA.Repositories;
using App.Infra.Db.ApDb;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(@"Server=mahdire82\SQLEXPRESS; Initial Catalog = TechnicalInspection; Integrated Security = True; Trust Server Certificate=True");
});

builder.Services.AddScoped<ICarModelRepository,CarModelRepository>();
builder.Services.AddScoped<ICarModelService, CarModelService>();
builder.Services.AddScoped<ICarModelAppService, CarModelAppService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserAppService, UserAppService>();
builder.Services.AddScoped<IRequestRepository, RequestRepository>();
builder.Services.AddScoped<IRequestService, RequestService>();
builder.Services.AddScoped<IRequestAppService, RequestAppService>();
builder.Services.AddScoped<IOldCarRequestRepository, OldCarRequestRepository>();
builder.Services.AddScoped<IOldCarRequestService, OldCarRequestService>();
builder.Services.AddScoped<IOldCarRequestAppService, OldCarRequestAppService>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<ICarAppService, CarAppService>();
builder.Services.AddScoped<IOperatoreRepository, OperatoreRepository>();
builder.Services.AddScoped<IOperatoreService, OperatoreService>();
builder.Services.AddScoped<IOperatoreAppService, OperatoreAppService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
