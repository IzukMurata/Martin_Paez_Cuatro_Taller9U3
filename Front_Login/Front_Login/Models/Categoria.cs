using System;
using Newtonsoft.Json;

namespace Front_Login.Models
{
    public class Categoria
    {
        [JsonProperty("idCategoria")]
        public int IdCategoria { get; set; }
        [JsonProperty("nombreCategoria")]
        public string NombreCategoria { get; set; }
        [JsonProperty("estado")]
        public string EstadoCategoria { get; set; }
        [JsonProperty("listaProductos")]
        public List<Producto> ListaProductos { get; set; } = new List<Producto>();
    }
}