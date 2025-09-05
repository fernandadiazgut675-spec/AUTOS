using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace AUTOS
{
    internal class Acciones
    {
        Automovil a = new Automovil();
        Automovil[] ArreglosAutomoviles;

        public void AgregarAutomoviles()
        {
            Console.WriteLine("CUANTOS Automoviles DESEAS INGRESAR");

            int num = Convert.ToInt32(Console.ReadLine());
            ArreglosAutomoviles = new Automovil[num];

            for (int i = 0; i < ArreglosAutomoviles.Length; i++)
            {
                Console.WriteLine("ingresa el nombre");
                a.Nombre = Console.ReadLine();
                Console.WriteLine("ingresa la marca");
                a.Marca = Console.ReadLine();
                Console.WriteLine("ingresa el modelo ");
                a.Modelo = Console.ReadLine();
                Console.WriteLine("ingresa los litros");
                a.Litros =Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("ingresa el costo");
                a.Costo = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("ingresa el año");
                a.año = Convert.ToInt32(Console.ReadLine());


                ArreglosAutomoviles[i] = new Automovil(a.Nombre, a.Marca, a.Modelo, a.Litros, a.Costo,a.año);
            }
        }
        public void Mostrar()
        {
            foreach (var i in ArreglosAutomoviles)
            {
                Console.WriteLine("_____________________________________");
                Console.WriteLine($"Nombre{i.Nombre}");
                Console.WriteLine($"Marca{i.Marca}");
                Console.WriteLine($"Modelo{i.Modelo}");
                Console.WriteLine($"Color{i.Litros}");
                Console.WriteLine($"litros{i.Costo}");
                Console.WriteLine($"año{i.año}");
                Console.WriteLine("_____________________________________");

            }

        }
        public void Contar()
        {

            if (ArreglosAutomoviles == null || ArreglosAutomoviles.Length == 0)
            {
                Console.WriteLine("No hay automóviles registrados.");
            }
            else
            {
                Console.WriteLine($"Total de automóviles ingresados: {ArreglosAutomoviles.Length}");
            }
        }
        public void ContarLitros()
        {
           
            double suma = 0;
            for (int i = 0; i < ArreglosAutomoviles.Length; i++)
            {
                suma += ArreglosAutomoviles[i].Litros;
            }
            Console.WriteLine($"Total de litros: {suma}");
        }
        public void CostoTotal()
        {
           
            double suma = 0;
            for (int i = 0; i < ArreglosAutomoviles.Length; i++)
            {
                suma += ArreglosAutomoviles[i].Costo;
            }
            Console.WriteLine($"Costo total: {suma}");
        }

        public void AñoMayorA2000()
        {
           
            int contador = 0;
            for (int i = 0; i < ArreglosAutomoviles.Length; i++)
            {
                if (ArreglosAutomoviles[i].año > 2000)
                {
                    contador++;
                }
            }
            Console.WriteLine($"Autos con año mayor a 2000: {contador}");
        }
        public void Exportar()
        {
            if (ArreglosAutomoviles == null || ArreglosAutomoviles.Length == 0)
            {
                Console.WriteLine("No hay automóviles para exportar.");
                return;
            }

            // Ruta fija al escritorio del usuario
            string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\autos.xlsx";

            // Sintaxis clásica de using
            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Automoviles");

                // Encabezados
                ws.Cell(1, 1).Value = "Nombre";
                ws.Cell(1, 2).Value = "Marca";
                ws.Cell(1, 3).Value = "Modelo";
                ws.Cell(1, 4).Value = "Litros";
                ws.Cell(1, 5).Value = "Costo";
                ws.Cell(1, 6).Value = "Año";

                // Datos
                for (int i = 0; i < ArreglosAutomoviles.Length; i++)
                {
                    var a = ArreglosAutomoviles[i];
                    ws.Cell(i + 2, 1).Value = a.Nombre;
                    ws.Cell(i + 2, 2).Value = a.Marca;
                    ws.Cell(i + 2, 3).Value = a.Modelo;
                    ws.Cell(i + 2, 4).Value = a.Litros;
                    ws.Cell(i + 2, 5).Value = a.Costo;
                    ws.Cell(i + 2, 6).Value = a.año;
                }

                // Estilos
                ws.Row(1).Style.Font.Bold = true;
                ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;
                ws.Column(4).Style.NumberFormat.Format = "#,##0.00";   // Litros
                ws.Column(5).Style.NumberFormat.Format = "$ #,##0.00"; // Costo
                ws.Column(6).Style.NumberFormat.Format = "0";          // Año
                ws.Columns().AdjustToContents();
                ws.RangeUsed().SetAutoFilter();

                // Guardar en escritorio
                wb.SaveAs(ruta);
            }

            Console.WriteLine($"Archivo exportado correctamente en: {ruta}");
        }




    }
}
