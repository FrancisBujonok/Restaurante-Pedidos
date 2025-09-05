using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Restaurante
{
    public class Pasta : Comidas
    {
        public bool Rellena { get; set; }
        public string TipoPasta { get; set; }
    public Pasta(string tipoPasta, bool rellena) : base("Pasta", true)
        {
            TipoPasta = tipoPasta;
        }
    }
}
