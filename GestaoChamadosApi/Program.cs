using Microsoft.EntityFrameworkCore;
using GestaoChamadosApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- Início do Bloco de Conexão com Banco ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ProjetoContext>(options =>
    options.UseSqlServer(connectionString));
// --- Fim do Bloco de Conexão com Banco ---

// --- Início do Bloco de Autenticação JWT ---
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
// --- Fim do Bloco de Autenticação JWT ---

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
}); 

builder.Services.AddEndpointsApiExplorer();

// --- Início do Bloco de Configuração do Swagger para JWT ---
builder.Services.AddSwaggerGen(options =>
{
    // 1. Define as configurações de segurança (o cadeado do Swagger)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Faça login no /api/auth/login e cole o token aqui: 'Bearer {seu-token}'"
    });

    // 2. Diz ao Swagger para aplicar essa segurança a todos os endpoints
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
// --- Fim do Bloco de Configuração do Swagger para JWT ---
// builder.Services.AddSwaggerGen(); // <-- REMOVIDA (Esta linha estava sobrescrevendo a configuração acima)

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// A ordem é importante: 1º Autenticação, 2º Autorização
app.UseAuthentication();
app.UseAuthorization();
// app.UseAuthorization(); // <-- REMOVIDA (Esta linha era duplicada)

app.MapControllers();

app.Run();