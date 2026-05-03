namespace Dsw2026Ej8
{
    public partial class ProductHelper
    {
        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            // Retorna el formato: [codigo] descripcion - precio
            return $"[{code}] {description} - {price:C}";
        }
    }
}