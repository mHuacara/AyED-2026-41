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
            Registro.Registro_de_Compras();
            Console.ReadKey();
        }
        class Registro
        {
            private static Registro[] registro = new Registro[10];
            private static int cantidad = 0;
            private int codigo;
            private string nombre;
            private string destino;
            private double precio;
            private int asientos_adquiridos;

            //Constructor
            public Registro(int codigo,string nombre,string destino, double precio, int asientos_adquiridos)
            {
                this.codigo = codigo;
                this.nombre = nombre;
                this.destino = destino;
                this.precio = precio;
                this.asientos_adquiridos = asientos_adquiridos;
            }
            public double  importeTotal()
            {
                double resultado = precio * asientos_adquiridos;
                return resultado;
            }
            public void MostrarInformacion()
            {
                Console.WriteLine("Informacion general: ");
                Console.WriteLine("Codigo: " + codigo);
                Console.WriteLine("Pasajero: " + nombre);
                Console.WriteLine("Destino: " + destino);
                Console.WriteLine("Precio del pasaje: " + precio);
                Console.WriteLine("Cantidad de asientos adquiridos: " + asientos_adquiridos);
                Console.WriteLine("Importe total: " + importeTotal() + "$");
                Console.WriteLine("----------------------------------------------");

            }
            public static void Registro_de_Compras()
            {
                for (int i = 0; i < 2; i++)
                {
                    Console.WriteLine("Compra " + (cantidad + 1) + ":");
                    Console.Write("Dime un codigo para identificarte: ");
                    int codigo = int.Parse(Console.ReadLine());
                    Console.Write("Dime tu nombre: ");
                    string nombre = Console.ReadLine();
                    Console.Write("Dime tu destino: ");
                    string destino = Console.ReadLine();
                    Console.Write("Dime el precio de tu boleto: ");
                    double precio = double.Parse(Console.ReadLine());
                    Console.Write("Cuantos asientos adquiriste?: ");
                    int asientos_adquiridos = int.Parse(Console.ReadLine());
                    Registro registroNew = new Registro(codigo, nombre, destino, precio, asientos_adquiridos);
                    registro[cantidad] = registroNew;
                    registro[cantidad].MostrarInformacion();
                    cantidad++;
                    Console.WriteLine("");
                  
       
                }
                double importe = 0;
                int asientos_total = 0;
                double promedio = 0;
                double mayor_importe = 0;
                string nombre_mayor = "";
                int superior_2k = 0;
                double porcentaje = 0;
                string destino_mayor = "";
                for (int i = 0; i < 2; i++)
                {
                    importe += registro[i].importeTotal();
                    asientos_total += registro[i].asientos_adquiridos;
                    if (registro[i].importeTotal() > mayor_importe)
                    {
                        mayor_importe = registro[i].importeTotal();
                        nombre_mayor = registro[i].nombre;
                        destino_mayor = registro[i].destino;
                    }
                    if (registro[i].importeTotal() > 200000)
                    {
                        superior_2k++;
                    }
                }
                promedio = importe / cantidad;
                porcentaje = (superior_2k / cantidad) * 100;
                Console.WriteLine("Recaudacion total: "+importe);
                Console.WriteLine("Cantidad total de asientos vendidos"+asientos_total);
                Console.WriteLine("Promedio de compras: "+promedio);
                Console.WriteLine("Nombre del pasajero con mayor importe: "+nombre_mayor);
                Console.WriteLine("cANTIDAD DE COMPRAS Q SUPERARON LOS 2K: "+superior_2k);
                Console.WriteLine( "Porcentaje de ventas q superaron ese monto: "+porcentaje + "%");
                Console.WriteLine("Destino del mayor importe: "+destino_mayor);
            }

            

             
            
        }
    }
}
