using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PruebaCodex.AuthApi.Models;
using PruebaCodex.AuthApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<InMemoryUserStore>();
builder.Services.AddSingleton<JwtTokenService>();

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer no está configurado.");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience no está configurado.");
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no está configurado.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/auth/register", (RegisterRequest request, InMemoryUserStore users) =>
{
    if (!ValidationHelper.TryValidate(request, out var errors))
    {
        return Results.ValidationProblem(errors);
    }

    var created = users.TryCreateUser(request.Email, request.Password, out var user);

    if (!created || user is null)
    {
        return Results.Conflict(new { message = "El correo ya está registrado." });
    }

    return Results.Created($"/users/{user.Id}", new { user.Id, user.Email });
});

app.MapPost("/auth/login", (LoginRequest request, InMemoryUserStore users, JwtTokenService tokenService) =>
{
    if (!ValidationHelper.TryValidate(request, out var errors))
    {
        return Results.ValidationProblem(errors);
    }

    var user = users.FindByEmail(request.Email);
    if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
    {
        return Results.Unauthorized();
    }

    var token = tokenService.CreateToken(user);
    return Results.Ok(new { accessToken = token, tokenType = "Bearer" });
});

app.MapGet("/auth/me", (System.Security.Claims.ClaimsPrincipal principal) =>
{
    var email = principal.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value;
    return Results.Ok(new { email });
}).RequireAuthorization();

app.Run();
