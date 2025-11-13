using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechStore.Data;
using TechStore.Models;

namespace TechStore.Controllers
{
    public class CuentaController : Controller
    {
        private readonly UserManager<AplicationUser> userManager;
        private readonly SignInManager<AplicationUser> signInManager;

        public CuentaController(UserManager<AplicationUser> userManager,
            SignInManager<AplicationUser>signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        public  IActionResult Registro()
        {
            
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroDto registroDto)
        {
            if (!ModelState.IsValid)
            {
                return View(registroDto);
            }

            //Crear el usuario y guardarlo en la base de datos
            var user = new AplicationUser
            {
                Nombre = registroDto.Nombre,
                Apellido = registroDto.Apellido,
                UserName = registroDto.Correo,
                Email = registroDto.Correo,
                PhoneNumber = registroDto.NumeroTel,
                Direccion = registroDto.Direccion,
                FechaIngreso = DateTime.Now
            };

            var result =  await userManager.CreateAsync(user, registroDto.Contraseña);

            if(result.Succeeded)
            {
                //Asignar el rol de usuario
                await userManager.AddToRoleAsync(user, "Admin");
                //Iniciar sesión del usuario
                await signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            //Registro fallido => mostrar errores
            foreach(var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }


            return View(registroDto);

        }
        //Metodo para cerrar sesión
        public async Task <IActionResult> CerrarSesion()
        {
            if(signInManager.IsSignedIn(User))
            {
                await signInManager.SignOutAsync();
            }
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Login()
        {
            return View();
        }

        //Metodo para procesar el inicio de sesión
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            //Validar el modelo
            if (!ModelState.IsValid)
            {
                return View(loginDto);
            }

            //Iniciar sesión
            var result = await signInManager.PasswordSignInAsync(loginDto.CorreoElectronico,
            loginDto.Contraseña, loginDto.Recordarme, lockoutOnFailure: false);

            //Verificar el resultado
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Inicio de sesión no válido.";
            }

            return View(loginDto);
        }

        [Authorize]
        public async Task <IActionResult> Perfil()
        {
            //Obtener el usuario actual
            var userApp = await userManager.GetUserAsync(User);
            if(userApp == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //Mapear los datos del usuario al PerfilDto
            var profileDto = new PerfilDto
            {
                Nombre = userApp.Nombre!,
                Apellido = userApp.Apellido!,
                Correo =  userApp.Email ?? "",
                NumeroTel = userApp.PhoneNumber,
                Direccion = userApp.Direccion!
            };

            return View(profileDto);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Perfil(PerfilDto profileDto)
        {
            //Validar el modelo
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Por favor corrija los errores en el formulario.";
                return View(profileDto);
            }
            ViewBag.SuccessMessage = "Perfil actualizado correctamente.";

            //Obtener el usuario actual
            var userApp = await userManager.GetUserAsync(User);
            if(userApp == null)
            {
                return RedirectToAction("Index", "Home");
            }
            //Actualizar los datos del usuario
            userApp.Nombre = profileDto.Nombre;
            userApp.Apellido = profileDto.Apellido;
            userApp.Email = profileDto.Correo;
            userApp.PhoneNumber = profileDto.NumeroTel;
            userApp.Direccion = profileDto.Direccion;
            
            //Validar si los datos del usuario están actualizados.
            var result = await userManager.UpdateAsync(userApp);
            if (!result.Succeeded)
            {
                ViewBag.ErrorMessage = "Error al actualizar el perfil." + result.Errors.First().Description;
            }
            else
            {
                ViewBag.SuccessMessage = "Perfil actualizado correctamente.";
            }
            return View(profileDto);
        }
       
        public IActionResult Contraseña()
        {
            return View();
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Contraseña(ContraseñaDto ContraseñaDto)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }

            var appUser =   await userManager.GetUserAsync(User);
            if(appUser == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //Acualizar la contraseña
            var result = await userManager.ChangePasswordAsync(appUser,
                ContraseñaDto.ContraseñaActual, ContraseñaDto.ContraseñaNueva);

            if(!result.Succeeded)
            {
                ViewBag.ErrorMessage = "Error al cambiar la contraseña: " + result.Errors.First().Description;
            }
            else
            {
                ViewBag.SuccessMessage = "Contraseña cambiada correctamente.";
            }

                return View();
        }

        public IActionResult AccesoDenegado()
        {
            return RedirectToAction("Index", "Home");
        }
    }

}
