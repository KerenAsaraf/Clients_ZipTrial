using Clients.Blazor.Components;
using Clients.Blazor.Services;

namespace Clients.Blazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddHttpClient();

            builder.Services.AddSingleton<ClientService>();
            builder.Services.AddSingleton<CityService>();
            builder.Services.AddSingleton<ProductService>();
            builder.Services.AddSingleton<CompanyService>();
            builder.Services.AddSingleton<CategoryService>();
            builder.Services.AddSingleton<FileService>();
            
            builder.Services.AddSingleton<OrderService>();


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
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
