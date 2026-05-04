using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.ProblemaTres
{
    internal class Product
    {

        public Product(string description)
        {
            this.description = description;
        }

        public string description { get; set; }

        public void CambiarDescripcion(string nuevaDescripcion)
        {
            description = nuevaDescripcion;
        }
    }
}
