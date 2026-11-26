using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task1.V8.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task1.V8
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Логические операци                                                *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #                                                               *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* Написать программу из операций сравнений и логических операций          *");
            Console.WriteLine("* а также арифметических выражений, которая вернет логическу              *");
            Console.WriteLine("* последовательность (True, False, True, False, False, False              *");
            Console.WriteLine("* при a = 15, b = 16, c = 14, d = 33                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ                                                         *");
            Console.WriteLine("***************************************************************************");

            int a = 15;
            int b = 16;
            int c = 14;
            int d = 335;

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("c = " + c);
            Console.WriteLine("d = " + d);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ                                                               *");
            Console.WriteLine("***************************************************************************");

            bool[] res = ds.GetLogicOperations(a, b, c, d);

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine(res[i]);
            }

            Console.ReadKey();
        }
    }
}
