using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechStore.Models;

namespace TechStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<AplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AdminController(UserManager<AplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        // LISTAR VENDEDORES
        public async Task<IActionResult> ListaVendedores()
        {
            var vendedores = await userManager.GetUsersInRoleAsync("Vendedor");
            return View(vendedores);
        }

        // GET CREAR VENDEDOR
        public IActionResult CrearVendedor() => View();

        // POST CREAR VENDEDOR
        [HttpPost]
        public async Task<IActionResult> CrearVendedor(RegistroDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = new AplicationUser
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Correo,
                UserName = dto.Correo,
                Direccion = dto.Direccion,
                PhoneNumber = dto.NumeroTel,
                FechaIngreso = DateTime.Now
            };

            var result = await userManager.CreateAsync(user, dto.Contraseña);

            if (result.Succeeded)
            {
                if (!await roleManager.RoleExistsAsync("Vendedor"))
                    await roleManager.CreateAsync(new IdentityRole("Vendedor"));

                await userManager.AddToRoleAsync(user, "Vendedor");

                TempData["Success"] = "Vendedor creado correctamente";
                return RedirectToAction("ListaVendedores");
            }

            foreach (var e in result.Errors)
                ModelState.AddModelError("", e.Description);

            return View(dto);
        }

        // ELIMINAR VENDEDOR
        public async Task<IActionResult> Eliminar(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user != null)
                await userManager.DeleteAsync(user);

            TempData["Success"] = "Vendedor eliminado correctamente";
            return RedirectToAction("ListaVendedores");
        }

    }
}
