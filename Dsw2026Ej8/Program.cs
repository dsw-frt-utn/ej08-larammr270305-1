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
            Console.WriteLine($"{probDos.CrearResumenVenta(4656, "Manteca", 5, 4500.33m)}");

            //testeo del tercer problema
            Console.WriteLine("Problema 3:");
            ProblemaTres.Problema3 probTres = new ProblemaTres.Problema3();
            ProblemaTres.Product prod = new ProblemaTres.Product("Valor original.");
            Console.WriteLine($"{probTres.CompararCopias(10, prod)}");

        }
    }
}
