using Dsw2026Ej8.PROBLEMA_UNO;

namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
           //testeo del primer problema
           Console.WriteLine("Problema 1:");
           Console.WriteLine($"{ProductHelper.ObtenerEtiquetaProducto(3445, "Fideos", 2600.99m)}");
        }
    }
}
