using Acapulco.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Acapulco
{
    public class Startup
    {
        // El constructor recibe la "Configuration" (o sea, todo lo que está en appsettings.json)
        // La guardamos en una propiedad para poder usarla más adelante (por ejemplo, cuando conectemos la base de datos)
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        // Acá se "registran" los servicios que la aplicación va a poder usar en cualquier parte del código
        // Por ahora solo tiene MVC (controladores + vistas). Más adelante acá vamos a sumar Entity Framework, Identity, etc.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            services.AddDbContext<AcapulcoDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("AcapulcoConnection")));

            services.AddIdentity<IdentityUser, IdentityRole>()
                .AddEntityFrameworkStores<AcapulcoDbContext>();
        }

        // Acá se arma el "pipeline": el orden en que la app procesa cada pedido que llega (una petición HTTP)
        // El orden importa: por ejemplo, primero hay que redirigir a HTTPS, después servir archivos estáticos, etc.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (!env.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();// 1) ¿vino por conexión segura? si no, la redirige
            app.UseStaticFiles();// 2) ¿pide un archivo (imagen, css)? se lo da

            app.UseRouting();// 3) ¿a qué Controller y método va esta dirección?

            app.UseAuthentication();// 4) ¿quién sos? (revisa la sesión iniciada)

            app.UseAuthorization();// 5) ¿tenés permiso para entrar acá?

            app.UseEndpoints(endpoints =>// 6) ejecuta el Controller
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Productos}/{action=Index}/{id?}");
            });
        }
    }
}