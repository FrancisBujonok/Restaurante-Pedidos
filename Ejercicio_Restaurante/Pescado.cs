using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Restaurante
{
    public class Pescado : Comidas
    {
        public string Tipo { get; set; }
        public bool EstaDespinado { get; set; }
        public Pescado(string tipo, bool estaDespinado) : base("Pescado", false);

    }
}
