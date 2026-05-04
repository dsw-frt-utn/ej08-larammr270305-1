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
            
            //testeo del segundo problema
            PROBLEMA_DOS.Problema2 probDos = new PROBLEMA_DOS.Problema2();
            Console.WriteLine("Problema 2:");
            Console.WriteLine($"{ProductHelper.ObtenerEtiquetaProducto(4656, "Manteca", 4500.33m)}");

        }
    }
}
