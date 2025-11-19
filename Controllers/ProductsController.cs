using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechStore.Context;
using TechStore.Models;

namespace TechStore.Controllers
{
    [Authorize(Roles = "Admin,Vendedor")]
    public class ProductsController : Controller
    {
        private readonly AplicacionDBContext context;
        private readonly IWebHostEnvironment environment;
        private readonly int PageSize = 5;

        public ProductsController(AplicacionDBContext context, IWebHostEnvironment environment)
        {
            this.context = context;
            this.environment = environment;
        }

        // ================================================================
        // INDEX (LISTA DE PRODUCTOS)
        // ================================================================
        public IActionResult Index(int PageIndex, string? buscar, string? columna, string? Orderby)
        {
            IQueryable<Productos> query = context.Productos;

            // BÚSQUEDA
            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(p => p.Nombre.Contains(buscar) || p.Marca.Contains(buscar));
            }

            // ORDENAR
            string[] ValidColumns = { "Id", "Nombre", "Marca", "Categoria", "Precio", "FechaPublic" };
            string[] ValidOrder = { "asc", "desc" };

            if (!ValidColumns.Contains(columna))
                columna = "Id";

            if (!ValidOrder.Contains(Orderby))
                Orderby = "desc";

            query = columna switch
            {
                "Nombre" => (Orderby == "asc") ? query.OrderBy(p => p.Nombre) : query.OrderByDescending(p => p.Nombre),
                "Marca" => (Orderby == "asc") ? query.OrderBy(p => p.Marca) : query.OrderByDescending(p => p.Marca),
                "Categoria" => (Orderby == "asc") ? query.OrderBy(p => p.Categoria) : query.OrderByDescending(p => p.Categoria),
                "Precio" => (Orderby == "asc") ? query.OrderBy(p => p.Precio) : query.OrderByDescending(p => p.Precio),
                "FechaPublic" => (Orderby == "asc") ? query.OrderBy(p => p.FechaPublic) : query.OrderByDescending(p => p.FechaPublic),
                _ => (Orderby == "asc") ? query.OrderBy(p => p.Id) : query.OrderByDescending(p => p.Id)
            };

            // PAGINACIÓN
            if (PageIndex < 1)
                PageIndex = 1;

            int total = query.Count();
            int totalPages = (int)Math.Ceiling(total / (decimal)PageSize);

            var productos = query.Skip((PageIndex - 1) * PageSize).Take(PageSize).ToList();

            ViewData["PaginaIndex"] = PageIndex;
            ViewData["TotalPages"] = totalPages;
            ViewData["Buscar"] = buscar ?? "";
            ViewData["Columna"] = columna;
            ViewData["Orderby"] = Orderby;

            return View(productos);
        }

        // ================================================================
        // CREAR PRODUCTO (GET)
        // ================================================================
        public IActionResult Create()
        {
            return View();
        }

        // ================================================================
        // CREAR PRODUCTO (POST)
        // ================================================================
        [HttpPost]
        public IActionResult Create(ProductosDto productosDto)
        {
            if (productosDto.ImagenUrl == null)
            {
                ModelState.AddModelError("ImagenUrl", "La imagen es obligatoria.");
            }

            if (!ModelState.IsValid)
                return View(productosDto);

            // Guardar imagen
            string ImgName = DateTime.Now.ToString("yyyyMMddHHmmssff") + Path.GetExtension(productosDto.ImagenUrl!.FileName);
            string ImgFullPath = environment.WebRootPath + "/img_device/" + ImgName;

            using (var stream = System.IO.File.Create(ImgFullPath))
            {
                productosDto.ImagenUrl.CopyTo(stream);
            }

            // Guardar producto
            Productos producto = new Productos
            {
                Nombre = productosDto.Nombre,
                Marca = productosDto.Marca,
                Categoria = productosDto.Categoria,
                Precio = productosDto.Precio,
                Descripcion = productosDto.Descripcion,
                ImagenUrl = ImgName,
                FechaPublic = DateTime.Now
            };

            context.Productos.Add(producto);
            context.SaveChanges();

            TempData["Success"] = "✔ Producto creado correctamente.";

            return RedirectToAction("Index");
        }

        // ================================================================
        // EDITAR PRODUCTO (GET)
        // ================================================================
        public IActionResult Editar(int id)
        {
            var producto = context.Productos.Find(id);
            if (producto == null)
                return RedirectToAction("Index");

            var dto = new ProductosDto
            {
                Nombre = producto.Nombre,
                Marca = producto.Marca,
                Categoria = producto.Categoria,
                Precio = producto.Precio,
                Descripcion = producto.Descripcion
            };

            ViewData["Id"] = id;
            ViewData["ImagenUrl"] = producto.ImagenUrl;
            ViewData["FechaPublic"] = producto.FechaPublic.ToString("dd/MM/yyyy");

            return View(dto);
        }

        // ================================================================
        // EDITAR PRODUCTO (POST)
        // ================================================================
        [HttpPost]
        public IActionResult Editar(int id, ProductosDto productosDto)
        {
            var producto = context.Productos.Find(id);
            if (producto == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                ViewData["Id"] = id;
                ViewData["ImagenUrl"] = producto.ImagenUrl;
                return View(productosDto);
            }

            string newImage = producto.ImagenUrl;

            if (productosDto.ImagenUrl != null)
            {
                newImage = DateTime.Now.ToString("yyyyMMddHHmmssff") +
                           Path.GetExtension(productosDto.ImagenUrl.FileName);

                string ImgPath = environment.WebRootPath + "/img_device/" + newImage;

                using (var stream = System.IO.File.Create(ImgPath))
                    productosDto.ImagenUrl.CopyTo(stream);

                // Eliminar imagen anterior
                string OldImg = environment.WebRootPath + "/img_device/" + producto.ImagenUrl;
                if (System.IO.File.Exists(OldImg))
                    System.IO.File.Delete(OldImg);
            }

            producto.Nombre = productosDto.Nombre;
            producto.Marca = productosDto.Marca;
            producto.Categoria = productosDto.Categoria;
            producto.Precio = productosDto.Precio;
            producto.Descripcion = productosDto.Descripcion;
            producto.ImagenUrl = newImage;

            context.SaveChanges();

            TempData["Success"] = "✔ Producto actualizado correctamente.";

            return RedirectToAction("Index");
        }

        // ================================================================
        // BORRAR PRODUCTO (SEGURO)
        // ================================================================
        public IActionResult Borrar(int id)
        {
            var producto = context.Productos.Find(id);
            if (producto == null)
            {
                TempData["Error"] = "❌ Producto no encontrado.";
                return RedirectToAction("Index");
            }

            bool tieneVentas = context.FacturaDetalles.Any(f => f.ProductoId == id);

            if (tieneVentas)
            {
                TempData["Error"] = "❌ No se puede borrar este producto porque ya fue vendido.";
                return RedirectToAction("Index");
            }

            // Eliminar imagen
            string FullImgPath = environment.WebRootPath + "/img_device/" + producto.ImagenUrl;

            if (System.IO.File.Exists(FullImgPath))
                System.IO.File.Delete(FullImgPath);

            context.Productos.Remove(producto);
            context.SaveChanges();

            TempData["Success"] = "✔ Producto eliminado correctamente.";

            return RedirectToAction("Index");
        }
    }
}
