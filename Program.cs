using CetStudentBook.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CetStudentBook.Models;
namespace CetStudentBook
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
           builder.Services.AddDbContext<ApplicationDbContext>(options =>
               options.UseSqlite("Data Source=books.db"));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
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
            app.MapRazorPages()
               .WithStaticAssets();
            
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<CetStudentBook.Data.ApplicationDbContext>();
                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(
                        new Category { Name = "Roman" }, new Category { Name = "Yazılım" },
                        new Category { Name = "Bilim Kurgu" }, new Category { Name = "Tarih" },
                        new Category { Name = "Aşk" }, new Category { Name = "Fantastik" },
                        new Category { Name = "Çocuk ve Gençlik" }, new Category { Name = "Hobi" },
                        new Category { Name = "Polisiye" }, new Category { Name = "Dünya Klasikleri" },
                        new Category { Name = "Öykü" }, new Category { Name = "Masal" },
                        new Category { Name = "Biyografi" }, new Category { Name = "Kişisel Gelişim" }
                    );
                    context.SaveChanges();
                }
            }
            
            app.Run();
        }
    }
}
