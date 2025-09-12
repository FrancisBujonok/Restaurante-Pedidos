using Ejercicio_Restaurante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class Carne : Comida
    {
        public string NombreAnimal { get; set; }
        public bool TieneSal { get; set; }

        public Carne(string nombre, double precio, string nombreAnimal, bool tieneSal)
        {
            Nombre = nombre;
            Precio = precio;
            this.NombreAnimal = nombreAnimal;
            this.TieneSal = tieneSal;
        }
    }
}
