using AuthClient;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

string backendURL = builder.Configuration["BackendUrl"] ?? "";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(backendURL) });

string authProvider = builder.Configuration["AuthenticationProvider"] ?? "LocalAuth";
if (authProvider == "OIDC")
{
  string oidcProvider = builder.Configuration["OIDCProvider"] ?? "";
  IConfigurationSection oidcSettings = builder.Configuration.GetSection($"OIDCsettings:{oidcProvider}");
  string Authority = oidcSettings["Authority"] ?? "";
  string clientId = oidcSettings["ClientId"] ?? "";

  if (oidcProvider == "EntraID")
    builder.Services.AddOidcAuthentication(options =>
    {
      string tenantId = oidcSettings["TenantId"] ?? "";

      options.ProviderOptions.Authority = $"{Authority}{tenantId}/v2.0";
      options.ProviderOptions.ClientId = clientId;
      options.ProviderOptions.RedirectUri = oidcSettings["RedirectUri"] ?? "";
      options.ProviderOptions.ResponseType = oidcSettings["ResponseType"] ?? "";
      options.ProviderOptions.DefaultScopes.Add("User.Read");
      options.ProviderOptions.DefaultScopes.Add("openid");
      options.ProviderOptions.DefaultScopes.Add("profile");
      options.ProviderOptions.DefaultScopes.Add("email");
      options.ProviderOptions.DefaultScopes.Add("offline_access");
    });
  else if (oidcProvider == "Keycloak")
  {
    string Realm = oidcSettings["Realm"] ?? "";
    builder.Services.AddOidcAuthentication(options =>
      {
        options.ProviderOptions.Authority = $"{Authority}{Realm}";
        options.ProviderOptions.ClientId = clientId;
        options.ProviderOptions.RedirectUri = oidcSettings["RedirectUri"] ?? "";
        options.ProviderOptions.ResponseType = oidcSettings["ResponseType"] ?? "";
        options.ProviderOptions.DefaultScopes.Clear();
        options.ProviderOptions.DefaultScopes.Add("openid");
        options.ProviderOptions.DefaultScopes.Add("profile");
        options.ProviderOptions.DefaultScopes.Add("email");
      });
  }
  else
    throw new InvalidOperationException(
        $"Unsupported OIDC provider: {oidcProvider}");
}

await builder.Build().RunAsync();
