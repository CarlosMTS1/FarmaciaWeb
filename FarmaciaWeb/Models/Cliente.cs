namespace FarmaciaWeb.Models
{
    public class Cliente
    {
        public string Nombre { get; set; }
        public int TipoCliente { get; set; } // 1 = Adulto mayor, 2 = Publico general
        public double TotalAcumulado { get; set; }
        public double TotalDescuentos { get; set; }
        public int CantidadProductos { get; set; }
    }
}
