using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task4.V15.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task4.V15
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Тернарный операто                                                 *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* Написать программу, которая вычисляет требуемое значение                *");
            Console.WriteLine("* использованием тернарного оператора, где пользователь вводит значени    *");
            Console.WriteLine("* переменных x, y с клавиатуры, если sqrt(x)+2 > sqrt(y)-20               *");
            Console.WriteLine("* то z = (3 + 2/y^2)^x, иначе z = cos(y) + 12/x^2                         *");
            Console.WriteLine("* Ответ округлить до 3 знаков после запятой                               *");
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

            Console.WriteLine("z = " + ds.Calculate(x, y));

            Console.ReadKey();
        }
    }
}
