namespace Dsw2026Ej8
{
    public class WholesaleSale : Sale
    {
        public override decimal CalculateTotal() => Amount * 0.9m;
    }
}