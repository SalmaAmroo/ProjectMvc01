namespace ProjectMvc01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.
            builder.Services.AddControllersWithViews(); // Adding MVC Service
            var app = builder.Build();
            // After builder we create Routing Middleware
            /// Minimal API Routing 
            //app.MapGet("/" , ()=> "Hello World");
            //app.MapGet("/login", () => " you are signed in");
            // we can also put delegate as method 
            
            // Configure Middle Ware that acsses to server return static file
            app.UseStaticFiles();
            /// MVC Routing 
            app.MapControllerRoute(
                name: "default",
                // we must turn from static Segment to Variable segment
                pattern: "{controller=Home}/{action=Index}/{id?}" // we can also set default values here and put constraints
            );

            app.Run();
        }
    }
}
