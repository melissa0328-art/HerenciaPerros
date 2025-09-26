using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerenciaPerros
{
    internal class Animales
    {
        public Animales(string nombre, int edad, string color, double estatura)
        {
            Nombre = nombre;
            Edad = edad;
            Color = color;
            this.estatura = estatura;
        }
        public Animales()
        {
      
        }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Color { get; set; }

        public double estatura { get; set; }
    }
}
