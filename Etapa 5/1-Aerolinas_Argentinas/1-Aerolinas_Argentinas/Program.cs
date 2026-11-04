using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Aerolinas_Argentinas
{
    class Program
    {
        public static void Main(string[] args)
        {

        }
        class Registro
        {
            private int codigo;
            private string nombre;
            private string destino;
            private int precio;
            private int asientos_adquiridos;

            //Constru
            public Registro(int codigo,string nombre,string destino, int precio, int asientos_adquiridos)
            {
                this.codigo = codigo;
                this.nombre = nombre;
                this.destino = destino;
                this.precio = precio;
                this.asientos_adquiridos = asientos_adquiridos;
            }
        }
    }
}
