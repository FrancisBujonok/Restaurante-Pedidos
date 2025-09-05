using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Restaurante
{
    public class Comidas
    {
        public string Nombre { get; set; }
        public bool TieneGluten { get; set; }
        public Comidas (string nombre, bool gluten)
        {
            this.Nombre = nombre;
            this.TieneGluten = true;
        }
    }
}
