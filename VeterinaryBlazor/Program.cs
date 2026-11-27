using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using VeterinaryBlazor;
using VeterinaryBlazor.ApiRequest;
using VeterinaryBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5080/")
});

builder.Services.AddScoped<ApiRequest>();
builder.Services.AddScoped<CurrentUser>();

await builder.Build().RunAsync();
