using SistemaVentas.Web.Interfaces;   // Para ver las IInterfaces
using SistemaVentas.Web.Repositorios; // Para ver las clases Repository
using SistemaVentas.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. OBTENER CADENA DE CONEXIÓN (del JSON)
// La necesitamos aquí para pasársela a los repositorios
var cadenaConexion = builder.Configuration.GetConnectionString("CadenaTienda")!.ToString();//Convierte un "quizás sea texto" en un "seguro es texto", y si no lo es, detiene el programa al instante para avisarte.

// 2. REGISTRAR LA CADENA COMO SINGLETON (Requisito del PDF)
builder.Services.AddSingleton<string>(cadenaConexion);//Comodidad para que tus Repositorios reciban la conexión "mágicamente" sin tener que escribir new Repository(cadena) nunca más.

// 3. SERVICIOS DE SESIÓN Y CONTEXTO (Requerido por el PDF)
builder.Services.AddHttpContextAccessor(); // Permite acceder a la sesión desde las Vistas/Clases
builder.Services.AddDistributedMemoryCache(); // Necesario para guardar la sesión en RAM
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // La sesión muere tras 30 min de inactividad
    options.Cookie.HttpOnly = true; // Seguridad: JS no puede leer la cookie
    options.Cookie.IsEssential = true;
});

// 4. REGISTRO DE INYECCIÓN DE DEPENDENCIAS (DI)
builder.Services.AddControllersWithViews();

// A. Repositorios (Ahora es más limpio, sin la flecha =>)
// Como el repositorio pide un 'string' en su constructor, DI le dará el Singleton que acabamos de registrar.
//    Esto dice: "Cuando alguien pida IProductoRepository, dale un nuevo ProductoRepository usando esta cadena".
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IPresupuestoRepository, PresupuestoRepository>();
builder.Services.AddScoped<IUserRepository, UsuarioRepository>();

// B. Servicios de Autenticación

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

var app = builder.Build();

// 5. PIPELINE HTTP (El orden importa mucho)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting(); // Primero enrutamiento

app.UseSession(); // <--- ¡MUY IMPORTANTE! Antes de Authorization

app.UseAuthorization(); // Autorización al final

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
