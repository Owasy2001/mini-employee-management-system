using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using RazorPagesTutorial;
using RazorPagesTutorial.Services;
using System;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddDbContextPool<AppDbContex>(options =>

	options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDBConnection")));

// Add services to the container.
builder.Services.AddRazorPages();
//builder.Services.AddSingleton<IEmployyyeeRepository, MockEmployeeRepository>();
//For sql server part 44 the differecse between Singleton and Scoped
builder.Services.AddScoped<IEmployyyeeRepository, SQLEmployeeRepository>();
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    //if i give it false the the message is show   upper case and lowercase in details page
    options.LowercaseQueryStrings = true;
    options.AppendTrailingSlash = true;
    options.ConstraintMap.Add("even",typeof(EvenConstraint));
});

var app = builder.Build();




// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
