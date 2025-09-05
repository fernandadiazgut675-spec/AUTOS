using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AUTOS
{
    internal class Automovil
    {
        public Automovil() { }

        public Automovil(string nombre, string marca, string modelo, int litros, double costo, int año)
        {
            Nombre = nombre;
            Marca = marca;
            Modelo = modelo;
            Litros = litros;
            Costo = costo;
            this.año = año;
        }

        public string Nombre { get; set; }
        public string Marca { get; set; }

        public string Modelo { get; set; }

        public int  Litros { get; set; }

        public double Costo  { get; set; }

        public int año { get; set; }    

    }
}
