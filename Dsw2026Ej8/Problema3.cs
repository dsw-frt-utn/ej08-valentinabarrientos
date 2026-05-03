namespace Dsw2026Ej8
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            
            int copiaValor = originalValue;

            copiaValor++;


            Product copiaProducto = product;

            copiaProducto.ModificarDescripcion("Descripción Modificada");

            return $"{originalValue}-{copiaValor}-{product.Description}";
        }
    }
}