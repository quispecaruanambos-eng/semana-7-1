
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace semana7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random A = new Random();//N° pseudo aleatorios
            int contador = 0, aleatorio = A.Next(1, 10);//aleatorio=7
            Console.WriteLine("ingrese N° de intentos");
            int intentos = int.Parse(Console.ReadLine());
            //intentos = 4
            do
            {
                Console.WriteLine("ingrese un N°: ");
                int Nadivinado = int.Parse(Console.ReadLine());//6
                if (Nadivinado==aleatorio)//adivine!!
                {
                    Console.Beep(10000,500);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("adivinaste");
                    Thread.Sleep(1000);//pausar
                    Console.Clear();//limpiar la consola
                    Console.ResetColor();
                    Console.Beep(1200, 600);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("adivinaste");
                    Console.ResetColor();
                    Console.Clear();
                    break;//rompar el bucle por mas que la condiciom no llegue a un a ser falsa
                }
                else//no adivinas
                {
                    Console.WriteLine("sigue intentanto!");
                    if (Nadivinado > aleatorio)//8   6
                        (
                                    Console.WriteLine("el N° es menor")
                        );
                    else
                        (
                                    Console.WriteLine("el N° es mayor")
                        );
                       
                }
                    contador++;
            } while (contador < intentos);//4<4 false

            Console.WriteLine("el N° generado fue: " + aleatorio);
        }
    }
}
