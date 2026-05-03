namespace Dsw2026Ej8
{
    public class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            decimal totalCalculado = quantity <= 0 ? 0 : quantity * unitPrice; [cite: 1]

            var resumen = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = totalCalculado
            }; [cite: 1]

            return $"{resumen.Code}-{resumen.Description}-{resumen.Total}"; [cite: 1]
        }
    }
}