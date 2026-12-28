using BL_UIStudio.Client.Services;
using BL_UIStudio.Shared.Interfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IRazorCodeGenerator, ClientRazorCodeGenerator>();
builder.Services.AddScoped<StudioStateService>();
builder.Services.AddScoped<ILivePreviewClient, ClientLivePreviewClient>();

await builder.Build().RunAsync();
