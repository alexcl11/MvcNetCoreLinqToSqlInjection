using MvcNetCoreLinqToSqlInjection.Models;
using MvcNetCoreLinqToSqlInjection.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Nota, los repos suelen ir con Transient
builder.Services.AddTransient<RepositoryDoctoresSQLServer>();

Deportivo car = new Deportivo();
car.Marca = "BUGATTI";
car.Modelo = "CHIRON";
car.Imagen = "bugatti.webp";
car.Velocidad = 0;
car.VelocidadMaxima = 400;
builder.Services.AddSingleton<ICoche, Deportivo>(x => car);


//Resolvemos el Servicio Coche para la inyeccion
//builder.Services.AddTransient<Coche>();
//builder.Services.AddSingleton<Coche>();
//builder.Services.AddSingleton<ICoche, Coche>();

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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
