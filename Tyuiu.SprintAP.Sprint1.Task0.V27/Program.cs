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
                Console.Title = "Спринт #0 | Выполнил: Alceu. P. R | ИИПБ-23-1";
                Console.WriteLine("***************************************************************************");
                Console.WriteLine("* Спринт #1                                                               *");
                Console.WriteLine("* Тема: Метод создания консольных приложений                              *");
                Console.WriteLine("* Задание #7                                                              *");
                Console.WriteLine("* Вариант #27                                                             *");
                Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИИПБ-23-1                              *");
                Console.WriteLine("***************************************************************************");
                Console.WriteLine("* УСЛОВИЕ:                                                                *");
                Console.WriteLine("* Написать программу, которая вычисляет выражение 5*2 + 4*3               *");
                Console.WriteLine("* и печатает результат на экране.                                         *");
                Console.WriteLine("***************************************************************************");
                Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
                Console.WriteLine("***************************************************************************");

            
            Console.WriteLine(ds.Calculate());

                Console.Read();
            }
        }
}