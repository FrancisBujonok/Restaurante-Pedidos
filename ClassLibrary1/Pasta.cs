using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Restaurante
{
    public class Pasta : Comida
    {
        public bool Rellena { get; set; }
        public Pasta(string nombre, double precio, bool rellena)
        {
            Nombre = nombre;
            Precio = precio;
            this.Rellena = rellena;
        }
        public override bool TieneGluten()
        {
            return true;
        }
    }
}
