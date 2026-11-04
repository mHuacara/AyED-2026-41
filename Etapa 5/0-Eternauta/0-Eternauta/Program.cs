using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0_Eternauta
{
    class Program
    {
        public static void Main(string[] args)
        {
            Refugio Refugio101 = new Refugio(101, 20, 12);
            Refugio Refugio102 = new Refugio(102, 15, 10);
            Refugio Refugio103 = new Refugio(103, 30, 25);
            Console.WriteLine(" === SISTEMA DE REFUGIOS ===");
            Refugio101.mostrarInformacion();
            Refugio102.mostrarInformacion();
            Refugio103.mostrarInformacion();
            Console.WriteLine(" === RESUMEN === ");
            Console.WriteLine("Personas alojadas: " + (Refugio101.PersonasAlojadas() + Refugio102.PersonasAlojadas() + Refugio103.PersonasAlojadas()));
            Console.WriteLine("Lugares disponibles : " + (Refugio101.CalcularDisponible() + Refugio102.CalcularDisponible() + Refugio103.CalcularDisponible()));
            Console.Write("Refugio de mayor capacidad: ");
            if (Refugio101.CapacidadMaxima() > Refugio102.CapacidadMaxima() && Refugio101.CapacidadMaxima() > Refugio103.CapacidadMaxima())
            {
                Console.WriteLine("Refugio 101");
            }
            if(Refugio102.CapacidadMaxima() > Refugio103.CapacidadMaxima() && Refugio102.CapacidadMaxima() > Refugio103.CapacidadMaxima())
            {
                Console.WriteLine("Refugio 102");
            }
            if(Refugio103.CapacidadMaxima()>Refugio101.CapacidadMaxima() && Refugio103.CapacidadMaxima() > Refugio102.CapacidadMaxima())
            {
                Console.WriteLine("Refugio 103");
            }
            Console.ReadKey();
        }
        class Refugio
        {
            private int codigo_de_refugio;
            private int capacidadMaxima;
            private int personasAlojadas;

            //Constructor 
            public Refugio(int codigo_de_refugio, int capacidadMaxima, int personasAlojadas)
            {
                this.codigo_de_refugio = codigo_de_refugio;
                this.capacidadMaxima = capacidadMaxima;
                this.personasAlojadas = personasAlojadas;

            }


             public int CalcularDisponible()
            {
                int disponibles = capacidadMaxima - personasAlojadas;
                return disponibles;
               

            }
            public void mostrarInformacion()
            {
                 Console.WriteLine("Refugio: " + codigo_de_refugio);
                 Console.WriteLine("Capacidad maxima: " + capacidadMaxima);
                 Console.WriteLine("Personas alojadas: " + personasAlojadas);
                Console.WriteLine("Asientos disponibles: " + (capacidadMaxima - personasAlojadas));
                Console.WriteLine(" ");

            }
            public int PersonasAlojadas()
            {
                return personasAlojadas;
            }
            public int CapacidadMaxima()
            {
                return capacidadMaxima;
            }
        }
    }
}


    

