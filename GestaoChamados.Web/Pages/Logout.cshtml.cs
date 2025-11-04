using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization; // Importante!

namespace GestaoChamados.Web.Pages
{
    [Authorize] // 1. Garante que SÓ usuários logados podem tentar deslogar.
    public class LogoutModel : PageModel
    {
        // 2. Se alguém tentar acessar /Logout via GET (digitando na URL),
        // apenas o mandamos de volta para a Home.
        public IActionResult OnGet()
        {
            return RedirectToPage("/Index");
        }

        // 3. Este é o método que o nosso botão no menu vai chamar.
        public async Task<IActionResult> OnPostAsync()
        {
            // A "mágica" do logout: apaga o cookie de autenticação.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Manda o usuário (agora deslogado) de volta para a Home.
            return RedirectToPage("/Index");
        }
    }
}