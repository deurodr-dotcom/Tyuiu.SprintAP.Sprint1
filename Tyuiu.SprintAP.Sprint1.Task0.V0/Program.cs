using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.SprintAP.Sprint1.Task0.V0.Lib;
namespace Tyuiu.SprintAP.Sprint1.Task0.V0
{
        class Program
        {
            static void Main(string[] args)
            {
                DataService ds = new DataService();
                Console.Title = "Спринт #1 | Выполнил: Alceu. P. R | ИИПБ-23-1";
                Console.WriteLine("***************************************************************************");
                Console.WriteLine("* Спринт #1                                                             *");
                Console.WriteLine("* Тема: C#                            *");
                Console.WriteLine("* Задание #7                                                              *");
                Console.WriteLine("* Вариант #27                                                             *");
                Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИИПБ-23-1                              *");
                Console.WriteLine("***************************************************************************");
                Console.WriteLine("* УСЛОВИЕ:                                                                *");
                Console.WriteLine("* Написать программу, которая вычисляет выражение 10 / (2 + 3)               *");
                Console.WriteLine("* 10 / (2+3)                                        *");
                Console.WriteLine("***************************************************************************");
                Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
                Console.WriteLine("***************************************************************************");

            
            Console.WriteLine(ds.Calculate());

                Console.ReadLine();
            }
        }
}