using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_VueltaAClases
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidad_tps;
            int cantidad_examenes;
            int num = 1;
            int num1 = 1;
            int aprobados = 0;
            int nota_total_tps = 0;
            double nota_total_examenes = 0;
            double promedio_tps;
            double promedio_examenes;
        
            Console.WriteLine("Te preguntaremos sobre tu situacion escolar ");
            Console.Write("Cuantos trabajos practicos tienen en la materia que quieren saber?: ");
            cantidad_tps = int.Parse(Console.ReadLine());
            while(cantidad_tps<1)
            {
                Console.WriteLine("Tienes que tener si o si al menos un tp");
                Console.WriteLine(" ");
                Console.Write("Cuantos trabajos practicos tienen en la materia que quieren saber?: ");
                cantidad_tps = int.Parse(Console.ReadLine());
            }
            Console.Write("Cuantos examenes tienen en la materia?: ");
            cantidad_examenes = int.Parse(Console.ReadLine());
            while(cantidad_examenes<1)
            {
                Console.WriteLine("Tienes que tener al menos 1 examen");
                Console.WriteLine(" ");
                Console.Write("Cuantos examenes tienen en la materia?: ");
                cantidad_examenes = int.Parse(Console.ReadLine());
            }
            int[] nota_tps = new int[cantidad_tps];
            for(int i=0;i<cantidad_tps;i++)
            {
                Console.Write("Cuanto te sacaste en el tp numero " + num + " ?: ");
                nota_tps[i] = int.Parse(Console.ReadLine());
                Console.WriteLine("");
                num++;
            }
            int[] nota_examen = new int[cantidad_examenes];
            for (int n = 0; n < cantidad_examenes; n++)
            {
                Console.Write("Cuanto te sacaste en el examen numero " + num1 + "(nota maxima 10) ?: ");
                nota_examen[n] = int.Parse(Console.ReadLine());
                Console.Write("");
                num1++;
            }
            for (int k = 0; k < cantidad_tps; k++)
            {
                nota_total_tps = nota_total_tps + nota_tps[k];
            }
            for (int m = 0; m < cantidad_examenes; m++)
            {
                nota_total_examenes = nota_total_examenes + nota_examen[m];
            }
            promedio_tps = nota_total_tps / cantidad_tps;
            promedio_examenes = (nota_total_examenes / cantidad_examenes);

            for(int y=0; y <cantidad_tps;y++)
            {
                if(nota_tps[y]>=6)
                {
                    aprobados++;
                }
            }
            if (promedio_examenes >= 6 && aprobados >= cantidad_tps * 0.75)
            {
                Console.WriteLine("Si pueden aprobar");
            }
            else
            {
                Console.Write("No podran aprobar");
            }
            Console.ReadKey();
        }

    }
}
