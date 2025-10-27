using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Front_Login.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Front_Login.Controllers
{
    public class ProductoController : Controller
    {
        private readonly HttpClient _httpClient;
        private string Url_API_Producto = "http://localhost:8080/api/producto";
        private string Url_API_Categoria = "http://localhost:8080/api/categoria";

        public ProductoController()
        {
            _httpClient = new HttpClient();
        }

        // GET: Listado de Productos
        public async Task<IActionResult> Index()
        {
            var productos = await GetProductosAsync();
            return View(productos);
        }

        // Obtener todos los productos
        public async Task<List<Producto>> GetProductosAsync()
        {
            List<Producto> productos = new List<Producto>();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(Url_API_Producto);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return productos;
        }

        // Obtener categorías para el dropdown
        public async Task<List<Categoria>> ObtenerCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(Url_API_Categoria);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    categorias = JsonConvert.DeserializeObject<List<Categoria>>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return categorias;
        }

        // GET: Formulario de registro
        public async Task<IActionResult> Create()
        {
            ViewBag.Categorias = await ObtenerCategorias();
            return View();
        }

        // POST: Registrar nuevo producto
        [HttpPost]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (producto == null)
            {
                ViewBag.Error = "Los datos no pueden ser vacíos";
                ViewBag.Categorias = await ObtenerCategorias();
                return View();
            }

            try
            {
                // Validar que se haya seleccionado un estado
                if (string.IsNullOrEmpty(producto.EstadoProducto))
                {
                    ViewBag.Error = "El estado del producto es requerido";
                    ViewBag.Categorias = await ObtenerCategorias();
                    return View(producto);
                }

                // Preparar el objeto para enviar al API
                var productoRequest = new
                {
                    idProduto = producto.IdProducto,
                    nombreProdcuto = producto.NombreProducto,
                    descripcionProducto = producto.DescripcionProducto,
                    stockProducto = producto.StockProducto,
                    precioProdcuto = producto.PrecioProducto,
                    estadoProducto = producto.EstadoProducto, // Ahora viene del formulario
                    fkIdProduto = new
                    {
                        idCategoria = producto.FkIdProduto?.IdCategoria
                    }
                };

                var json = JsonConvert.SerializeObject(productoRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(Url_API_Producto, content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Producto registrado exitosamente";
                    return RedirectToAction("Index");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"Error al registrar el producto: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            ViewBag.Categorias = await ObtenerCategorias();
            return View(producto);
        }

        // GET: Formulario de edición
        public async Task<IActionResult> Edit(int id)
        {
            var producto = await GetProductoByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            ViewBag.Categorias = await ObtenerCategorias();
            return View(producto);
        }

        // POST: Actualizar producto
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.IdProducto)
            {
                return BadRequest();
            }

            try
            {
                // Preparar el objeto para enviar al API 
                var productoRequest = new
                {
                    idProduto = producto.IdProducto,
                    nombreProdcuto = producto.NombreProducto,
                    descripcionProducto = producto.DescripcionProducto,
                    stockProducto = producto.StockProducto,
                    precioProdcuto = producto.PrecioProducto,
                    estadoProducto = producto.EstadoProducto,
                    fkIdProduto = new
                    {
                        idCategoria = producto.FkIdProduto?.IdCategoria
                    }
                };

                var json = JsonConvert.SerializeObject(productoRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");


                HttpResponseMessage response = await _httpClient.PutAsync($"{Url_API_Producto}/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Producto actualizado exitosamente";
                    return RedirectToAction("Index");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"Error al actualizar el producto: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            ViewBag.Categorias = await ObtenerCategorias();
            return View(producto);
        }

        // GET: Mostrar formulario de confirmación de eliminación
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await GetProductoByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // POST: Ejecutar la eliminación
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.DeleteAsync($"{Url_API_Producto}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Producto eliminado exitosamente";
                }
                else
                {
                    TempData["Error"] = "Error al eliminar el producto";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // Obtener producto por ID
        private async Task<Producto> GetProductoByIdAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"{Url_API_Producto}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Producto>(json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return null;
        }

    }
}