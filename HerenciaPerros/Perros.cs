using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerenciaPerros
{
    internal class Perros: Animales
    {
        public Perros(string nombre, int edad, string color, double estatura, string raza, string pelaje)
            :base(nombre, edad, color, estatura)
        {
            Raza = raza;
            Pelaje = pelaje;
        }
        public Perros()
        {
        }

        public string Raza { get; set; }
        public string Pelaje { get; set; }
    }
}
