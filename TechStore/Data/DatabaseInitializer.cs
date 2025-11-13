using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using TechStore.Models;

namespace TechStore.Data
{
    public class DatabaseInitializer
    {
        public static async Task SeedDataAsync(UserManager<AplicationUser>? userManager,
        RoleManager<IdentityRole>? roleManager)
        {
            //REVISAR SI EXISTE EL ROL ADMIN, SI NO EXISTE CREARLO
            if (roleManager == null || userManager == null)
            {
                Console.WriteLine("UserManager or RoleManager is null");
            }

            var role = await roleManager!.RoleExistsAsync("Admin");
            if (!role)
            {
                Console.WriteLine("Rol admin no esta definido, será creado");
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            //REVISAR SI EXISTE EL ROL VENDEDOR, SI NO EXISTE CREARLO
            if (roleManager == null || userManager == null)
            {
                Console.WriteLine("UserManager or RoleManager is null");
            }

            role = await roleManager!.RoleExistsAsync("Vendedor");
            if (!role)
            {
                Console.WriteLine("Rol Vendedor no esta definido, será creado");
                await roleManager.CreateAsync(new IdentityRole("Vendedor"));
            }

            //REVISAR SI EXISTE EL ROL CLIENTE, SI NO EXISTE CREARLO
            if (roleManager == null || userManager == null)
            {
                Console.WriteLine("UserManager or RoleManager is null");
            }

            role = await roleManager!.RoleExistsAsync("Cliente");
            if (!role)
            {
                Console.WriteLine("Rol cliente no esta definido, será creado");
                await roleManager.CreateAsync(new IdentityRole("Cliente"));
            }

            var adminUser = await userManager!.GetUsersInRoleAsync("Admin");
            if (adminUser.Any())
            {
                Console.WriteLine("Usuario admin ya existe");
                return;
            }

            var user = new AplicationUser
            {
                Nombre = "Admin",
                Apellido = "Last Name",
                UserName = "UserAdmin",
                Email = "admin123@admin.com",
                FechaIngreso = DateTime.Now,
            };
            string InitialPassword = "Admin123";

            var result = await userManager.CreateAsync(user, InitialPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Admin");
                Console.WriteLine("Usuario admin creado exitosamente");
                Console.WriteLine("Email: " + user.Email);
                Console.WriteLine("Password: " + InitialPassword);
            }
        }
    }
}