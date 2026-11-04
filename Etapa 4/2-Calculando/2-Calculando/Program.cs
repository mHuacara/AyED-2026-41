using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Calculando
{
    class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            int opcion;
            Console.Write("Dime un numero entero: ");
            a = int.Parse(Console.ReadLine());
            Console.Write("Dime otro numero entero: ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine("Que quieres q hagamos con tus numeros?: ");
            Console.Write("1.Suma \n2.Resta \n3.Multiplicacion \n4.Division \nPreferencia: ");
            Console.WriteLine("");
            opcion = int.Parse(Console.ReadLine());
            Console.Write("Resultado: ");
            calculadora(opcion,a,b );
            Console.ReadKey();
        }
        static int suma(int a,int b)
        {
            return a + b;
        }
        static int resta(int a, int b)
        {
            return a - b;
        }
        static int multiplicacion(int a,int b)
        {
            return a * b;
        }
        static double division(double a,double b)
        {
            return a / b;
        }
        static void calculadora(int opcion,int a,int b)
        {
            switch (opcion)
            {
                case 1:
                    Console.Write(suma(a, b));
                    break;
                case 2:
                    Console.WriteLine(resta(a, b));
                    break;
                case 3:
                    Console.WriteLine(multiplicacion(a, b));
                    break;
                case 4:
                    Console.WriteLine(division(a, b));
                    break;

            }
        }
    }
}
