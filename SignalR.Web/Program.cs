using SignalR.Logica;
using SignalR.Web.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configurar SignalR
builder.Services.AddSignalR();

// Inyección de dependencias - Servicios de lógica de negocio
builder.Services.AddSingleton<IChatLogica, ChatLogica>();

// Configurar autenticación de sesión simple
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Habilitar sesiones
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

// Configurar rutas de controladores
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Bienvenido}/{id?}")
    .WithStaticAssets();

// Configurar hub de SignalR
app.MapHub<ChatHub>("/chatHub");

app.Run();
