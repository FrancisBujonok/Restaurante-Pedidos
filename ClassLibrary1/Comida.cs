using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ejercicio_Restaurante
{
    public abstract class Comida
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public virtual bool TieneGluten()
        {
            return false;
        }
    }
}
