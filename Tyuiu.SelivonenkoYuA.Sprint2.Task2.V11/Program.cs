using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task2.V11.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task2.V11
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Оператор if - полная и короткая форма запис                       *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* Написать программу, которая запрашивает целые значения с клавиатур      *");
            Console.WriteLine("* и вычисляет, находится ли точка с координатами X, Y в заштрихованно     *");
            Console.WriteLine("* области                                                                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ                                                         *");
            Console.WriteLine("***************************************************************************");

            int x, y;

            Console.WriteLine("Введите значение X:");
            x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите значение Y:");
            y = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ                                                               *");
            Console.WriteLine("***************************************************************************");

            bool res = ds.CheckDotInShadedArea(x, y);

            if (res)
            {
                Console.WriteLine("Точка попадает в заштрихованную область");
            }
            else
            {
                Console.WriteLine("Точка НЕ попадает в заштрихованную область");
            }

            Console.ReadKey();
        }
    }
}
