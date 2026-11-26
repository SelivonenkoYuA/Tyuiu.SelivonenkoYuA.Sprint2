using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task7.V15.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task7.V15
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринт                  *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* Написать программу, которая запрашивает исходные данные (вещественны    *");
            Console.WriteLine("* значения) и вычисляет, находится ли точка с координатами X, Y           *");
            Console.WriteLine("* заштрихованной области                                                  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ                                                         *");
            Console.WriteLine("***************************************************************************");

            double x, y;

            Console.WriteLine("Введите значение X:");
            x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите значение Y:");
            y = Convert.ToDouble(Console.ReadLine());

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
