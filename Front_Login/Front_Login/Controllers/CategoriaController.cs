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
    public class CategoriaController : Controller
    {
        private readonly HttpClient _httpClient;
        private string Url_API_Categoria = "http://localhost:8080/api/categoria";

        public CategoriaController()
        {
            _httpClient = new HttpClient();
        }

        // GET: Listado de Categorías
        public async Task<IActionResult> Index()
        {
            var categorias = await GetCategoriasAsync();
            return View(categorias);
        }

        // Obtener todas las categorías
        public async Task<List<Categoria>> GetCategoriasAsync()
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
        public IActionResult Create()
        {
            return View();
        }

        // POST: Registrar nueva categoría
        [HttpPost]
        public async Task<IActionResult> Create(Categoria categoria)
        {
            if (categoria == null)
            {
                ViewBag.Error = "Los datos no pueden ser vacíos";
                return View();
            }

            try
            {
                // Validar que se haya seleccionado un estado
                if (string.IsNullOrEmpty(categoria.EstadoCategoria))
                {
                    ViewBag.Error = "El estado de la categoría es requerido";
                    return View(categoria);
                }

                // Preparar el objeto para enviar al API
                var categoriaRequest = new
                {
                    idCategoria = categoria.IdCategoria,
                    nombreCategoria = categoria.NombreCategoria,
                    estado = categoria.EstadoCategoria
                };

                var json = JsonConvert.SerializeObject(categoriaRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(Url_API_Categoria, content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Categoría registrada exitosamente";
                    return RedirectToAction("Index");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"Error al registrar la categoría: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            return View(categoria);
        }

        // GET: Formulario de edición
        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await GetCategoriaByIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: Actualizar categoría
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Categoria categoria)
        {
            if (id != categoria.IdCategoria)
            {
                return BadRequest();
            }

            try
            {
                // Preparar el objeto para enviar al API
                var categoriaRequest = new
                {
                    idCategoria = categoria.IdCategoria,
                    nombreCategoria = categoria.NombreCategoria,
                    estado = categoria.EstadoCategoria
                };

                var json = JsonConvert.SerializeObject(categoriaRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

            
                HttpResponseMessage response = await _httpClient.PostAsync(Url_API_Categoria, content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Categoría actualizada exitosamente";
                    return RedirectToAction("Index");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = $"Error al actualizar la categoría: {errorContent}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            return View(categoria);
        }

        // GET: Mostrar formulario de confirmación de eliminación
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await GetCategoriaByIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }

        // POST: Ejecutar la eliminación
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.DeleteAsync($"{Url_API_Categoria}/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Exito"] = "Categoría eliminada exitosamente";
                }
                else
                {
                    TempData["Error"] = "Error al eliminar la categoría";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // Obtener categoría por ID
        private async Task<Categoria> GetCategoriaByIdAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"{Url_API_Categoria}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Categoria>(json);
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
