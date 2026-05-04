using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.PROBLEMA_UNO
{
    internal static partial class ProductHelper
    {
        public static string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            return $"[{code}] - {description} - {FormatearPrecio(price)}";
        }
    }
}
