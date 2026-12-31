using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

string tenantId = "14da2567-8ec5-4353-8a75-c80c9f70421d";
string clientId = "c061e9de-34af-409d-8ff1-1a6ef8e9071a";
string entraAuthority = $"https://login.microsoftonline.com/{tenantId}/v2.0";

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
  options.AddPolicy("AuthClientCors", policy =>
  {
    policy
        .WithOrigins("https://localhost:7091")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
  });
});

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {

      options.Authority = entraAuthority;
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuer = true,
        ValidIssuer = entraAuthority,
        ValidateAudience = true,
        ValidAudience = clientId,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
      };

      options.Events = new JwtBearerEvents
      {
        OnMessageReceived = ctx =>
        {
          if (ctx.Request.Cookies.TryGetValue("X-Access-Token", out var token))
            ctx.Token = token;
          Console.WriteLine("AuthMiddleware Done");
          return Task.CompletedTask;
        }
      };
    });

builder.Services.AddAuthorization();



var app = builder.Build();


if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AuthClientCors");
app.UseAuthentication();
app.UseAuthorization();


var summaries = new[] 
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
  Console.WriteLine("GET request received on /weatherforecast endpoint...");
  var forecast = Enumerable.Range(1, 5).Select(index =>
      new WeatherForecast
      (
          DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
          Random.Shared.Next(-20, 55),
          summaries[Random.Shared.Next(summaries.Length)]
      ))
      .ToArray();
  return forecast;
})
.WithName("GetWeatherForecast");



app.MapPost("/api/Login/ValidateIDToken", async (HttpContext http, ValidateIdTokenRequest request) =>
{
  string idToken = request.IdToken;
  if (string.IsNullOrWhiteSpace(idToken))
  {
    return Results.BadRequest(new { success = false, message = "idToken is required" });
  }

  var discovery = $"{entraAuthority}/.well-known/openid-configuration";
  var configManager = new ConfigurationManager<OpenIdConnectConfiguration>(
      discovery,
      new OpenIdConnectConfigurationRetriever());
  var oidcConfig = await configManager.GetConfigurationAsync(CancellationToken.None);
  var signingKeys = oidcConfig.SigningKeys;

  var validationParameters = new TokenValidationParameters
  {
    ValidateIssuer = true,
    ValidIssuer = entraAuthority,

    ValidateAudience = true,
    ValidAudience = clientId,

    ValidateLifetime = true,
    ClockSkew = TimeSpan.FromMinutes(2),

    ValidateIssuerSigningKey = true,
    IssuerSigningKeys = signingKeys
  };

  try
  {
    var handler = new JwtSecurityTokenHandler();
    handler.ValidateToken(request.IdToken, validationParameters, out var validatedToken);
    http.Response.Cookies.Append(
      "X-Access-Token",
      request.IdToken,
      new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.None,
        Expires = DateTimeOffset.UtcNow.AddMinutes(30)
      });

    return Results.Ok(new { success = true, tokenLength = request.IdToken.Length });
  }
  catch (SecurityTokenException ex)
  {
    return Results.Unauthorized();
  }
  catch (Exception ex)
  {
    return Results.Problem("Token validation error");
  }
});



app.MapPost("/api/Login/LoginWithOIDC", (HttpContext http) =>
{
  var sub = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // sub claim = NameIdentifier
  var email = http.User.FindFirst(ClaimTypes.Email)?.Value;

  return Results.Ok(new
  {
    success = true,
    sub,
    email
  });
}).RequireAuthorization();


app.MapGet("/api/Ping", (HttpContext http) =>
{
  return Results.Ok(new
  {
    success = true
  });
}).RequireAuthorization();




app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
  public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public record ValidateIdTokenRequest(string IdToken);

