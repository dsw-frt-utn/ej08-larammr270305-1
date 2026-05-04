using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.PROBLEMA_UNO
{
    internal static partial class ProductHelper
    {
        private static string FormatearPrecio(decimal price)
        {
            return price.ToString("C2");
        }
    }
}
