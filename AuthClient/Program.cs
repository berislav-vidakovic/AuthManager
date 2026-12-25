using AuthClient;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7220") });

builder.Services.AddOidcAuthentication(options =>
{
  string tenantId = "14da2567-8ec5-4353-8a75-c80c9f70421d";
  string clientId = "c061e9de-34af-409d-8ff1-1a6ef8e9071a";

  options.ProviderOptions.Authority = $"https://login.microsoftonline.com/{tenantId}/v2.0";
  options.ProviderOptions.ClientId = clientId;
  options.ProviderOptions.RedirectUri = "https://localhost:7091/authentication/login-callback";
  options.ProviderOptions.ResponseType = "code";
  options.ProviderOptions.DefaultScopes.Add("User.Read");
  options.ProviderOptions.DefaultScopes.Add("openid");
  options.ProviderOptions.DefaultScopes.Add("profile");
  options.ProviderOptions.DefaultScopes.Add("email");
  options.ProviderOptions.DefaultScopes.Add("offline_access");
});

await builder.Build().RunAsync();
