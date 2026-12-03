using Assignment21.Middleware;

namespace Assignment21
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddControllers(); //with api 
            //builder.Services.AddMvc(); //without views 
            //builder.Services.AddMvcCore(); // add everything (heavy)
            //builder.Services.AddRazorPages(); // for razor pages

            var app = builder.Build();

            #region Done
            //app.Use(
            //        async (context , next) => 
            //        {
            //            Console.WriteLine("Welcome");
            //            await next.Invoke(context);
            //            Console.WriteLine("Bye");
            //        }
            //    );

            //app.UseMiddleware(typeof(RequestTimingMiddleware));
            //app.UseMiddleware<RequestTimingMiddleware>();
            //app.Map("/ahmed", )
            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            //app.UseAuthentication(); // ask who are you ?
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
