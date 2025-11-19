using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechStore.Models;

namespace TechStore.Controllers
{
    public class CuentaController : Controller
    {
        private readonly UserManager<AplicationUser> userManager;
        private readonly SignInManager<AplicationUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public CuentaController(
            UserManager<AplicationUser> userManager,
            SignInManager<AplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }

        public IActionResult Registro() => View();

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroDto registroDto)
        {
            if (!ModelState.IsValid)
                return View(registroDto);

            // Verificar si ya existe ese correo
            var existingUser = await userManager.FindByEmailAsync(registroDto.Correo);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "El correo ya está registrado.");
                return View(registroDto);
            }

            var user = new AplicationUser
            {
                Nombre = registroDto.Nombre,
                Apellido = registroDto.Apellido,
                Email = registroDto.Correo,
                UserName = registroDto.Correo,
                PhoneNumber = registroDto.NumeroTel,
                Direccion = registroDto.Direccion,
                FechaIngreso = DateTime.Now
            };

            var result = await userManager.CreateAsync(user, registroDto.Contraseña);

            if (result.Succeeded)
            {
                await CrearRolesSiNoExisten();

                // 🔥 ASIGNACIÓN REAL DEL ROL SEGÚN EL CÓDIGO OPCIONAL
                if (!string.IsNullOrWhiteSpace(registroDto.CodigoAdmin) && registroDto.CodigoAdmin == "3101")
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
                else
                {
                    await userManager.AddToRoleAsync(user, "Usuario");
                }

                await signInManager.SignInAsync(user, false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var err in result.Errors)
                ModelState.AddModelError("", err.Description);

            return View(registroDto);
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return View(loginDto);

            var result = await signInManager.PasswordSignInAsync(
                loginDto.CorreoElectronico,
                loginDto.Contraseña,
                loginDto.Recordarme,
                false
            );

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            ViewBag.ErrorMessage = "Correo o contraseña incorrectos.";

            return View(loginDto);
        }

        public async Task<IActionResult> CerrarSesion()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var dto = new PerfilDto
            {
                Nombre = user.Nombre!,
                Apellido = user.Apellido!,
                Correo = user.Email!,
                NumeroTel = user.PhoneNumber,
                Direccion = user.Direccion!
            };

            return View(dto);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Perfil(PerfilDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Datos inválidos.";
                return View(dto);
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            user.Nombre = dto.Nombre;
            user.Apellido = dto.Apellido;
            user.Email = dto.Correo;
            user.UserName = dto.Correo;
            user.PhoneNumber = dto.NumeroTel;
            user.Direccion = dto.Direccion;

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                ViewBag.ErrorMessage = result.Errors.First().Description;
            else
                ViewBag.SuccessMessage = "Perfil actualizado correctamente.";

            return View(dto);
        }

        [Authorize]
        public IActionResult Contraseña() => View();

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Contraseña(ContraseñaDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var result = await userManager.ChangePasswordAsync(
                user,
                dto.ContraseñaActual,
                dto.ContraseñaNueva
            );

            if (!result.Succeeded)
                ViewBag.ErrorMessage = result.Errors.First().Description;
            else
                ViewBag.SuccessMessage = "Contraseña actualizada.";

            return View();
        }

        private async Task CrearRolesSiNoExisten()
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Usuario"))
                await roleManager.CreateAsync(new IdentityRole("Usuario"));
        }
    }
}
