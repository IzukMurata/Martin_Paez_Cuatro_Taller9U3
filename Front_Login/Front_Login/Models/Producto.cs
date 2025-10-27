using System;
using System.Data;
using Newtonsoft.Json;
namespace Front_Login.Models
{
    public class Producto
    {
        [JsonProperty("idProduto")]
        public int IdProducto { get; set; }
        [JsonProperty("nombreProdcuto")]
        public string NombreProducto { get; set; }
        [JsonProperty("descripcionProducto")]
        public string DescripcionProducto { get; set; }
        [JsonProperty("stockProducto")]
        public int StockProducto { get; set; }
        [JsonProperty("precioProdcuto")]
        public double PrecioProducto { get; set; }
        [JsonProperty("estadoProducto")]
        public string EstadoProducto { get; set; }
        [JsonProperty("fkIdProduto")]
        public Categoria FkIdProduto { get; set; }

    }
}
