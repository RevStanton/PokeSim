using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PokeSim;
using PokeSim.Models;
using PokeSim.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register PokeSim services
builder.Services.AddSingleton<DataService>();
builder.Services.AddSingleton<BattleEngine>();
builder.Services.AddScoped<BattleService>();

await builder.Build().RunAsync();
