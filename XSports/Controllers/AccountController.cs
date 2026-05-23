using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using XSports.Data;
using XSports.Models;

namespace XSports.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == model.Email && u.Senha == model.Senha);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal,
                new AuthenticationProperties
                {
                    IsPersistent = model.LembrarMe
                });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult GoToProfile()
        {
            var token = Guid.NewGuid().ToString("N");
            HttpContext.Session.SetString("ProfileAccessToken", token);
            return RedirectToAction("Profile", new { accessToken = token });
        }

        [HttpGet]
        public IActionResult Profile()
        {
            if (!CanAccessProfile())
                return RedirectToAction("Index", "Home");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userId, out var id))
                return RedirectToAction("Login");

            var usuario = _context.Usuarios.Find(id);
            if (usuario == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(ProfileViewModel model)
        {
            if (!CanAccessProfile())
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return View(model);

            var usuario = _context.Usuarios.Find(model.IdUsuario);
            if (usuario == null)
                return NotFound();

            usuario.Email = model.Email;

            if (!string.IsNullOrWhiteSpace(model.NovaSenha))
            {
                usuario.Senha = model.NovaSenha;
            }

            _context.SaveChanges();

            TempData["ProfileMessage"] = "Dados atualizados com sucesso.";
            return RedirectToAction("Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("ProfileAccessAllowed");
            HttpContext.Session.Remove("ProfileAccessToken");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        private bool CanAccessProfile()
        {
            var accessToken = Request.Query["accessToken"].ToString();
            var expectedToken = HttpContext.Session.GetString("ProfileAccessToken");

            if (!string.IsNullOrEmpty(accessToken) && !string.IsNullOrEmpty(expectedToken) && accessToken == expectedToken)
            {
                HttpContext.Session.SetString("ProfileAccessAllowed", "true");
                HttpContext.Session.Remove("ProfileAccessToken");
                return true;
            }

            if (HttpContext.Session.GetString("ProfileAccessAllowed") == "true")
            {
                var referer = Request.Headers["Referer"].ToString();
                if (!string.IsNullOrEmpty(referer) && referer.Contains("/Account/Profile"))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
