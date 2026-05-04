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

            //testeo del cuarto problema
            Console.WriteLine("Problema 4:");
            //caso 3 notas cargadas
            ProblemaCuatro.Problema4 casoUno = new ProblemaCuatro.Problema4();
            Console.WriteLine($"Caso con tres notas cargadas: {casoUno.CalcularPromedio(7, 10, 5)}");
            //caso 0 notas cargadas
            ProblemaCuatro.Problema4 casoDos = new ProblemaCuatro.Problema4();
            Console.WriteLine($"Caso con cero notas cargadas: {casoDos.CalcularPromedio(null, null, null)}");

            //testeo del quinto problema
            Console.WriteLine("Problema 5:");
            ProblemaCinco.Problema5 probCinco = new ProblemaCinco.Problema5();
            ProblemaCinco.Sale retail = new ProblemaCinco.RetailSale { Amount = 100m };
            ProblemaCinco.Sale wholesale = new  ProblemaCinco.WholesaleSale { Amount = 100m };
            Console.WriteLine($"Caso sin descuento: {probCinco.ObtenerImporteFinal(retail)}");
            Console.WriteLine($"Caso con descuento: {probCinco.ObtenerImporteFinal(wholesale)}");

            //testeo del sexto problema
            Console.WriteLine("Problema 6:");
            ProblemaSeis.Problema6 probSeis = new ProblemaSeis.Problema6();
            Console.WriteLine($"Codigo normalizado: 'ab 1123 x': {probSeis.NormalizarCodigoProducto("ab 123 x")}");
        }

    }
}
