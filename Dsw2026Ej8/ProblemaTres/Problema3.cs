using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Dsw2026Ej8.ProblemaTres
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copiaValor = originalValue;

            copiaValor ++;

            Product copiaProducto = product;

            copiaProducto.CambiarDescripcion("Descripcion cambiada.");
            
            return $"{originalValue} - {copiaValor} - {product.description}";
        }
    }
}
