
namespace Patin;


// clase estatica para hacer el tarificador de los patinetes
public static class Tarificador
{
    public static decimal CalcularCosto(decimal precio, int minutos)
    {
        decimal total = precio * minutos;
        // aplicamos el descuento si supera los 60 minutos de uso
        if (minutos > 60) total = total * 0.90m;
        return total;
    }
}
