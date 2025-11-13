using Microsoft.AspNetCore.Mvc;
using TechStore.Context;
using TechStore.Models;

namespace TechStore.Controllers
{
    public class TiendaController : Controller
    {
        private readonly AplicacionDBContext aplicacionDB;
        private readonly int pagination = 8;

        public TiendaController(AplicacionDBContext aplicacionDB)
        {
            this.aplicacionDB = aplicacionDB;
        }
        public IActionResult Index(int PageFuncion, string? buscar, string? categoria, string? marca, string? clasificar)
        {
            IQueryable<Productos> QueryProducts = aplicacionDB.productos;

            //Funcionalidad de busqueda
            if (buscar != null && buscar.Length > 0)
            { 
                QueryProducts = QueryProducts.Where(p => p.Nombre!.Contains(buscar) || p.Marca!.Contains(buscar));
            }

            //Funcionalidad de filtro por categoria
            if (categoria != null && categoria.Length > 0)
            {
                QueryProducts = QueryProducts.Where(p => p.Categoria!.Contains(categoria));
            }
            //Funcionalidad de filtro por marca
            if (marca != null && marca.Length > 0)
            {
                QueryProducts = QueryProducts.Where(p => p.Marca!.Contains(marca));
            }
            //Funcionalidad de clasificacion
            if (clasificar != null && clasificar.Length > 0)
            {
                if (clasificar == "price_asc")
                {
                    QueryProducts = QueryProducts.OrderBy(p => p.Precio);
                }
                else if (clasificar == "price_desc")
                {
                    QueryProducts = QueryProducts.OrderByDescending(p => p.Precio);
                }
            }

            //Funcionalidad de paginacion
            if (PageFuncion < 1)
            { 
                PageFuncion = 1;
            }

            decimal count = QueryProducts.Count();
            int TotalPaginas = (int)Math.Ceiling(count / pagination);
            QueryProducts = QueryProducts.Skip((PageFuncion - 1) * pagination).Take(pagination);


            var productos = QueryProducts.ToList();
            ViewBag.Productos = productos;
            ViewBag.PageFuncion = PageFuncion;
            ViewBag.TotalPaginas = TotalPaginas;

            var StoreSearchModel = new StoreSearchModel()
            {
                Busqueda = buscar,
                Categoria = categoria,
                Marca = marca,
                Clasificar = clasificar
            };



            return View(StoreSearchModel);



        }

        public IActionResult Details(int id)
        { 
            var producto = aplicacionDB.productos.Find(id);
            if(producto == null)
            {
                return RedirectToAction("Index", "Tienda");
            }

            return View(producto);
        }
    }
}
