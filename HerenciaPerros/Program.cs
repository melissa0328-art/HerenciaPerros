using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HerenciaPerros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        acciones.AgregarPerro();
                        break;
                    case 2:
                        acciones.MostrarPerros();
                        break;
                    case 3:
                        acciones.ActualizarPerro();
                        break;
                    case 4:
                        acciones.EliminarPerro();
                        break;
                    case 5:
                        acciones.exportarExcel();
                        break;
                    case 6:
                        acciones.salir();
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            }
        }

        static int Menu()
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("1) Agregar Perro");
            Console.WriteLine("2) Mostrar");
            Console.WriteLine("3) Modificar");
            Console.WriteLine("4) Eliminar");
            Console.WriteLine("5) Exportar");
            Console.WriteLine("6) Salir");
            Console.WriteLine("-------------------------");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
