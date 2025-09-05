using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AUTOS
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
                        acciones.AgregarAutomoviles();

                        break;

                    case 2:
                        acciones.Mostrar();
                        break;
                    case 3:
                        acciones.Contar();
                        break ; 
                    case 4:
                        acciones.ContarLitros();
                        break ;
                    case 5:
                        acciones.CostoTotal();
                        break ;
                    case 6:
                        acciones.AñoMayorA2000();
                        break ;
                    case 7:
                        acciones.Exportar();
                        break ;
                    default:
                        break;
                }
            }
        }
        static int Menu()
        {
            Console.WriteLine("1)Agregar");
            Console.WriteLine("2)mostrar");
            Console.WriteLine("3)Contar Autos");
            Console.WriteLine("4)Contar litros");
            Console.WriteLine("5)Costo total");
            Console.WriteLine("6)Año");
            Console.WriteLine("7)Exportar");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;

        }
    }
}
