using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using System.Text;
using System.Threading.Tasks;

namespace HerenciaPerros
{
    internal class Acciones
    {

        Perros p = new Perros();
        private List<Perros> listaPerros = new List<Perros>();

        public void AgregarPerro()
        {
            Console.WriteLine("Nombre:");
            p.Nombre = Console.ReadLine();
            Console.WriteLine("Edad:");
            p.Edad = int.Parse(Console.ReadLine());
            Console.WriteLine("Color:");
            p.Color = Console.ReadLine();
            Console.WriteLine("Estatura:");
            p.estatura = double.Parse(Console.ReadLine());
            Console.WriteLine("Raza:");
            p.Raza = Console.ReadLine();
            Console.WriteLine("Pelaje:");
            p.Pelaje = Console.ReadLine();
            listaPerros.Add(new Perros(p.Nombre, p.Edad, p.Color, p.estatura, p.Raza, p.Pelaje));

        }

        public void MostrarPerros()
        {
            foreach (var perro in listaPerros)
            {
                Console.WriteLine($"Nombre: {perro.Nombre}, Edad: {perro.Edad}, Color: {perro.Color}, Estatura: {perro.estatura}, Raza: {perro.Raza}, Pelaje: {perro.Pelaje}");
            }
        } 

        public void EliminarPerro()
        {
            Console.WriteLine("Ingrese el nombre del perro a eliminar:");
            string nombre = Console.ReadLine();
            var perroAEliminar = listaPerros.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (perroAEliminar != null)
            {
                listaPerros.Remove(perroAEliminar);
                Console.WriteLine("Perro eliminado.");
            }
            else
            {
                Console.WriteLine("Perro no encontrado.");
            }
        }

        public void ActualizarPerro()
        {
            Console.WriteLine("Ingrese el nombre del perro a actualizar:");
            string nombre = Console.ReadLine();
            var perroAActualizar = listaPerros.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (perroAActualizar != null)
            {
                Console.WriteLine("Nuevo Nombre:");
                perroAActualizar.Nombre = Console.ReadLine();
                Console.WriteLine("Nueva Edad:");
                perroAActualizar.Edad = int.Parse(Console.ReadLine());
                Console.WriteLine("Nuevo Color:");
                perroAActualizar.Color = Console.ReadLine();
                Console.WriteLine("Nueva Estatura:");
                perroAActualizar.estatura = double.Parse(Console.ReadLine());
                Console.WriteLine("Nueva Raza:");
                perroAActualizar.Raza = Console.ReadLine();
                Console.WriteLine("Nuevo Pelaje:");
                perroAActualizar.Pelaje = Console.ReadLine();
                Console.WriteLine("Perro actualizado.");
            }
            else
            {
                Console.WriteLine("Perro no encontrado.");
            }
        }
        
        public void exportarExcel()
        {
            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Perros");
            worksheet.Cell(1, 1).Value = "Nombre";
            worksheet.Cell(1, 2).Value = "Edad";
            worksheet.Cell(1, 3).Value = "Color";
            worksheet.Cell(1, 4).Value = "Estatura";
            worksheet.Cell(1, 5).Value = "Raza";
            worksheet.Cell(1, 6).Value = "Pelaje";
            for (int i = 0; i < listaPerros.Count; i++)
            {
                var perro = listaPerros[i];
                worksheet.Cell(i + 2, 1).Value = perro.Nombre;
                worksheet.Cell(i + 2, 2).Value = perro.Edad;
                worksheet.Cell(i + 2, 3).Value = perro.Color;
                worksheet.Cell(i + 2, 4).Value = perro.estatura;
                worksheet.Cell(i + 2, 5).Value = perro.Raza;
                worksheet.Cell(i + 2, 6).Value = perro.Pelaje;
            }
            workbook.SaveAs("C:\\Users\\melis\\Downloads\\Perros.xlsx");
            Console.WriteLine("Datos exportados a Perros.xlsx");
        }

        public void salir()
        {
            Environment.Exit(0);
        }
    }
}
