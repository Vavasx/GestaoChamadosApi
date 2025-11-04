using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// --- Início do Bloco de Autenticação por Cookie ---
// (Isto configura o 'O Quê')
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; // Página de login
        options.LogoutPath = "/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
// --- Fim do Bloco de Autenticação por Cookie ---

builder.Services.AddRazorPages();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles(); // Importante: Arquivos (CSS/JS) vêm antes da segurança



app.UseRouting(); //  Descobre qual página o usuário quer (ex: "/MeusChamados")

app.UseAuthentication(); //  Verifica o cookie e descobre "quem" é o usuário.
app.UseAuthorization();  // Verifica se "quem" pode acessar a "página".

// --- FIM DA ORDEM CORRETA ---

app.MapRazorPages(); // 4. Executa a página.

app.Run();