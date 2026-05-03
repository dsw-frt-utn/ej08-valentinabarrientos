namespace Dsw2026Ej8
{
    public class Product
    {
        public string Description { get; set; }

        public void ModificarDescripcion(string nuevaDesc)
        {
            Description = nuevaDesc;
        }
    }
}
