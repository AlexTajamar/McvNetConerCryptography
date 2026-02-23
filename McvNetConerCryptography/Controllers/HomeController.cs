using System.Diagnostics;
using McvNetConerCryptography.Data;
using McvNetConerCryptography.Models;
using Microsoft.AspNetCore.Mvc;

namespace McvNetConerCryptography.Controllers
{
    public class HomeController(Repositories.RepositoryUsuarios repoUsuarios) : Controller
    {
        private readonly Repositories.RepositoryUsuarios repoUsuarios = repoUsuarios;

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string nombre, string email, string imagen, string password)
        {
            await this.repoUsuarios.RegisterUserAsync(nombre, email, imagen, password);
            ViewData["MENSAJE"] = "USUARIO REGISTRADO CORRECTAMENTE";
            return View();
        }

        public async Task<IActionResult> LogIn(string email, string password)
        {
            Usuario user = await this.repoUsuarios.LogInUserAsync(email, password);
            if (user != null)
            {
                ViewData["MENSAJE"] = "USUARIO LOGUEADO CORRECTAMENTE";
                return View(user);
            }
            else
            {
                ViewData["MENSAJE"] = "USUARIO O CONTRASEÑA INCORRECTOS";
                return View(user);
            }
        }
    }
}

