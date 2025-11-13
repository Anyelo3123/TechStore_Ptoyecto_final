using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechStore.Context;
using TechStore.Models;

namespace TechStore.Controllers
{
    [Authorize(Roles = "Admin")]
    
    public class ProductsController : Controller
    {
        private readonly AplicacionDBContext context;
        private readonly IWebHostEnvironment environment;
        private readonly int PageSize = 5;

        public ProductsController(AplicacionDBContext context, IWebHostEnvironment environment)
        {
            this.context= context;
            this.environment = environment;
        }
        public IActionResult Index(int PageIndex, string? buscar, string? columna, string? Orderby)
        {
           
            IQueryable<Productos> query = context.productos;
            query = query.OrderByDescending(p=> p.Id);

            //Funcionalidad de busqueda y paginacion
            if (buscar != null)
            {
                query = query.Where(p => p.Nombre.Contains(buscar) || p.Marca.Contains(buscar));
            }


            //Funcionalidad para ordenar las columnas en ascendente o descendente
            string[] ValidColums = { "Id", "Nombre", "Marca", "Categoria", "Precio", "FechaPublic" };
            string[] ValidOrderBy = { "asc", "desc" };

            if (!ValidColums.Contains(columna))
            {
                columna = "Id";
            }
            if (!ValidOrderBy.Contains(Orderby))
            {
                Orderby = "desc";
            }

            if (columna == "Id")
            {
                if (Orderby == "asc")
                {
                    query = query.OrderBy(p => p.Id);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Id);

                }
            }

            else if (columna=="Nombre")
            {
                if (Orderby == "asc")
                { 
                    query= query.OrderBy(p=> p.Nombre);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Nombre);

                }
            }

            else if (columna == "Marca")
            {
                if (Orderby == "asc")
                {
                    query = query.OrderBy(p => p.Marca);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Marca);

                }
            }

            else if (columna == "Categoria")
            {
                if (Orderby == "asc")
                {
                    query = query.OrderBy(p => p.Categoria);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Categoria);

                }
            }

            else if (columna == "Precio")
            {
                if (Orderby == "asc")
                {
                    query = query.OrderBy(p => p.Precio);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Precio);

                }
            }

           else if (columna == "Descripcion")
           {
                if (Orderby == "asc")
                {
                    query = query.OrderBy(p => p.Descripcion);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Descripcion);

                }
           }

            else if (columna == "FechaPulic")
            {
                if (Orderby == "asc")
                {
                    query = query.OrderBy(p => p.FechaPublic);
                }
                else
                {
                    query = query.OrderByDescending(p => p.FechaPublic);

                }
            }


            if (PageIndex < 1)
            {
                PageIndex = 1;
            }

            decimal count = query.Count();
            int totalPages = (int)Math.Ceiling(count / PageSize);
            query = query.Skip((PageIndex - 1) * PageSize).Take(PageSize);

            var Productos = query.ToList();

            ViewData["PaginaIndex"]= PageIndex;
            ViewData["TotalPages"]= totalPages;
            ViewData["Buscar"]= buscar ?? "";
            ViewData["Columna"]= columna;
            ViewData["Orderby"]= Orderby;

            return View(Productos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductosDto productosDto)
        {
            if (productosDto.ImagenUrl == null)
            {
                ModelState.AddModelError("ImagenUrl", "La imagen es obligatoria.");
            }

            if(!ModelState.IsValid)
            {
                return View(productosDto);
            }

            //Guardar la imagen en wwwroot/img_device
            string ImageSave = DateTime.Now.ToString("yyyyMMddHHmmssff");
            ImageSave += Path.GetExtension(productosDto.ImagenUrl!.FileName);

            string ImgFullPath = environment.WebRootPath + "/img_device/" + ImageSave;
            using (var stream = System.IO.File.Create(ImgFullPath))
            {
                productosDto.ImagenUrl!.CopyTo(stream);
            }

            //Guardar el producto en la base de datos

            Productos productos = new Productos
            {
                Nombre = productosDto.Nombre,
                Marca = productosDto.Marca,
                Categoria = productosDto.Categoria,
                Precio = productosDto.Precio,
                Descripcion = productosDto.Descripcion,
                ImagenUrl = ImageSave,
                FechaPublic = DateTime.Now

            };

            context.productos.Add(productos);
            context.SaveChanges();


            return RedirectToAction("Index", "Products");
        }

        public IActionResult Editar(int id)
        { 
            var producto = context.productos.Find(id);

            if(producto == null)
            {
                return RedirectToAction("Index", "Products");
            }

            var productoDto = new ProductosDto
            {
               
               Nombre = producto.Nombre,
                Marca = producto.Marca,
                Categoria = producto.Categoria,
                Precio = producto.Precio,
                Descripcion = producto.Descripcion

            };

            ViewData["Id"] = producto.Id;
            ViewData["ImagenUrl"] = producto.ImagenUrl;
            ViewData["FechaPublic"] = producto.FechaPublic.ToString("dd/MM/yyyy");
        
            

            return View(productoDto);

        }


        //Actualizar el producto
        [HttpPost]
        public IActionResult Editar(int id, ProductosDto productosDto)
        {
            var producto = context.productos.Find(id);
            if (producto == null)
            {
                return RedirectToAction("Index", "Products");
            }

            if (!ModelState.IsValid)
            {
                ViewData["Id"] = producto.Id;
                ViewData["ImagenUrl"] = producto.ImagenUrl;
                ViewData["FechaPublic"] = producto.FechaPublic.ToString("dd/MM/yyyy");
                return View(productosDto);
            }

            //Actualizar el archivo de imagen si el usuario sube una nueva imagen
            string NewImageName = producto.ImagenUrl;
            if (productosDto.ImagenUrl != null)
            {
                //Guardar la nueva imagen
                NewImageName = DateTime.Now.ToString("yyyyMMddHHmmssff");
                NewImageName += Path.GetExtension(productosDto.ImagenUrl.FileName);

                string ImgFullPath = environment.WebRootPath + "/img_device/" + NewImageName;
                using (var stream = System.IO.File.Create(ImgFullPath))
                {
                    productosDto.ImagenUrl.CopyTo(stream);
                }
                //Eliminar la imagen anterior si existe
                string OldImgFullPath = environment.WebRootPath + "/img_device/" + producto.ImagenUrl;
                if (System.IO.File.Exists(OldImgFullPath))
                {
                    System.IO.File.Delete(OldImgFullPath);
                }
            }

            //Actualizar el producto en la base de datos
            producto.Nombre = productosDto.Nombre;
            producto.Marca = productosDto.Marca;
            producto.Categoria = productosDto.Categoria;
            producto.Precio = productosDto.Precio;
            producto.Descripcion = productosDto.Descripcion;
            producto.ImagenUrl = NewImageName;

            context.SaveChanges();
            return RedirectToAction("Index", "Products");
        }

        //Borrar producto
        public IActionResult Borrar(int id)
        { 
            var producto = context.productos.Find(id);
            if (producto == null)
            {
                return RedirectToAction("Index", "Products");
            }

            string imagen = environment.WebRootPath + "/img_device/" + producto.ImagenUrl;
            System.IO.File.Delete(imagen);

            context.productos.Remove(producto);
            context.SaveChanges(true);

            return RedirectToAction("Index", "Products");

        }

        public IActionResult IniciarSesion()
        {
            return View();
        }
        public IActionResult Registrar()
        {
            return View();
        }

    }
}
