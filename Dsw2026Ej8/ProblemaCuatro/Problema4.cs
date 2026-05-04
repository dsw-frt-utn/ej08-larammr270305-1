using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.ProblemaCuatro
{
    internal class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            int suma = 0;
            int cantidadNotas = 0;

            if (nota1.HasValue)
            {
                suma += nota1.Value;
                cantidadNotas++;
            }
            if (nota2.HasValue)
            {
                suma += nota2.Value;
                cantidadNotas++;
            }
            if (nota3.HasValue)
            {
                suma += nota3.Value;
                cantidadNotas++;
            }
            if (cantidadNotas == 0)
            {
                return 0;
            }
            return (double)suma / cantidadNotas;
        }
    }
}
