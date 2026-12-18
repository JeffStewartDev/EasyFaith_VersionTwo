using EasyFaith_Bootstrap.Components.Service;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace EasyFaith_Bootstrap
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            builder.Services.AddSingleton<ReligiousTextTypeService>();
            builder.Services.AddSingleton<ReligiousTextCategoryService>();
            builder.Services.AddSingleton<ReligiousTextVersionService>();
            builder.Services.AddSingleton<ReligiousTextLanguageService>();
            builder.Services.AddSingleton<ReligiousTextBookService>();
            builder.Services.AddSingleton<ReligiousTextBookChapterService>();
            builder.Services.AddSingleton<ReligiousTextBookChapterVerseService>();
            builder.Services.AddSingleton<ReligiousTextVersionLanguageBookService>();


            await builder.Build().RunAsync();
        }
    }
}
